# El Legado del Rey Ahogado

[![Legado.Core tests](https://github.com/sugarth79-stack/legado/actions/workflows/core-tests.yml/badge.svg)](https://github.com/sugarth79-stack/legado/actions/workflows/core-tests.yml)
[![Infraestructura](https://github.com/sugarth79-stack/legado/actions/workflows/infra.yml/badge.svg)](https://github.com/sugarth79-stack/legado/actions/workflows/infra.yml)

MMO de mundo abierto de piratas con estética low-poly, en un **mundo original** inspirado en el espíritu de One Piece. Creas tu pirata, marine o cazarrecompensas, subes de nivel, mejoras tu barco y tu tripulación, consigues frutas del diablo en mazmorras y compites por encontrar **El Legado del Rey Ahogado**.

> **Estado:** en desarrollo temprano. Hay reglas del juego, infraestructura de desarrollo y CI. El cliente Unity base (subproyecto 2) está en curso: el código está escrito, pero pendiente de que el CI de Unity lo compile y de que Nacho lo abra en el editor. Ver la [hoja de ruta](#hoja-de-ruta).

## Índice

- [El juego en breve](#el-juego-en-breve)
- [Pila técnica](#pila-técnica)
- [Estructura del repositorio](#estructura-del-repositorio)
- [Requisitos](#requisitos)
- [Primeros pasos](#primeros-pasos)
- [Infraestructura en AWS](#infraestructura-en-aws)
- [Integración continua](#integración-continua)
- [Cómo se desarrolla](#cómo-se-desarrolla)
- [Hoja de ruta](#hoja-de-ruta)
- [Documentación](#documentación)
- [Convenciones](#convenciones)
- [Propiedad intelectual](#propiedad-intelectual)
- [Licencia](#licencia)

## El juego en breve

El documento de diseño completo (GDD) está en [`docs/superpowers/specs/2026-11-26-legado-design.md`](docs/superpowers/specs/2026-11-26-legado-design.md) y es la fuente de verdad. A grandes rasgos:

- **Facciones jugables:** pirata, marine y cazarrecompensas, cada una con su historia y su mar de inicio.
- **Mundo:** tres mares de facción (niveles 1-30) → La Garganta (30-50) → Aguas Bravas (50-70) → Mar del Rey Ahogado (70-80), la zona final compartida y toda PvP salvo el puerto seguro Liberty.
- **Personaje:** 9 razas, 11 clases, cualquier clase en cualquier rol (tanque, sanador, daño) y nivel máximo 80. Combate de objetivo fijado y habilidades con recarga, al estilo de WoW.
- **Frutas del diablo:** se acumulan hasta 5 por personaje y existen en cuatro rarezas (común, infrecuente, rara y mítica). Solo se pierden al morir en PvP estando conectado o en un naufragio.
- **Tripulación y clan:** tripulación mixta de jugadores y NPC (hasta 12 plazas) y clanes de hasta 60 jugadores con fortalezas asaltables en ventanas diarias de 4 horas.
- **Economía:** 21 oficios (3 por personaje), mercado global y dos monedas: **Doblones**, que se ganan jugando, y **Perlas**, de pago y solo para estética.
- **Temporadas de 3 meses:** carrera por la carta del Rey Ahogado y asedio final por el Legado.
- **Plataformas e idiomas:** PC (Windows), Mac y Linux, en español e inglés.

## Pila técnica

| Capa | Tecnología |
| --- | --- |
| Reglas del juego compartidas | C# (`netstandard2.1`, C# 9), sin dependencias — `src/Legado.Core` |
| Cliente | Unity 6.3 LTS (C#), URP, Input System, estética low-poly *(base en curso, subproyecto 2)* |
| Backend de juego | [Nakama](https://heroiclabs.com/nakama/) 3.39.0 con módulos en TypeScript — `nakama/` |
| Servidores de zona | Unity headless autoritativo en Amazon GameLift *(pendiente)* |
| Infraestructura | AWS (eu-west-1): ECS Fargate ARM, Aurora Serverless v2 PostgreSQL, ECR, Secrets Manager, Budgets — Terraform |
| CI | GitHub Actions |

## Estructura del repositorio

```text
.
├── src/Legado.Core/          Reglas del juego compartidas por cliente y servidor (C#)
├── src/Legado.Client.Logic/  Lógica del cliente sin Unity (cámara, entrada, localización, HUD)
├── tests/                    Tests xUnit de Legado.Core y Legado.Client.Logic
├── client/                   Proyecto Unity (cliente); ver docs/client/README.md
├── nakama/                   Módulo TypeScript del runtime de Nakama y su Dockerfile
├── local/                    Entorno local: Nakama + PostgreSQL con docker-compose
├── infra/
│   ├── bootstrap/            Bucket de estado de Terraform y rol OIDC de CI (se aplica una vez)
│   ├── modules/              network, database, nakama y budget
│   └── envs/dev/             Entorno dev en AWS
├── scripts/                  aws-dev.sh, local-smoke.sh, test-local.sh, sync-unity-libs.ps1/.sh
├── tools/                    Sustituto local de xUnit para entornos sin acceso a NuGet
├── docs/
│   ├── infra/README.md       Runbook de la infraestructura
│   ├── client/README.md      Runbook del cliente Unity
│   └── superpowers/          GDD, diseños (specs) y planes de cada subproyecto
├── .claude/agents/           Definiciones del equipo de agentes
├── .github/workflows/        CI: core-tests.yml, infra.yml y unity.yml
├── CLAUDE.md                 Reglas del proyecto para los agentes
└── Legado.sln
```

## Requisitos

| Para… | Necesitas |
| --- | --- |
| Reglas del juego (`Legado.Core`) | [.NET SDK 8](https://dotnet.microsoft.com/download) |
| Módulo de Nakama | Node.js 22 y npm |
| Entorno local | Docker con Docker Compose |
| Cliente Unity (Windows) | Unity Hub, editor `6000.3.26f1`, .NET SDK 8 y una cuenta de Unity gratuita (ver [runbook del cliente](docs/client/README.md)) |
| Infraestructura en AWS | Terraform ≥ 1.11, AWS CLI v2 y una cuenta de AWS (ver runbook) |

## Primeros pasos

```bash
git clone https://github.com/sugarth79-stack/legado.git
cd legado
```

### Reglas del juego

```bash
dotnet test Legado.sln
```

Si tu entorno no tiene acceso a nuget.org, `scripts/test-local.sh [filtro]` ejecuta los mismos tests con el sustituto local de xUnit de `tools/`.

### Cliente Unity

En Windows, antes de abrir `client/` en Unity Hub:

```powershell
.\scripts\sync-unity-libs.ps1
```

La guía completa (licencia, apertura, controles, qué es provisional) está en [`docs/client/README.md`](docs/client/README.md).

### Módulo de Nakama

```bash
npm --prefix nakama ci
npm --prefix nakama test
npm --prefix nakama run build   # genera nakama/build/index.js
```

### Entorno local (Nakama + PostgreSQL)

```bash
npm --prefix nakama ci && npm --prefix nakama run build
docker compose -f local/docker-compose.yml up -d --wait
```

- API: <http://127.0.0.1:7350>
- Consola: <http://127.0.0.1:7351> (credenciales de solo desarrollo local; ver [`local/README.md`](local/README.md))

Prueba de humo completa (levanta, llama a la RPC `ping` y lo baja todo):

```bash
scripts/local-smoke.sh
```

> La prueba de humo ejecuta `down -v` y **borra la base de datos local**.

## Infraestructura en AWS

El entorno `dev` está pensado para costar lo mínimo y encenderse solo cuando se usa: unos **4-6 €/mes** con ~40 h de uso. Nada se despliega automáticamente: `terraform apply` se ejecuta siempre a mano tras revisar el plan.

Todo el proceso, desde crear la cuenta hasta destruirlo todo, está en el runbook: **[`docs/infra/README.md`](docs/infra/README.md)**.

Una vez desplegado:

```bash
scripts/aws-dev.sh up      # arranca Nakama (1 tarea)
scripts/aws-dev.sh status  # estado e IP pública
scripts/aws-dev.sh down    # lo apaga (Aurora se pausa sola)
```

## Integración continua

| Workflow | Qué comprueba |
| --- | --- |
| [`core-tests.yml`](.github/workflows/core-tests.yml) | `dotnet test` de `Legado.Core.Tests` y `Legado.Client.Logic.Tests` en cada push y pull request |
| [`infra.yml`](.github/workflows/infra.yml) | `terraform fmt` y `validate`, tflint con el ruleset de AWS, checkov, tests y build del módulo de Nakama, imagen arm64, prueba de humo con docker-compose y, si están configuradas las variables del repositorio, `terraform plan` del entorno dev con OIDC |
| [`unity.yml`](.github/workflows/unity.yml) | Tests EditMode de Unity y build de Windows con GameCI; sube los artefactos `unity-test-results` y `Legado-Windows`. Necesita los secretos `UNITY_LICENSE`, `UNITY_EMAIL` y `UNITY_PASSWORD`; si faltan, omite los jobs de Unity sin fallar |

El CI **nunca** aplica cambios en AWS.

## Cómo se desarrolla

El diseño lo decide Nacho; el desarrollo lo hace un **equipo de agentes de IA** definido en [`.claude/agents/`](.claude/agents/):

| Agente | Función |
| --- | --- |
| `productor` | Planifica subproyectos, reparte tareas y lleva a Nacho las preguntas de diseño |
| `disenador-sistemas` | Traduce el GDD a tablas y fórmulas de balance |
| `narrativa` | Misiones y diálogos de las tres facciones, en español e inglés |
| `dev-core` | Reglas del juego en `Legado.Core` con TDD |
| `dev-cliente-unity` | Cliente Unity |
| `dev-servidor` | Servidor autoritativo, módulos de Nakama y red |
| `devops-aws` | Terraform, CI/CD y costes |
| `qa-revisor` | Revisa cada tarea contra su plan y el GDD |
| `datos-contenido` | Contenido masivo en JSON a partir de tablas aprobadas |

El ciclo de cada subproyecto es: **diseño** (`docs/superpowers/specs/`) → **plan** por tareas (`docs/superpowers/plans/`) → **implementación** tarea a tarea, cada una revisada por un agente distinto → **revisión final** de la rama → **Pull Request** con el CI en verde.

Regla principal: **nadie inventa diseño**. Si al GDD le falta un dato, se pregunta a Nacho. Las reglas completas están en [`CLAUDE.md`](CLAUDE.md).

## Hoja de ruta

Detalle completo en [`docs/superpowers/plans/2026-11-26-roadmap.md`](docs/superpowers/plans/2026-11-26-roadmap.md).

| # | Subproyecto | Estado |
| --- | --- | --- |
| 0 | Reglas del juego (`Legado.Core`) | ✅ Hecho |
| 1 | Infraestructura de desarrollo | ✅ Hecho (pendiente de desplegar en AWS) |
| 2 | Cliente Unity base | 🚧 En curso (pendiente del primer CI de Unity) |
| 3 | Primera versión jugable (un jugador) | Pendiente |
| 4 | Multijugador | Pendiente |
| 5 | Beta privada con amigos | Pendiente |
| 6 | Barco y navegación | Pendiente |
| 7 | Tripulación NPC y personaje desconectado | Pendiente |
| 8 | Oficios, monedas y mercado | Pendiente |
| 9 | Contenido de los tres mares de facción | Pendiente |
| 10 | La Garganta y Aguas Bravas | Pendiente |
| 11 | Mar del Rey Ahogado | Pendiente |
| 12 | El Legado y temporadas | Pendiente |
| 13 | Apertura al público | Pendiente |

## Documentación

| Documento | Contenido |
| --- | --- |
| [GDD](docs/superpowers/specs/2026-11-26-legado-design.md) | Diseño del juego (fuente de verdad) |
| [Hoja de ruta](docs/superpowers/plans/2026-11-26-roadmap.md) | Subproyectos, dependencias y equipo de agentes |
| [Plan de Legado.Core](docs/superpowers/plans/2026-11-26-legado-core.md) | Subproyecto 0 |
| [Diseño](docs/superpowers/specs/2026-11-30-infra-dev-design.md) y [plan](docs/superpowers/plans/2026-11-30-infra-dev.md) de infraestructura | Subproyecto 1 |
| [Diseño](docs/superpowers/specs/2026-11-30-cliente-unity-design.md) y [plan](docs/superpowers/plans/2026-11-30-cliente-unity.md) del cliente Unity | Subproyecto 2 |
| [Runbook del cliente Unity](docs/client/README.md) | Licencia, abrir el proyecto, controles, descargar el build, valores provisionales |
| [Runbook de infraestructura](docs/infra/README.md) | Crear la cuenta, desplegar, encender, apagar y costes |
| [Entorno local](local/README.md) | Uso de docker-compose y prueba de humo |

## Convenciones

- **Idioma:** documentación, comentarios y mensajes de commit en español; identificadores de código en inglés.
- **Commits:** [Conventional Commits](https://www.conventionalcommits.org/es/) (`feat(core): …`, `fix(infra): …`, `docs: …`, `ci: …`).
- **Ramas:** `feature/<nombre>` y fusión a `master` mediante Pull Request con el CI en verde.
- **Calidad:** TDD en todo el código con lógica y commits pequeños.
- **Reglas de juego:** viven solo en `src/Legado.Core` y no se duplican en el cliente ni en el servidor.
- **Textos del juego:** todo texto visible se localiza en español e inglés; nunca se escribe en el código.
- **Secretos:** ningún secreto, ID de cuenta, correo ni IP en el repositorio. Se usan variables y ficheros `*.example`.

## Propiedad intelectual

*El Legado del Rey Ahogado* es un mundo **original**. Se inspira en el tono de las aventuras de piratas y de One Piece, pero no usa nombres, personajes, lugares, arcos ni textos de esa obra, que pertenece a sus respectivos titulares. Cualquier aportación debe respetar esta regla.

## Licencia

Todavía no se ha elegido licencia. Hasta que se añada un fichero `LICENSE`, **todos los derechos están reservados** por el autor del proyecto.
