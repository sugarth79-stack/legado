# Runbook del cliente Unity

Esta guía lleva de cero a tener el cliente base del subproyecto 2 funcionando en tu PC con Windows y compilándose en GitHub Actions. El diseño está en [`docs/superpowers/specs/2026-11-30-cliente-unity-design.md`](../superpowers/specs/2026-11-30-cliente-unity-design.md) y el plan en [`docs/superpowers/plans/2026-11-30-cliente-unity.md`](../superpowers/plans/2026-11-30-cliente-unity.md).

El cliente es un trozo de isla low-poly con un personaje, un muñeco de prácticas y tres habilidades de prueba, con controles y cámara estilo WoW. Las reglas de combate viven en `Legado.Core`; Unity solo las representa. La interfaz está en español e inglés.

> **Estado:** el código de Unity se escribió sin acceso a un editor. Solo se considera verificado cuando el CI de Unity (sección 7) esté en verde y lo hayas abierto tú. Ver [Riesgos conocidos](#9-riesgos-conocidos-de-la-primera-ejecución).

## 1. Requisitos en tu PC

- Windows con una cuenta de Unity gratuita (https://id.unity.com).
- **Unity Hub** y el editor **exactamente** en la versión de `client/ProjectSettings/ProjectVersion.txt`: `6000.3.26f1` (Unity 6.3 LTS). Instálalo desde el Hub con el módulo **Windows Build Support**. IL2CPP es opcional: el build actual no lo necesita.
- **.NET SDK 8** (https://dotnet.microsoft.com/download), para compilar las DLL de reglas.
- Git.

## 2. Licencia de Unity para el CI (una sola vez)

El CI usa GameCI y necesita tu licencia Unity Personal gratuita como secretos de GitHub. Referencia oficial: https://game.ci/docs/github/activation

1. En Unity Hub: **Preferencias → Licencias → Añadir → licencia personal gratuita**.
2. La licencia queda en el fichero `C:\ProgramData\Unity\Unity_lic.ulf`.
3. En GitHub, en el repositorio, **Settings → Secrets and variables → Actions → New repository secret**, crea tres secretos:

| Secreto | Contenido |
| --- | --- |
| `UNITY_LICENSE` | El contenido completo del fichero `Unity_lic.ulf` |
| `UNITY_EMAIL` | El correo de tu cuenta de Unity |
| `UNITY_PASSWORD` | La contraseña de tu cuenta de Unity |

Avisos:

- Si el CI falla por la licencia, **cierra la sesión en Unity Hub** después de copiar el `.ulf` y vuelve a lanzar el workflow: una licencia en uso en el Hub puede bloquear la activación en el CI.
- La **verificación en dos pasos** de la cuenta de Unity impide la activación en el CI (decisión tuya del 30-11-2026). Si la tienes activada, la activación en CI no funcionará.
- No pegues estos valores en ningún fichero del repositorio, issue ni mensaje de commit.

Si faltan los secretos (o el workflow viene de un PR desde un fork), `unity.yml` **no falla**: el job `check-secrets` emite un aviso y se omiten los jobs de tests y build.

## 3. Preparar el proyecto en tu PC

Desde la raíz del repositorio, en PowerShell:

```powershell
.\scripts\sync-unity-libs.ps1
```

Compila `Legado.Core` y `Legado.Client.Logic` en Release y copia las DLL (y PDB) a `client/Assets/Plugins/Legado/`. Esas DLL no se versionan (están en `client/.gitignore`), así que repite el comando cada vez que cambie algo en `src/`. Hazlo **antes** de abrir el proyecto en Unity. En Linux/macOS/CI el equivalente es `scripts/sync-unity-libs.sh`.

## 4. Abrir y jugar

1. En Unity Hub: **Add → Add project from disk** y elige la carpeta `client/`. Ábrelo con el editor `6000.3.26f1`. La primera apertura tarda: importa paquetes (URP, Input System, glTFast) y assets.
2. Ejecuta el menú **Legado → Configurar proyecto**. Crea el asset de URP, la escena y los ajustes de build, y es idempotente (puedes repetirlo).
3. Si Unity o la consola piden reiniciar (cambio de Input System), cierra y vuelve a abrir el editor. En la primera apertura puede aparecer un diálogo del Input System: acepta **Yes** para activar el nuevo backend.
4. Abre `Assets/Scenes/Main.unity`.
5. Pulsa **Play**. El mundo de prueba (isla, personaje y muñeco de prácticas a 10 m) lo monta en tiempo de ejecución `WorldBootstrap`.

## 5. Controles (esquema WoW)

| Entrada | Acción |
| --- | --- |
| W / S | Avanzar / retroceder |
| A / D | Girar a izquierda / derecha (con el botón derecho pulsado: desplazamiento lateral) |
| Q / E | Desplazamiento lateral (siempre) |
| Espacio | Saltar |
| Clic derecho + arrastrar | Gira la cámara y el personaje; mientras está pulsado, A / D son desplazamiento lateral |
| Clic izquierdo + arrastrar | Gira solo la cámara |
| Ambos botones | Avanzar |
| Rueda del ratón | Zoom de la cámara |
| Tab | Siguiente objetivo (el más cercano a ≤ 40 m y dentro del cono frontal de 90°; de nuevo, el siguiente por distancia) |
| Clic izquierdo sobre un enemigo | Lo selecciona |
| Esc | Deselecciona |
| 1 / 2 / 3 | Ataque básico / Golpe fuerte / Disparo |
| 4 / 5 / 6 | Huecos vacíos de la barra de acciones |

También hay un selector de idioma (español / inglés) en la interfaz.

## 6. Descargar el ejecutable de CI

1. En GitHub, pestaña **Actions → Cliente Unity**, abre una ejecución en verde.
2. En **Artifacts**, descarga **`Legado-Windows`** (se conserva 14 días). Contiene el build de `StandaloneWindows64` con `Legado.exe`.
3. Descomprime y ejecuta `Legado.exe`.

El mismo workflow sube el artefacto **`unity-test-results`** con los resultados de los tests EditMode (se sube siempre, incluso si fallan).

## 7. Cómo funciona el CI

El workflow [`unity.yml`](../../.github/workflows/unity.yml) se lanza en push y pull request que toquen `client/`, `src/`, `scripts/sync-unity-libs.*` o el propio workflow:

1. `check-secrets`: comprueba los tres secretos; si faltan, avisa y omite lo demás.
2. `tests`: sincroniza las DLL y ejecuta los tests EditMode con GameCI.
3. `build-windows`: tras los tests, compila con `Legado.Client.Editor.BuildScript.BuildWindows` y sube `Legado-Windows`.

## 8. Qué es provisional

Nada de lo siguiente es diseño del juego. Vive en `client/Assets/Scripts/Provisional/` (`ProvisionalValues.cs`), no en `Legado.Core`.

**Habilidades de prueba y muñeco** (tabla del diseño del cliente):

| Id | Tipo | Alcance | Lanzamiento | Recarga | Daño | Se interrumpe al moverse |
| --- | --- | --- | --- | --- | --- | --- |
| `test_basic_attack` | Cuerpo a cuerpo | 3 m | 0 s | 0 s (ritmo 1,5 s, aplicado como recarga) | 5 | No |
| `test_heavy_strike` | Cuerpo a cuerpo | 3 m | 0 s | 6 s | 20 | No |
| `test_shot` | Distancia | 30 m | 2 s | 0 s | 15 | Sí |

Muñeco de prácticas: 500 de vida, se regenera por completo 5 s después del último golpe y nunca muere (a 0 se queda en 0 hasta regenerarse).

**Valores técnicos de tacto** (a revisar, sin decisión de diseño detrás):

| Valor | Ahora |
| --- | --- |
| Gravedad | -20 m/s² |
| Velocidad inicial del salto | 7 m/s |
| Velocidad de movimiento | 6 m/s |
| Giro con teclado | 180 °/s |
| Sensibilidad de la cámara | 0,25 °/píxel |
| Umbral de arrastre del ratón | 5 px |
| Paso de zoom por rueda | 1 m |
| Cabeceo de la cámara (límites) | -30° a 75° |
| Cabeceo inicial de la cámara | 20° |
| Distancia de la cámara (límites) | 2 m a 20 m |
| Distancia inicial de la cámara | 8 m |
| Distancia del muñeco al personaje | 10 m |
| Tamaño del suelo | 100 m × 100 m |
| Duración del mensaje de error | 2 s |

**Preguntas de diseño pendientes para Nacho** (el cliente hace ahora lo indicado; no se ha decidido nada):

1. Velocidad hacia atrás: hoy es igual que hacia delante (6 m/s). ¿Debe ser menor?
2. Tab sin candidatos (nadie en rango y cono): hoy conserva el objetivo actual. ¿Es lo correcto?
3. El alcance se mide en horizontal, de centro a centro. ¿Es lo que quieres, o debe contar el tamaño del objetivo?
4. ¿Saltar interrumpe un lanzamiento en curso?
5. Lanzar una habilidad con lanzamiento mientras te mueves: hoy el lanzamiento empieza y se interrumpe en el fotograma siguiente. ¿Debe rechazarse directamente al intentarlo?
6. A/D como movimiento lateral mientras se mantiene el botón derecho: ¿confirmas que es lo que quieres?
7. Girar no interrumpe el Disparo (solo moverse lo hace): ¿es lo correcto?
8. Separador decimal en español: hoy los números salen con punto ("1.2"). ¿Debe ser coma?
9. Título de la ventana del .exe: hoy es "client". ¿Qué título quieres?
10. ¿La recarga global es común a todas las habilidades?
11. Al seleccionar con clic, ¿hay un límite de distancia?

## 9. Riesgos conocidos de la primera ejecución

El código de Unity no se ha podido compilar sin el editor. Es posible que el primer CI falle por:

- **`activeInputHandler`**: resuelto. `client/ProjectSettings/ProjectSettings.asset` está versionado con el Input System nuevo como único manejador, generado por Unity en el CI. Sin él, el build fallaba con "script class layout is incompatible between the editor and the player".
- **Importación de glTFast**: los modelos `.glb` de Kenney (CC0, ver [`client/CREDITS.md`](../../client/CREDITS.md)) se importan con glTFast. Si falla, el plan prevé primitivas de Unity como sustituto.
- **Ficheros `.meta` sin versionar**: todavía no están en el repositorio, porque se generan al abrir el proyecto. **Nacho los commiteará tras la primera apertura** en Unity (junto con el resto de `ProjectSettings/` que genere el editor). Sin ellos, el CI genera `.meta` nuevos en cada ejecución, lo que es válido pero hace inestables las referencias entre assets.

## 10. Créditos y licencias

Los modelos 3D son CC0 de Kenney. Origen, commit y licencia en [`client/CREDITS.md`](../../client/CREDITS.md).
