# Runbook de la infraestructura de desarrollo

Esta guía lleva de cero (sin cuenta de AWS) a un Nakama funcionando en AWS (ECS Fargate ARM64 + Aurora Serverless v2 PostgreSQL, región `eu-west-1`) que se enciende y se apaga a demanda. El estado de Terraform vive en un bucket S3 creado por `infra/bootstrap` (estado local, un solo uso); `infra/envs/dev` crea la red, la base de datos, Nakama y un presupuesto mensual con aviso por correo. GitHub Actions solo ejecuta `terraform plan` mediante un rol OIDC de solo lectura; los `apply` se hacen siempre a mano. También se explica el entorno local con docker-compose.

## Costes estimados

Cifras aproximadas; dependen de las horas encendido, de la IP pública y del tráfico. El presupuesto del módulo `budget` (10 USD/mes por defecto) avisa por correo si algo se desvía.

| Uso | Horas encendido/mes | Coste aproximado |
| --- | --- | --- |
| Desarrollo | ~40 h | 4-6 EUR/mes |
| Beta privada | ~120 h | 25-35 EUR/mes |
| 24/7 | ~730 h | ~140 EUR/mes |

Con Nakama parado (`scripts/aws-dev.sh down`) y Aurora pausada, el coste de cómputo es casi cero; quedan almacenamiento, IPv4 públicas y similares.

## Requisitos en tu máquina

- Terraform >= 1.11, AWS CLI v2, Docker con `buildx`, Node 22 y `curl`.
- Copia local del repositorio (rama con esta infraestructura).

## 1. Crear la cuenta de AWS

1. Crea la cuenta en https://aws.amazon.com con un correo propio y elige el **plan de pago** (Paid plan), no el gratuito: el plan gratuito limita servicios y expira, y esta infraestructura necesita ECS, Aurora y OIDC sin restricciones.
2. Entra como usuario root y activa **MFA** en root (Seguridad de la cuenta, preferiblemente clave FIDO2 o app TOTP).
3. A partir de aquí **no vuelvas a usar root** salvo para tareas que solo él puede hacer. Guarda sus credenciales fuera de uso diario.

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
#   github_repository = "<propietario>/<repositorio>"

terraform init
terraform plan -out=bootstrap.plan
terraform apply bootstrap.plan
terraform output
```

Anota las salidas `state_bucket_name` y `ci_plan_role_arn`: se usan en los pasos 4 y 5. Crea el bucket (versionado, cifrado, sin acceso público, TLS obligatorio), el proveedor OIDC de GitHub y el rol `legado-ci-plan` (ReadOnlyAccess más lectura del estado y escritura solo del archivo de bloqueo).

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

  y ejecuta `terraform init -migrate-state` (responde `yes`). Luego puedes borrar el `terraform.tfstate` local. No subas `backend.tf` con el nombre real del bucket si prefieres mantenerlo fuera del repositorio. El rol de CI solo lee `envs/*`, así que el estado de bootstrap queda fuera de su alcance.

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
terraform plan -out=dev.plan
```

Revisa el plan antes de seguir. `backend.hcl` y `terraform.tfvars` están ignorados por git. Si tu IP cambia, actualiza `allowed_cidrs` y vuelve a aplicar.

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

> **Pendiente:** el endurecimiento de las claves de la consola y del servidor de Nakama (credenciales de la consola, `server_key`, clave HTTP) llegará en una corrección posterior. Hasta entonces no expongas más CIDR que el tuyo ni uses datos reales.

## 9. Confirmar el aviso de presupuesto

Al crearse el presupuesto, AWS Budgets envía los avisos al correo de `budget_email`. Revisa esa bandeja (y spam) tras el `apply` y confirma cualquier mensaje de suscripción o verificación que llegue. Si no llega nada, comprueba en **Billing → Budgets** que existe el presupuesto `legado-dev-mensual` y que el correo es correcto.

## 10. Destruir todo

Dev:

```bash
cd infra/envs/dev
terraform destroy
```

Si el repositorio ECR contiene imágenes, el `destroy` puede fallar; borra las imágenes antes (consola de ECR o `aws ecr batch-delete-image`) y repite.

El bucket de estado tiene `prevent_destroy = true` a propósito, para no perder el estado por accidente; por eso `terraform destroy` en `infra/bootstrap` falla. Para eliminarlo de verdad: destruye antes dev, vacía el bucket (todas las versiones y marcadores de borrado), quita temporalmente `prevent_destroy` de `infra/bootstrap/main.tf` y ejecuta `terraform destroy` en bootstrap. No lo hagas mientras necesites el estado de dev.

## Notas

- **Base de datos en subredes públicas:** no hay NAT ni balanceador para ahorrar coste. La base de datos vive en las subredes públicas, pero con `publicly_accessible = false` y su grupo de seguridad solo admite tráfico desde el grupo de seguridad de Nakama.
- **Pausa de Aurora:** Aurora Serverless v2 se pausa tras 5 minutos sin conexiones (`seconds_until_auto_pause = 300`, mínimo 0 ACU). La primera conexión tras una pausa tarda unos 15 s en reanudarse; Nakama puede tardar algo más en estar listo tras `up`.
- **Entorno local:** no necesita AWS.
  - `scripts/local-smoke.sh` compila los módulos, levanta Nakama + PostgreSQL, comprueba el RPC `ping` y baja todo siempre. **Borra los volúmenes locales** (`down -v`), así que se pierden los datos del entorno local.
  - Para trabajar de forma persistente: `npm --prefix nakama ci && npm --prefix nakama run build` y después `docker compose -f local/docker-compose.yml up -d --wait` (API en `http://127.0.0.1:7350`, consola en `http://127.0.0.1:7351`). Más detalle en `local/README.md`.
- **Secretos:** la contraseña de Aurora la gestiona AWS en Secrets Manager; nada secreto va en el repositorio.
