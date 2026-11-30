# Cliente Unity base (subproyecto 2) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Cliente Unity jugable mínimo (Windows): personaje low-poly con controles/cámara WoW que combate contra un muñeco de prácticas con tres habilidades de prueba, HUD en español/inglés, reglas en `Legado.Core`, compilado y probado en CI con GameCI.

**Architecture:** Reglas de combate en `src/Legado.Core` (C#, sin Unity). Lógica de cliente sin Unity en `src/Legado.Client.Logic` (cámara, entrada, localización, formato de HUD). Ambas se compilan a DLL y se copian a `client/Assets/Plugins/Legado/`. El proyecto Unity (`client/`) contiene adaptadores MonoBehaviour finos, escena/config generadas por un script de editor y el mundo montado en tiempo de ejecución.

**Tech Stack:** C# 9 / netstandard2.1, xUnit, Unity 6.3 LTS (6000.3.x), URP, Input System, glTFast, Unity Test Framework, GameCI (game-ci/unity-test-runner@v4, game-ci/unity-builder@v4).

**Spec:** `docs/superpowers/specs/2026-11-30-cliente-unity-design.md`

## Global Constraints

- `Legado.Core` y `Legado.Client.Logic`: netstandard2.1, `LangVersion 9.0`, `Nullable enable`, sin paquetes NuGet, namespaces con bloque `{}` (C# 9), sin referencias a UnityEngine. Tiempo siempre inyectado como `double` en segundos; nada de `DateTime.Now` ni estado global.
- Tests xUnit en `tests/*.Tests` (net8.0), ejecutables aquí con `scripts/test-local.sh` (sustituto de xUnit; nuget.org bloqueado) y en CI con `dotnet test Legado.sln`.
- Unity: editor exacto 6000.3.x LTS (la tarea 5 fija el parche concreto disponible en GameCI); render URP; solo Input System nuevo (`activeInputHandler` = Input System); plataforma de build `StandaloneWindows64`.
- Habilidades de prueba y muñeco: valores EXACTOS de la tabla del spec ("Habilidades de prueba (PROVISIONALES)"); viven en el cliente en `client/Assets/Scripts/Provisional/` con un comentario `// PROVISIONAL: no es diseño del juego` en cada fichero; nunca en `Legado.Core`.
- Controles: exactamente los de la sección "Controles (esquema WoW)" del spec.
- Todo texto visible sale de `es.json`/`en.json` por clave; ambos ficheros con el mismo conjunto de claves (test). Idioma por defecto: español.
- Assets: solo CC0 o código MIT; cada asset en `client/CREDITS.md` con origen, autor y licencia.
- DLLs copiadas a `client/Assets/Plugins/Legado/` NO se versionan (las genera `scripts/sync-unity-libs.*` y el CI).
- Identificadores en inglés; comentarios, documentación y commits en español.
- En este entorno no hay Unity: el código Unity se verifica en CI de GameCI cuando existan los *secrets* `UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD`. Hasta entonces, revisión estática.

## Review Focus

1. Tab con varios enemigos a igual distancia o ninguno en el cono → selección determinista o ninguna, sin excepciones (tarea 2).
2. Lanzar `test_shot` y moverse en el último instante → se interrumpe y NO hace daño ni pone recarga (tarea 1).
3. Golpe fuerte durante su recarga o sin objetivo / fuera de alcance → rechazado con motivo, sin efectos (tarea 1).
4. Muñeco a 0 de vida que sigue recibiendo golpes → vida no negativa; regeneración 5 s tras el ÚLTIMO golpe (tarea 2).
5. Clave de texto inexistente o idioma sin traducir → se muestra la clave entre corchetes, nunca excepción (tarea 3).

---

### Task 1: Habilidades, recargas y lanzamiento en Legado.Core

**Files:**
- Create: `src/Legado.Core/Combat/Abilities/AbilityDefinition.cs`, `CooldownTracker.cs`, `CastController.cs`, `AbilityUseResult.cs`
- Test: `tests/Legado.Core.Tests/Combat/Abilities/CooldownTrackerTests.cs`, `CastControllerTests.cs`

**Interfaces:**
- Produces: `sealed record AbilityDefinition(string Id, double Range, double CastTime, double Cooldown, int Damage, bool InterruptedByMovement)` (valida: Id no vacío, valores ≥ 0, Damage ≥ 0). `enum AbilityUseResult { Started, Completed, OnCooldown, NoTarget, OutOfRange, AlreadyCasting }`. `sealed class CooldownTracker { bool IsReady(string id, double now); double Remaining(string id, double now); void Trigger(AbilityDefinition a, double now); }`. `sealed class CastController { AbilityDefinition? Current { get; } double Progress(double now); AbilityUseResult TryUse(AbilityDefinition a, bool hasTarget, double distance, double now, CooldownTracker cd); void NotifyMoved(double now); AbilityDefinition? Update(double now); }` — `TryUse` comprueba en este orden: casting en curso → `AlreadyCasting`; recarga → `OnCooldown`; sin objetivo → `NoTarget`; distancia > Range → `OutOfRange`; CastTime 0 → aplica recarga y devuelve `Completed`; si no → `Started`. `Update` devuelve la habilidad cuando el lanzamiento termina (y aplica la recarga entonces); `NotifyMoved` cancela un lanzamiento con `InterruptedByMovement` sin aplicar recarga.

- [ ] **Step 1: Tests que fallan** (nombres orientativos): `Instant_ability_completes_and_starts_cooldown`, `Ability_on_cooldown_is_rejected_until_remaining_reaches_zero` (6 s: rechazada a 5,99, lista a 6,0), `No_target_and_out_of_range_are_rejected_without_side_effects`, `Cast_completes_after_cast_time_and_then_applies_cooldown` (2 s), `Moving_interrupts_cast_without_cooldown_or_completion` (mover a 1,99 s → `Update(2.0)` devuelve null), `Movement_does_not_interrupt_non_interruptible`, `Cannot_start_while_casting`, `Progress_goes_from_0_to_1`, validación de `AbilityDefinition`.
- [ ] **Step 2:** `scripts/test-local.sh Abilities` → FAIL. **Step 3:** implementar. **Step 4:** PASS + suite completa.
- [ ] **Step 5: Commit**: `feat(core): habilidades con recarga y lanzamiento interrumpible`

### Task 2: Selección de objetivo y vida con regeneración en Legado.Core

**Files:**
- Create: `src/Legado.Core/Combat/Targeting/TargetCandidate.cs`, `TargetSelector.cs`, `src/Legado.Core/Combat/Health.cs`
- Test: `tests/Legado.Core.Tests/Combat/Targeting/TargetSelectorTests.cs`, `tests/Legado.Core.Tests/Combat/HealthTests.cs`

**Interfaces:**
- Produces: `readonly record struct Vec2(double X, double Z)` en `Legado.Core.Combat` (plano horizontal). `sealed record TargetCandidate(string Id, Vec2 Position)`. `static string? TargetSelector.Next(Vec2 origin, Vec2 forward, IReadOnlyList<TargetCandidate> candidates, string? currentId, double maxRange, double coneDegrees)` — filtra por distancia ≤ maxRange y ángulo ≤ cone/2 respecto a `forward`; ordena por distancia y, a igualdad, por `Id` ordinal; si `currentId` está en la lista devuelve el siguiente (cíclico), si no el primero; lista vacía → null. `sealed class Health { Health(int max, double regenDelay); int Current; int Max; void ApplyDamage(int amount, double now); void Update(double now); }` — vida nunca < 0; si pasan `regenDelay` s desde el último daño, vuelve a `Max` en `Update`.

- [ ] **Step 1: Tests que fallan**: dentro/fuera del cono de 90° y del rango 40; orden por distancia; desempate por Id; ciclo con Tab; `currentId` que ya no es candidato → primero; sin candidatos → null; `forward` (0,0) → `ArgumentException`. Health: daño, mínimo 0, regeneración completa a los 5 s del último golpe y no antes (golpe a t=3 retrasa hasta t=8), daño negativo → excepción.
- [ ] **Step 2-4:** RED → implementar → GREEN (focal + suite).
- [ ] **Step 5: Commit**: `feat(core): selección de objetivo por cono y vida con regeneración`

### Task 3: Librería Legado.Client.Logic

**Files:**
- Create: `src/Legado.Client.Logic/Legado.Client.Logic.csproj` (como Legado.Core), `Camera/OrbitCamera.cs`, `Input/MovementIntent.cs`, `Input/MovementMapper.cs`, `Localization/Localizer.cs`, `Hud/HudFormat.cs`, `Localization/es.json`, `Localization/en.json` (como `EmbeddedResource`)
- Create: `tests/Legado.Client.Logic.Tests/` (net8.0, mismo patrón LocalShim que `tests/Legado.Core.Tests`)
- Modify: `Legado.sln` (añadir ambos), `scripts/test-local.sh` (compilar y ejecutar también el nuevo proyecto de tests)

**Interfaces:**
- `sealed class OrbitCamera { double Yaw; double Pitch; double Distance; void Rotate(double dxDegrees, double dyDegrees); void Zoom(double delta); (double x, double y, double z) OffsetFromTarget(); }` — pitch limitado a [-30, 75]°, distancia [2, 20] m, inicial 8 m y pitch 20°.
- `readonly record struct MovementIntent(double Forward, double Strafe, double Turn, bool Jump)`; `static MovementIntent MovementMapper.Map(bool w, bool s, bool a, bool d, bool q, bool e, bool space, bool leftMouse, bool rightMouse)` — W o (izq+der) = avanzar; S retrocede; A/D giran salvo con botón derecho, que los convierte en lateral; Q/E siempre lateral; valores en [-1, 1].
- `sealed class Localizer { Localizer(IReadOnlyDictionary<string, IReadOnlyDictionary<string,string>> tables, string language); string Language { get; set; } string Get(string key); IReadOnlyCollection<string> Languages; static Localizer FromEmbeddedResources(); }` — clave inexistente → `"[" + key + "]"`.
- `static string HudFormat.Cooldown(double remainingSeconds)` ("" si ≤ 0, "6", "1.2" bajo 2 s con cultura invariante); `static string HudFormat.Health(int current, int max)` ("350 / 500").
- Claves mínimas de `es.json`/`en.json`: `ability.test_basic_attack.name`, `ability.test_heavy_strike.name`, `ability.test_shot.name`, `target.none`, `target.training_dummy`, `cast.interrupted`, `error.on_cooldown`, `error.no_target`, `error.out_of_range`, `error.already_casting`, `settings.language`, `language.es`, `language.en`.

- [ ] **Step 1: Tests que fallan**: límites de cámara; mapeo de entrada (tabla de combinaciones, incluido A con botón derecho → lateral); localizador (es por defecto, cambio a en, clave ausente, idioma inexistente → `ArgumentException`); **paridad de claves es/en** cargando los recursos embebidos; HudFormat.
- [ ] **Step 2-4:** RED → implementar → GREEN; `dotnet build -c Release` de la librería sin avisos.
- [ ] **Step 5: Commit**: `feat(client): lógica de cliente sin Unity (cámara, entrada, idiomas, HUD)`

### Task 4: Script de sincronización de DLLs

**Files:**
- Create: `scripts/sync-unity-libs.ps1` (Windows, para Nacho), `scripts/sync-unity-libs.sh` (CI/Linux), `client/.gitignore` (Library/, Temp/, Obj/, Build/, Builds/, Logs/, UserSettings/, *.csproj, *.sln en client, `Assets/Plugins/Legado/*.dll*` y sus `.meta`)

- [ ] **Step 1:** ambos scripts: `dotnet build -c Release` de `src/Legado.Core` y `src/Legado.Client.Logic`, copiar `.dll` (y `.pdb`) a `client/Assets/Plugins/Legado/`; salir con error si falla. El `.sh` admite `--configfile` opcional para entornos sin nuget.org.
- [ ] **Step 2: Verificar**: `bash scripts/sync-unity-libs.sh` aquí produce las dos DLL en la carpeta; `shellcheck`; el `.ps1` revisado estáticamente (sintaxis PowerShell válida si `pwsh` está disponible).
- [ ] **Step 3: Commit**: `chore(client): script para copiar las DLL de reglas a Unity`

### Task 5: Esqueleto del proyecto Unity

**Files:**
- Create: `client/Packages/manifest.json`, `client/ProjectSettings/ProjectVersion.txt`, `client/Assets/Scripts/Legado.Client.asmdef`, `client/Assets/Editor/Legado.Client.Editor.asmdef`, `client/Assets/Editor/ProjectSetup.cs`, `client/Assets/Editor/BuildScript.cs`, `client/Assets/Tests/EditMode/Legado.Client.Tests.EditMode.asmdef`, `client/Assets/Tests/EditMode/SmokeTests.cs`

- [ ] **Step 1:** Fijar la versión exacta 6000.3.x LTS que exista como imagen de GameCI (buscar en la documentación de GameCI / Docker Hub `unityci/editor`; si no puede comprobarse, la última 6000.3 LTS publicada por Unity y anotarlo). Paquetes en `manifest.json` con versiones compatibles con 6000.3: `com.unity.render-pipelines.universal`, `com.unity.inputsystem`, `com.unity.test-framework`, `com.unity.ugui`, `com.unity.cloud.gltfast`, más los módulos por defecto necesarios (`com.unity.modules.*` usados: physics, animation, ui, imgui, jsonserialize, audio).
- [ ] **Step 2:** asmdefs: runtime referencia `Unity.InputSystem`, `UnityEngine.UI`, `Unity.RenderPipelines.Universal.Runtime`, `glTFast` y las DLL `Legado.Core.dll`/`Legado.Client.Logic.dll` (`overrideReferences` + `precompiledReferences`); editor solo Editor; tests EditMode referencian runtime + `UnityEngine.TestRunner`/`UnityEditor.TestRunner` + nunit.
- [ ] **Step 3:** `ProjectSetup.Run()` (menú `Legado/Configurar proyecto` y llamable por `-executeMethod`): crea/asigna un `UniversalRenderPipelineAsset` en `Assets/Settings/`, fija Input System como manejador activo, crea `Assets/Scenes/Main.unity` con un GameObject `WorldBootstrap` (componente de la tarea 7 añadido por nombre de tipo si existe) y lo pone como única escena de build. `BuildScript.BuildWindows()`: llama a `ProjectSetup.Run()` y compila `StandaloneWindows64` en `Builds/Windows/Legado.exe`, saliendo con código ≠ 0 si falla.
- [ ] **Step 4:** `SmokeTests`: las DLL cargan (`typeof(Legado.Core.Combat.Abilities.CastController)` y `typeof(Legado.Client.Logic.Localization.Localizer)` no nulos) y `Localizer.FromEmbeddedResources().Get("target.none")` devuelve texto no vacío.
- [ ] **Step 5: Verificar**: JSON válidos; revisión estática del C#. (Compilación real en CI, tarea 9.)
- [ ] **Step 6: Commit**: `feat(client): esqueleto del proyecto Unity 6.3 con URP, Input System y build por código`

### Task 6: Assets CC0 de Kenney

**Files:**
- Create: `client/Assets/Art/Kenney/<kit>/*.glb` (solo lo necesario: personaje y 3-6 piezas de terreno/decoración), `client/CREDITS.md`

- [ ] **Step 1:** Obtener los `.glb` de los Starter Kits CC0 de `github.com/KenneyNL` (p. ej. `Starter-Kit-3D-Platformer`: `character.glb` con animaciones `idle`/`walk`/`jump`, plataformas y hierba). Comprobar en el README del kit que los modelos son CC0 y citarlo.
- [ ] **Step 2:** `client/CREDITS.md`: tabla fichero → kit, autor (Kenney, kenney.nl), licencia (CC0 1.0) y URL de origen; nota de que el código de los kits (MIT) no se incluye.
- [ ] **Step 3: Commit**: `chore(client): modelos CC0 de Kenney y créditos`

### Task 7: Mundo, personaje, cámara y objetivos

**Files:**
- Create: `client/Assets/Scripts/World/WorldBootstrap.cs`, `client/Assets/Scripts/Player/PlayerController.cs`, `client/Assets/Scripts/Player/PlayerInputReader.cs`, `client/Assets/Scripts/Player/ThirdPersonCamera.cs`, `client/Assets/Scripts/Combat/Targetable.cs`, `client/Assets/Scripts/Combat/TargetingController.cs`, `client/Assets/Scripts/Provisional/TrainingDummy.cs`, `client/Assets/Scripts/Provisional/ProvisionalValues.cs`

- [ ] **Step 1:** `WorldBootstrap` (en `Awake`): luz direccional, suelo (piezas glb de Kenney instanciadas con glTFast o, si falla la carga, primitivas), personaje con `CharacterController`, cámara con `ThirdPersonCamera`, y un muñeco de prácticas a 10 m.
- [ ] **Step 2:** `PlayerInputReader` lee teclado/ratón con Input System (acciones creadas en código, sin `.inputactions`) y produce `MovementIntent` vía `MovementMapper`; `PlayerController` mueve con `CharacterController` (velocidad 6 m/s, giro 180°/s, salto con gravedad), y anima idle/walk/jump; `ThirdPersonCamera` usa `OrbitCamera` y aplica los arrastres de ratón según el esquema WoW (izquierdo: solo cámara; derecho: cámara y personaje).
- [ ] **Step 3:** `TargetingController`: Tab → `TargetSelector.Next` con los `Targetable` de la escena (40 m, 90°); clic izquierdo sin arrastre sobre un `Targetable` (raycast) lo selecciona; Esc deselecciona. `ProvisionalValues` contiene los números de la tabla del spec. `TrainingDummy` envuelve `Health(500, 5)`.
- [ ] **Step 4: Tests EditMode** solo donde no requieran escena (p. ej. construcción de `TrainingDummy` con valores provisionales). Revisión estática. (Compilación en CI.)
- [ ] **Step 5: Commit**: `feat(client): mundo de prueba, personaje con controles WoW y selección de objetivo`

### Task 8: Combate, HUD e idioma

**Files:**
- Create: `client/Assets/Scripts/Provisional/TestAbilities.cs`, `client/Assets/Scripts/Combat/PlayerCombat.cs`, `client/Assets/Scripts/UI/HudBuilder.cs`, `client/Assets/Scripts/UI/ActionBarView.cs`, `client/Assets/Scripts/UI/TargetFrameView.cs`, `client/Assets/Scripts/UI/CastBarView.cs`, `client/Assets/Scripts/UI/FloatingDamage.cs`, `client/Assets/Scripts/UI/LanguageSelectorView.cs`, `client/Assets/Scripts/UI/LocalizationHub.cs`

- [ ] **Step 1:** `TestAbilities`: las tres `AbilityDefinition` con los valores exactos del spec (más el ritmo de 1,5 s del ataque básico como recarga mínima del propio ataque básico, documentado como provisional). `PlayerCombat`: teclas 1-3 → `CastController.TryUse` con objetivo y distancia actuales; `NotifyMoved` cuando el personaje se desplaza; al completar, `TrainingDummy.ApplyDamage` y número flotante; mensajes de error localizados (`error.*`, `cast.interrupted`) en pantalla 2 s. Teclas 4-6: huecos vacíos.
- [ ] **Step 2:** HUD con uGUI construido por código (`HudBuilder`): barra de acciones 1-6 con nombre localizado y recarga (`HudFormat.Cooldown`), marco de objetivo con nombre y vida (`HudFormat.Health`), barra de lanzamiento, selector de idioma (es/en) que cambia `Localizer.Language` y refresca todo (`LocalizationHub` con evento de cambio). Ningún literal visible en código.
- [ ] **Step 3: Tests EditMode**: `TestAbilities` coincide con la tabla del spec; `LocalizationHub` refresca suscriptores al cambiar idioma.
- [ ] **Step 4: Commit**: `feat(client): combate de prueba, HUD y selector de idioma`

### Task 9: CI de Unity con GameCI

**Files:**
- Create: `.github/workflows/unity.yml`

- [ ] **Step 1:** Disparadores `push`/`pull_request` con `paths` en `client/**`, `src/**`, `scripts/sync-unity-libs.*`, `.github/workflows/unity.yml`. `permissions: contents: read`. Job `check-secrets` que expone si `UNITY_LICENSE` existe; si no, los jobs de Unity se omiten con un aviso (`::warning::`), no fallan.
- [ ] **Step 2:** Job `tests`: checkout (con LFS si se usa), `actions/setup-dotnet` 8.0.x, `scripts/sync-unity-libs.sh`, caché de `client/Library` (`actions/cache` con clave por hash de `client/Assets/**`, `client/Packages/**`, `client/ProjectSettings/**`), `game-ci/unity-test-runner@v4` con `projectPath: client`, `testMode: editmode`, `unityVersion` de `ProjectVersion.txt` (auto), secrets `UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD`; subir resultados como artefacto.
- [ ] **Step 3:** Job `build-windows` (needs tests): mismo prefacio; `game-ci/unity-builder@v4` con `targetPlatform: StandaloneWindows64`, `projectPath: client`, `buildMethod: Legado.Client.Editor.BuildScript.BuildWindows` (namespace real del script), `buildName: Legado`; subir `build/StandaloneWindows64` (o la ruta real) como artefacto `Legado-Windows` con retención 14 días.
- [ ] **Step 4: Verificar**: actionlint + PyYAML. Ejecución real en GitHub cuando existan los secrets.
- [ ] **Step 5: Commit**: `ci: tests y build de Windows del cliente Unity con GameCI`

### Task 10: Runbook del cliente y referencias

**Files:**
- Create: `docs/client/README.md`
- Modify: `README.md` (raíz: estado, estructura con `client/` y `src/Legado.Client.Logic`, requisitos Unity, CI `unity.yml`, documentación), `CLAUDE.md` (plan activo), `docs/superpowers/plans/2026-11-26-roadmap.md` (enlace al plan en la fila 2)

- [ ] **Step 1:** Runbook en español para Windows: crear cuenta Unity gratuita; instalar Unity Hub y el editor exacto de `client/ProjectSettings/ProjectVersion.txt` (con soporte Windows Build Support (IL2CPP opcional)); generar `.ulf` (Hub → Preferencias → Licencias → Añadir → licencia personal gratuita; ruta `C:\ProgramData\Unity\Unity_lic.ulf`); crear los secrets `UNITY_LICENSE` (contenido del .ulf), `UNITY_EMAIL`, `UNITY_PASSWORD`; aviso de cerrar sesión en Unity Hub tras copiar el .ulf si la licencia bloquea el CI, y de que la verificación en dos pasos de la cuenta impide la activación en CI (decisión de Nacho); .NET SDK 8 y `scripts\sync-unity-libs.ps1` antes de abrir el proyecto; abrir `client/` en Unity Hub, ejecutar `Legado → Configurar proyecto`, abrir `Assets/Scenes/Main.unity` y pulsar Play; descargar el artefacto `Legado-Windows` de GitHub Actions; tabla de controles; qué es provisional.
- [ ] **Step 2: Commit**: `docs(client): runbook del cliente Unity y referencias`
