# Subproyecto 1 · Infraestructura de desarrollo — Diseño

Aprobado por Nacho el 30-11-2026. Hoja de ruta: `docs/superpowers/plans/2026-11-26-roadmap.md` (fila 1).

## Propósito

Dar a todos los subproyectos siguientes un sitio donde ejecutar el backend del juego: un entorno local gratuito con Docker y un entorno `dev` en AWS al **mínimo coste posible**, encendido solo cuando se usa. Todo descrito como código, validado en CI y aplicado a mano por Nacho.

## Objetivos

- Entorno local con un comando: Nakama + PostgreSQL en docker-compose, con un módulo TypeScript propio cargado (RPC `ping`).
- Entorno `dev` en AWS con Terraform, coste orientativo 4-6 €/mes en uso normal de desarrollo (~40 h/mes encendido).
- CI que valida Terraform, seguridad y el entorno local en cada cambio.

## No objetivos

- Entornos `beta` y `prod`, flotas de GameLift en la nube, dominio, certificados, balanceador (llegan con el subproyecto 5).
- Desplegar nada automáticamente: el CI nunca ejecuta `apply`.

## Antiobjetivos

- Costes fijos que corren aunque nadie juegue (NAT Gateway, balanceador, EKS, instancias encendidas 24/7).
- Credenciales de AWS guardadas en GitHub o en el repositorio.
- Base de datos accesible desde Internet.

## Decisiones (de Nacho, 30-11-2026)

| Tema | Decisión |
| --- | --- |
| Región | eu-west-1 (Irlanda) |
| Cuenta | Cuenta de AWS nueva solo para el proyecto, en plan de pago (Paid plan) para conservar créditos y acceso a todos los servicios |
| Estado de Terraform | Bucket S3 en la cuenta nueva, versionado, cifrado y bloqueo nativo (`use_lockfile`), creado por un bootstrap de un solo uso |
| Cómputo de Nakama | ECS Fargate (ARM/Graviton) |
| Base de datos | Aurora Serverless v2 PostgreSQL con escalado a cero (pausa automática) |
| Presupuesto | Mínimo posible; alertas de coste a partir de 10 USD/mes (AWS Budgets usa USD) |
| Uso | Encendido solo cuando se usa (script de arranque y parada) |

## Decisiones propuestas por Claude y aprobadas

- GitHub Actions se autentica en AWS con OIDC (rol sin claves) y solo puede hacer `plan`.
- `terraform apply` lo ejecuta siempre Nacho a mano tras revisar el plan.
- CI en cada cambio: `fmt`, `validate`, `tflint`, `checkov` y prueba de humo del docker-compose.
- `dev` sin NAT ni balanceador: subredes públicas, Nakama con IP pública protegida por grupo de seguridad que solo admite las IP indicadas por Nacho.
- GameLift: solo se prepara GameLift Anywhere (servidores de isla en el PC de Nacho) en un subproyecto posterior; aquí no se crea nada de GameLift.

## Diseño

### Entorno local (`local/`, `nakama/`)
- `local/docker-compose.yml`: `postgres:16` y `heroiclabs/nakama:3.39.0`; Nakama ejecuta `migrate up` y arranca cargando los módulos de `nakama/build/`.
- `nakama/`: proyecto TypeScript del runtime de Nakama con una RPC `ping` que responde `{"pong": true}` y tests unitarios con un inicializador falso.
- Prueba de humo: levantar, llamar a `ping` por HTTP con la clave de servidor de desarrollo y comprobar la respuesta.

### AWS (`infra/`)
- `infra/bootstrap/` (estado local, se aplica una vez): bucket S3 de estado (versionado, cifrado SSE-S3, bloqueo de acceso público, solo TLS), proveedor OIDC de GitHub y rol `legado-ci-plan` (solo lectura + acceso al estado) limitado al repositorio `sugarth79-stack/legado`.
- `infra/envs/dev/` (estado en S3): compone los módulos:
  - `modules/network`: VPC, 2 subredes públicas en 2 AZ, Internet Gateway; sin NAT.
  - `modules/database`: Aurora Serverless v2 PostgreSQL (versión con soporte de 0 ACU), mínimo 0 y máximo 2 ACU, pausa tras 5 min, contraseña gestionada por RDS en Secrets Manager, no pública, solo accesible desde el grupo de seguridad de Nakama.
  - `modules/nakama`: ECR, clúster ECS, definición de tarea Fargate ARM (0,5 vCPU / 1 GB), servicio con `desired_count` 0 por defecto, IP pública, grupo de seguridad con los puertos de Nakama abiertos solo a `allowed_cidrs`, logs en CloudWatch con 7 días de retención.
  - `modules/budget`: AWS Budgets mensual de 10 USD con avisos al 50, 80 y 100 % por correo.
- `scripts/aws-dev.sh up|down|status`: pone el servicio de Nakama a 1 o 0 tareas y muestra su IP. Aurora se pausa sola.

### CI (`.github/workflows/infra.yml`)
- Terraform/OpenTofu: `fmt -check`, `init -backend=false` y `validate` en bootstrap y dev; `tflint`; `checkov` con las excepciones justificadas en el código.
- Nakama: `npm ci`, tests y build del módulo.
- Local: `docker compose up`, esperar a Nakama, llamar a `ping`, `down`.
- Plan opcional: si existe la variable de repositorio `AWS_PLAN_ROLE_ARN`, hace `terraform plan` del entorno dev con OIDC.

### Documentación (`docs/infra/README.md`)
Runbook en español: crear la cuenta (plan de pago, MFA en root, usuario de IAM Identity Center), aplicar bootstrap, configurar el backend, aplicar dev, publicar la imagen de Nakama, arrancar y parar, revisar costes.

## Restricciones del entorno de desarrollo de Claude

En el entorno donde trabajan los agentes no hay acceso al registro de Terraform ni a Docker Hub, ni demonio de Docker. Por eso `validate`, `plan` y la prueba de humo con contenedores se verifican en GitHub Actions; en local se verifica con `tofu fmt`, `tflint` (sin plugins), `checkov`, `docker compose config` y los tests del módulo TypeScript.

## Lo que queda al implementador

Nombres internos de recursos, estructura de variables y outputs, reglas exactas de checkov a excluir (siempre justificadas), versión exacta del motor Aurora PostgreSQL dentro de las que admiten 0 ACU.
