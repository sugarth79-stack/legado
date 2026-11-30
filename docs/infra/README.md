# Runbook de la infraestructura de desarrollo

Esta guía lleva de cero (sin cuenta de AWS) a un Nakama funcionando en AWS (ECS Fargate ARM64 + Aurora Serverless v2 PostgreSQL, región `eu-west-1`) que se enciende y se apaga a demanda. El estado de Terraform vive en un bucket S3 creado por `infra/bootstrap` (estado local, un solo uso); `infra/envs/dev` crea la red, la base de datos, Nakama y un presupuesto mensual con aviso por correo. GitHub Actions solo ejecuta `terraform plan` mediante un rol OIDC de solo lectura; los `apply` se hacen siempre a mano. También se explica el entorno local con docker-compose.

## Costes estimados

Cifras aproximadas; dependen de las horas encendido, de la IP pública y del tráfico. El presupuesto del módulo `budget` (10 USD/mes por defecto) avisa por correo si algo se desvía.

| Uso | Horas encendido/mes | Coste aproximado |
| --- | --- | --- |
| Desarrollo | ~40 h | 4-6 EUR/mes |
| Beta privada | ~120 h | 25-35 EUR/mes |
| 24/7 | ~730 h | ~140 EUR/mes |

Con Nakama parado (`scripts/aws-dev.sh down`) y Aurora pausada, el coste de cómputo es casi cero. Con Nakama apagado no hay ninguna IPv4 pública (solo la tiene la tarea Fargate mientras corre). Lo residual es el almacenamiento y las copias de seguridad de Aurora, el almacenamiento de ECR y 2 secretos de Secrets Manager (0,40 USD/mes cada uno: el de la base de datos y el de las claves de Nakama): en total, **≈ 1–1,5 USD/mes**.

## Requisitos en tu máquina

- Terraform >= 1.11, AWS CLI v2, Docker con `buildx`, Node 22 y `curl`.
- Copia local del repositorio (rama con esta infraestructura).

## 1. Crear la cuenta de AWS

1. Crea la cuenta en https://aws.amazon.com con un correo propio y elige el **plan de pago** (Paid plan), no el gratuito: el plan gratuito limita servicios y expira, y esta infraestructura necesita ECS, Aurora y OIDC sin restricciones.
2. Entra como usuario root y activa **MFA** en root (Seguridad de la cuenta, preferiblemente clave FIDO2 o app TOTP).
3. Todavía como root, abre **Account** (menú de la cuenta, arriba a la derecha), busca **IAM user and role access to Billing information**, pulsa **Edit**, marca **Activate IAM Access** y guarda. Sin esto, el administrador de Identity Center (paso 2) no puede ver Billing, Budgets ni Cost Explorer aunque tenga `AdministratorAccess`.
4. A partir de aquí **no vuelvas a usar root** salvo para tareas que solo él puede hacer. Guarda sus credenciales fuera de uso diario.

## 2. IAM Identity Center y usuario administrador

1. En la consola, región `eu-west-1`, abre **IAM Identity Center** y pulsa **Enable** (instancia de organización).
2. Crea un usuario (tu persona) y un grupo `administradores`; añade el usuario al grupo.
3. En **Permission sets** crea (o usa) `AdministratorAccess` y asígnalo al grupo sobre tu cuenta de AWS.
4. Registra el MFA del usuario en el portal de acceso (la URL aparece en Identity Center, "AWS access portal URL").
5. Configura el perfil SSO en tu máquina:

```bash
aws configure sso
# SSO session name: legado
# SSO start URL:    <URL del portal de acceso>
# SSO region:       eu-west-1
# Elige la cuenta y el permission set AdministratorAccess
# CLI profile name: legado-dev   (el nombre que prefieras)

export AWS_PROFILE=legado-dev
aws sso login
aws sts get-caller-identity   # comprueba la cuenta y el rol
```

La sesión SSO caduca; repite `aws sso login` cuando haga falta. Terraform y `scripts/aws-dev.sh` usan `AWS_PROFILE`.

## 3. Bootstrap (bucket de estado y rol OIDC de CI)

Se aplica una sola vez, con estado **local**.

```bash
cd infra/bootstrap
cp terraform.tfvars.example terraform.tfvars
# Edita terraform.tfvars:
#   state_bucket_name = "<nombre globalmente unico, p. ej. legado-tfstate-<sufijo>>"
#   # github_repository = "sugarth79-stack/legado"  # valor por defecto
#   Descomenta github_repository solo si el repositorio es otro (propietario/nombre).

terraform init
terraform plan -out=bootstrap.plan
terraform apply bootstrap.plan
terraform output
```

Anota las salidas `state_bucket_name` y `ci_plan_role_arn`: se usan en los pasos 4 y 5. Crea el bucket (versionado, cifrado, sin acceso público, TLS obligatorio), el proveedor OIDC de GitHub y el rol `legado-ci-plan` (ReadOnlyAccess, lectura del estado, escritura solo del archivo de bloqueo y lectura del secreto de claves de Nakama de dev; ver "Alcance del rol de CI" en las Notas).

Después de `apply`, en `infra/bootstrap/` queda el archivo `terraform.tfstate` (ignorado por git). Es pequeño pero **no debe perderse**: sin él, Terraform no sabe que el bucket y el rol existen. Elige una:

- **Recomendado por sencillez:** copia `terraform.tfstate` a un lugar privado fuera del repositorio (gestor de contraseñas, disco cifrado, almacenamiento privado tuyo). No lo subas a git: puede contener datos de la cuenta.
- **Opcional, migrar el estado al propio bucket:** crea `infra/bootstrap/backend.tf` con

```hcl
terraform {
  backend "s3" {
    bucket       = "<state_bucket_name>"
    key          = "bootstrap/terraform.tfstate"
    region       = "eu-west-1"
    use_lockfile = true
    encrypt      = true
  }
}
```

  y ejecuta `terraform init -migrate-state` (responde `yes`). Luego puedes borrar el `terraform.tfstate` local. No subas `backend.tf` con el nombre real del bucket si prefieres mantenerlo fuera del repositorio. Ten en cuenta que el rol de CI tiene `ReadOnlyAccess` y **puede leer cualquier objeto del bucket**, también este estado (ver "Alcance del rol de CI" en las Notas).

## 4. Variables del repositorio en GitHub

En el repositorio: **Settings → Secrets and variables → Actions → Variables** (pestaña *Variables*, no *Secrets*). Crea:

| Variable | Valor |
| --- | --- |
| `AWS_PLAN_ROLE_ARN` | salida `ci_plan_role_arn` del bootstrap |
| `TF_STATE_BUCKET` | salida `state_bucket_name` del bootstrap |
| `BUDGET_EMAIL` | el correo que recibirá los avisos de presupuesto |

El job `plan-dev` de `.github/workflows/infra.yml` **necesita las tres**: si falta alguna, se omite sin error. Solo corre en pull requests del propio repositorio y en pushes a `master`.

## 5. Entorno dev: init, plan y apply

```bash
cd infra/envs/dev

cp backend.hcl.example backend.hcl
# backend.hcl:  bucket = "<state_bucket_name>"

cp terraform.tfvars.example terraform.tfvars
curl -s https://checkip.amazonaws.com    # tu IP publica
# terraform.tfvars:
#   allowed_cidrs = ["<tu-ip-publica>/32"]
#   budget_email  = "<correo-para-avisos>"
#   # nakama_image_tag = "latest"   (opcional)

terraform init -backend-config=backend.hcl

# Comprueba que la versión de Aurora del módulo (engine_version, por defecto 16.8)
# se ofrece para clústeres nuevos en la región:
aws rds describe-db-engine-versions --engine aurora-postgresql \
  --query "DBEngineVersions[?starts_with(EngineVersion,'16.')].EngineVersion" \
  --output text --region eu-west-1

terraform plan -out=dev.plan
```

Si `16.8` no aparece en la lista, no sigas: avisa para cambiar `engine_version` (debe ser 16.3 o superior). Revisa el plan antes de seguir. `backend.hcl`, `terraform.tfvars` y los planes guardados (`*.plan`, `*.tfplan`) están ignorados por git. Si tu IP cambia, actualiza `allowed_cidrs` y vuelve a aplicar. `allowed_cidrs` no admite una lista vacía, CIDR inválidos ni `0.0.0.0/0`.

El `/32` que devuelve checkip puede estar compartido con otros clientes de tu operador si usa CGNAT. Aun así la consola y la API están protegidas: las claves de Nakama son aleatorias (paso 8), no las de por defecto.

```bash
terraform apply dev.plan
terraform output
```

Tras el primer `init` real, **versiona los archivos de bloqueo** de proveedores (no se ignoran a propósito):

```bash
cd ../../..
git add infra/bootstrap/.terraform.lock.hcl infra/envs/dev/.terraform.lock.hcl
git commit -m "chore(infra): fija las versiones de los proveedores"
```

(El de bootstrap se genera en el paso 3; el de dev, aquí.)

## 6. Construir y subir la imagen de Nakama

El servicio arranca con 0 tareas, así que aún no hace falta la imagen para el `apply`, pero sí antes de `up`. Se construye para `linux/arm64` (Fargate ARM64).

```bash
npm --prefix nakama ci && npm --prefix nakama run build

REPO=$(terraform -chdir=infra/envs/dev output -raw ecr_repository_url)
aws ecr get-login-password --region eu-west-1 \
  | docker login --username AWS --password-stdin "${REPO%%/*}"

docker buildx build --platform linux/arm64 -t "$REPO:latest" --push nakama
```

Si cambias `nakama_image_tag`, usa esa etiqueta en lugar de `latest`. Tras subir una imagen nueva con la misma etiqueta, para y vuelve a arrancar el servicio (paso 7) para que la recoja.

## 7. Encender, consultar y apagar

```bash
scripts/aws-dev.sh up       # desired-count 1
scripts/aws-dev.sh status   # estado del servicio e IP publica de la tarea
scripts/aws-dev.sh down     # desired-count 0
```

La tarea tarda uno o dos minutos en estar en marcha; repite `status` hasta ver la IP pública. El script usa `terraform` (o el binario de la variable `TF_BIN`) y la región `AWS_REGION` (por defecto `eu-west-1`). Terraform ignora los cambios en `desired_count`, así que un `apply` posterior no apaga ni enciende el servicio.

**Apaga siempre al terminar**: el coste depende de las horas encendido.

## 8. Primera conexión

Con la IP de `status`:

- API de Nakama: `http://<ip>:7350`
- Consola de Nakama: `http://<ip>:7351`

Solo responden a las IP de `allowed_cidrs`. La IP pública cambia en cada arranque.

Las claves de Nakama se generan al azar en el `apply` y se guardan en el secreto `legado-dev-nakama-keys` de Secrets Manager. Para leerlas (desde la raíz del repositorio):

```bash
aws secretsmanager get-secret-value \
  --secret-id "$(terraform -chdir=infra/envs/dev output -raw nakama_keys_secret_arn)" \
  --query SecretString --output text
```

- **Consola** (`http://<ip>:7351`): usuario `admin`, contraseña `console_password`.
- **Clientes del juego**: usan `server_key` como clave del servidor.
- **RPC de servidor a servidor** (`/v2/rpc/...?http_key=...`): usan `http_key`.
- `console_signing_key`, `session_encryption_key` y `session_refresh_encryption_key` son internas de Nakama; no hace falta usarlas.

No pegues estos valores en el repositorio, en issues ni en logs.

## 9. Aviso de presupuesto y revisión de costes

El presupuesto `legado-dev-mensual` avisa directamente al correo de `budget_email`: los suscriptores por correo de AWS Budgets **no necesitan confirmación**, así que tras el `apply` no llega ningún mensaje. Los avisos solo llegan cuando el gasto real supera un umbral.

Los datos de coste llegan con unas **24 h de retraso**: un aviso puede llegar al día siguiente de encender algo. Para revisar costes en cualquier momento, usa **Billing → Cost Explorer** y **Billing → Budgets** (comprueba ahí que el presupuesto existe y que el correo es el correcto). Si el administrador de Identity Center no ve Billing, falta el paso 1.3.

## 10. Destruir todo

Dev:

```bash
cd infra/envs/dev
terraform destroy
```

El repositorio ECR tiene `force_delete = true`: `destroy` lo borra junto con sus imágenes, sin pasos previos. El secreto de claves de Nakama se borra sin periodo de recuperación (`recovery_window_in_days = 0`), así que un `apply` posterior puede volver a crearlo con el mismo nombre (con claves nuevas).

El bucket de estado tiene `prevent_destroy = true` a propósito, para no perder el estado por accidente; por eso `terraform destroy` en `infra/bootstrap` falla. Para eliminarlo de verdad: destruye antes dev, vacía el bucket (todas las versiones y marcadores de borrado), quita temporalmente `prevent_destroy` de `infra/bootstrap/main.tf` y ejecuta `terraform destroy` en bootstrap. No lo hagas mientras necesites el estado de dev.

## Notas

- **Base de datos en subredes públicas:** no hay NAT ni balanceador para ahorrar coste. La base de datos vive en las subredes públicas, pero con `publicly_accessible = false` y su grupo de seguridad solo admite tráfico desde el grupo de seguridad de Nakama.
- **Pausa de Aurora:** Aurora Serverless v2 se pausa tras 5 minutos sin conexiones (`seconds_until_auto_pause = 300`, mínimo 0 ACU). La primera conexión tras una pausa tarda unos 15 s en reanudarse; Nakama puede tardar algo más en estar listo tras `up`.
- **Entorno local:** no necesita AWS.
  - `scripts/local-smoke.sh` compila los módulos, levanta Nakama + PostgreSQL, comprueba el RPC `ping` y baja todo siempre. **Borra los volúmenes locales** (`down -v`), así que se pierden los datos del entorno local.
  - Para trabajar de forma persistente: `npm --prefix nakama ci && npm --prefix nakama run build` y después `docker compose -f local/docker-compose.yml up -d --wait` (API en `http://127.0.0.1:7350`, consola en `http://127.0.0.1:7351`). Más detalle en `local/README.md`.
- **Secretos:** la contraseña de Aurora la gestiona AWS en Secrets Manager y las claves de Nakama se generan en Terraform y se guardan en Secrets Manager; nada secreto va en el repositorio. Terraform solo expone el ARN del secreto de claves, nunca sus valores.
- **Rotación del secreto de la base de datos:** RDS rota automáticamente la contraseña de Aurora cada 7 días. Nakama la lee solo al arrancar; si tras una rotación los logs de Nakama muestran errores de autenticación con la base de datos, reinicia: `scripts/aws-dev.sh down` y después `scripts/aws-dev.sh up`.
- **Alcance del rol de CI:** `legado-ci-plan` tiene `ReadOnlyAccess`, que permite leer **cualquier objeto de S3 de la cuenta**, incluidos todos los estados de Terraform del bucket (también el de bootstrap si lo migras) y los logs, además de `secretsmanager:GetSecretValue` sobre el secreto de claves de Nakama de dev. El estado de dev contiene las claves de Nakama generadas (los valores de `random_password`). Para una cuenta de desarrollo con un único desarrollador es aceptable; quien controle los workflows del repositorio podría leer esas claves, así que no lo reutilices tal cual para producción.
