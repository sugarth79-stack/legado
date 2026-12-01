# Subproyecto 3 · Fase 1 «Personaje y supervivencia» Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Ejecutable de Windows en el que un Humano Espadachín creado con un nombre sube del nivel 1 al 10 en una isla de prueba matando Cangrejos de brea, se equipa, recoge botín y doblones, muere, reaparece, recupera sus cadáveres y conserva su progreso en un guardado local.

**Architecture:** Enfoque B. Las reglas y la simulación (niveles, estadísticas, vida, habilidades, equipo, botín, muerte, cadáveres, reaparición, comportamiento del enemigo y la partida completa) viven en `src/Legado.Core`, con tests xUnit y tiempo inyectado. El contenido (progresión, habilidades, objetos, enemigo, botín y disposición de la isla) va en JSON embebido en `Legado.Core.dll` y se valida al cargarlo, así que el servidor del subproyecto 4 lo leerá igual. `Legado.Client.Logic` se encarga de los textos, el formato según el idioma y el fichero de guardado. Unity solo monta la escena, mueve los cuerpos, lee la entrada y dibuja el HUD.

**Tech Stack:** C# 9 / netstandard2.1, xUnit (LocalShim en este entorno), Unity 6000.3.26f1 (URP, Input System, uGUI, AI Navigation) y GameCI.

**Spec:** `docs/superpowers/specs/2026-12-01-primera-version-jugable-design.md` (§16, fase 1). Números: `docs/superpowers/specs/2026-12-01-numeros-subproyecto-3.md` (con su «Aprobación»). Textos: `docs/superpowers/specs/2026-12-01-narrativa-subproyecto-3.md` (con su «Aprobación»). Controles: `docs/client/README.md` §8. Textos añadidos de la fase 1 (equipo, «demasiado cerca», etiquetas): `docs/superpowers/specs/2026-12-01-textos-fase1.md`. Decisiones de Nacho del 01/12: sección final de este plan.

## Global Constraints

**Técnicas**
- `Legado.Core` y `Legado.Client.Logic`: netstandard2.1, `LangVersion 9.0`, `Nullable enable`, sin NuGet, namespaces con bloque `{}`, sin `record struct` (los structs se escriben a mano, como `Vec2`) y sin UnityEngine.
- El tiempo de simulación se inyecta como `double` en segundos. El tiempo real (cadáveres, fecha de guardado) se inyecta como `DateTimeOffset` UTC. Nada de `DateTime.Now`, estado global ni `System.Random` sin semilla dentro de Core.
- Las reglas son deterministas e independientes del ritmo de `Update`: el mismo resultado con un único tic que con muchos tics pequeños.
- Tests: `scripts/test-local.sh [filtro]` aquí y `dotnet test Legado.sln` en CI. Unity no está disponible en este entorno: el código de Unity se revisa de forma estática y se verifica en `unity.yml` (tests EditMode y build de Windows).
- El contenido va en JSON embebido en `Legado.Core` (`src/Legado.Core/Content/Data/*.json`, `LogicalName` `Legado.Core.Content.Data.<fichero>`) y se valida con tests. No se añade ninguna DLL nueva, así que no cambian `sync-unity-libs.*` ni la asmdef.
- Identificadores en inglés; comentarios, documentación y commits en español. Ningún texto visible en el código: todo sale de `es.json`/`en.json` por clave, con paridad. Única excepción: el título de la ventana (`productName`), fijado literalmente por Nacho e igual en los dos idiomas.
- Se escriben al pie de la letra los textos aprobados de la narrativa §1.5, §1.6 y §5 y los de `docs/superpowers/specs/2026-12-01-textos-fase1.md` (claves y textos es/en tal cual están en ese fichero). El comportamiento y los números no aprobados no se inventan: se preguntan a Nacho por medio del productor.

**Valores aprobados que usa la fase 1** (provisionales según la tabla de números)
- Una raza, **Humano**; una clase, **Espadachín**; rol **daño**. No hay pantalla de elección.
- Niveles 1-10. Para subir del nivel L hacen falta **100 × (L + 1)**: 200, 300, 400, 500, 600, 700, 800, 900 y 1.000. En el nivel 10 la experiencia sobrante **se descarta**. Al morir **no se pierde experiencia**. Hay experiencia completa siempre, sin reducción por diferencia de nivel.
- Vida base **100 + 20 × (nivel − 1)**. Poder base **10 + 2 × (nivel − 1)**. **Poder = poder base + poder del arma**; la armadura solo da vida. No hay críticos, fallos ni esquivas.
- Daño de una habilidad = **coeficiente × Poder × (1 + bonificación de fruta)** (la bonificación es 0 en la fase 1). Daños y vida son enteros: se redondea al entero más cercano, con las mitades hacia arriba, y el daño mínimo es 1.
- Al subir de nivel, la vida actual sube lo mismo que la máxima. **Al ponerse armadura, la vida actual sube lo mismo que la máxima; al quitarla, la actual se recorta si supera el nuevo máximo** (P6). Al reaparecer, la vida está llena.
- Regeneración: **5 s sin recibir ni causar daño**; después, **5 % de la vida máxima por segundo, de forma gradual**; **0 en combate**.
- Velocidades: adelante **6 m/s**, atrás **3 m/s**, lateral **6 m/s**, giro con teclado **180 °/s**. Radio del personaje **0,5 m**. Espera antes de poder reaparecer: **3 s**.
- **Recarga global de 1,5 s**: la disparan y la respetan todas las habilidades y empieza al comenzar la habilidad. La recarga propia empieza cuando se aplica el efecto; si el lanzamiento se interrumpe, no hay recarga propia.
- Habilidades. Ninguna tiene lanzamiento (todas son instantáneas) y ninguna se interrumpe al moverse:

| Nivel | Id | Tipo | Alcance | Recarga propia | Efecto |
| --- | --- | --- | --- | --- | --- |
| 1 | `slash` | Cuerpo a cuerpo, con objetivo | 2,5 m | 0 s | 1,0 × Poder |
| 1 | `boarding_cleave` | Cuerpo a cuerpo, con objetivo | 2,5 m | 6 s | 2,5 × Poder |
| 3 | `ramming_charge` | Desplazamiento al objetivo | 5-25 m | 15 s | Te lleva hasta **1 m del borde** del objetivo a **30 m/s** (≤ 0,8 s); al llegar, 1,0 × Poder |
| 6 | `deck_sweep` | Alrededor del jugador, sin objetivo | Radio 6 m | 10 s | 1,5 × Poder a cada enemigo, **máximo 5** (los más cercanos) |
| 9 | `closed_guard` | Sobre uno mismo | — | 30 s | **−50 %** de daño recibido durante **6 s** |

- El alcance se mide **en 3D y de borde a borde** (se restan los radios).
- Equipo: **4 huecos** (arma, cabeza, torso y piernas) y **bolsa de 20**. El nivel mínimo para ponerse una pieza es el **nivel del objeto**. Hay una sola calidad por nivel. Estadísticas de una pieza de nivel N: arma Poder **2 × N**, cabeza Vida **4 × N**, torso Vida **6 × N** y piernas Vida **5 × N**.
- Equipo de náufrago: `rusty_cutlass` (arma, Poder 2, nivel 1), `castaway_shirt` (torso, Vida 6, nivel 1) y `castaway_breeches` (piernas, Vida 5, nivel 1). La cabeza queda vacía. No se pierde al morir ni se puede vender. Se lleva puesto al empezar y al reaparecer si los huecos están vacíos. Al recuperar el cadáver pasa a un hueco aparte.
- Doblones: el enemigo de nivel N suelta un número **al azar entre N y 2 × N**. Se recogen solos al matarlo y en esta versión solo se acumulan.
- Botín: los objetos se ven en una ventana que se abre con **clic derecho sobre el cuerpo del enemigo, a 5 m como máximo** (P1). Con la bolsa llena, el objeto se queda en el cuerpo y no se puede coger. **El cuerpo de un enemigo con botín sin recoger dura 5 minutos (300 s); después desaparece con el botín** (P4). Desde la bolsa se pueden **destruir** objetos, con confirmación.
- Teclas nuevas (esquema WoW, P1): **B** abre y cierra la bolsa; **C** abre y cierra el equipo; **clic derecho** sobre el cuerpo de un enemigo abre su botín.
- Enemigo de la fase 1: **Cangrejo de brea** (`tar_crab`, la «Bestia de playa»), de nivel 1 a 3. Radio **0,7 m**. Vida **60 + 30 × N** (90 / 120 / 150). Daño **⌊5 + 2,5 × N⌋** (7 / 10 / 12). Ritmo de ataque **2,0 s** y alcance **2,5 m**. Experiencia **40 + 10 × N** (50 / 60 / 70). Doblones N-2N. Equipo **8 %**: una pieza del nivel del enemigo en un hueco al azar, con un 25 % para cada uno. **Solo ataca si se le ataca**; en la isla cada enemigo lucha solo. Persigue a **6 m/s** y deja de perseguir al alejarse **40 m de su punto de origen**. Vuelve a **8 m/s**, es **inmune** mientras vuelve y se cura al **100 %** al llegar. Reaparece **180 s** después de morir, y la reaparición **se retrasa mientras el jugador esté a menos de 20 m** de su punto.
- Población de la isla de prueba (la de la playa): **4 de nivel 1, 3 de nivel 2 y 3 de nivel 3**.
- Muerte: se pierde todo lo que se lleva (equipo puesto, bolsa y doblones) salvo el equipo de náufrago, y queda en el cadáver. **Cada muerte deja su propio cadáver**, que dura **30 minutos en tiempo real, también con el juego cerrado** (`DeathRules.PveCorpseLifetime`). **Se recupera solo al acercarse a 3 m** (P1), todo de golpe. Cada pieza del cadáver se pone sola **solo si su hueco está vacío o tiene la pieza de náufrago** (que pasa al hueco aparte); **si el hueco tiene otra pieza que no es de náufrago, se respeta la pieza puesta y la del cadáver va a la bolsa** (P2). Lo que no quepa en la bolsa se queda en el cadáver. Los cadáveres se marcan en pantalla con un icono y su distancia.
- Reaparición en el punto **más cercano, medido en línea recta** desde donde se muere. La isla de prueba tiene 2 puntos: `port` («Puerto») e `island_heart` («Centro de la isla»).
- Nombre del pirata: **de 3 a 16 caracteres; letras (con tildes y ñ), espacios y guion**. Hay **un personaje por PC**, con opción de borrarlo y empezar de cero.
- Guardado local en el PC **al ocurrir algo importante y al salir**, en un formato pensado para pasar a Nakama. **Al cargar, el pirata aparece en el último sitio donde estaba y con la vida que tenía**: el guardado incluye la posición y la vida actual (P5).
- Controles del 30/11: (1) atrás al 50 % (3 m/s); (2) Tab sin candidatos conserva el objetivo; (3) alcance en 3D de borde a borde; (4) saltar interrumpe los lanzamientos interrumpibles; (5) lanzar una habilidad interrumpible en movimiento se rechaza con mensaje; (6) esquema WoW de A/D; (7) girar no interrumpe; (8) decimales según el idioma («1,2» en español, «1.2» en inglés); (9) ventana **«El Legado del Rey Ahogado»** y ejecutable **`Legado.exe`**; (10) recarga global de 1,5 s; (11) clic sin límite de distancia.

## Review Focus

1. **Ritmo de `Update` muy distinto** (un tic de 9 s frente a 60 tics por segundo): la vida regenerada, los ataques del cangrejo y su reaparición deben salir iguales → tareas 3 y 7.
2. **Bolsa llena al coger botín o recuperar un cadáver**: lo que no cabe se queda en el cuerpo o en el cadáver; nada se pierde ni se duplica → tareas 5 y 6.
3. **Cadáver con el juego cerrado y reloj del sistema raro**: si se carga 31 minutos después, el cadáver ya no está; si el reloj se atrasa, el cadáver no dura más allá de su `ExpiresAtUtc` absoluto → tareas 6 y 8.
4. **Fichero de guardado truncado, corrupto o de una versión futura**: no se lanza ninguna excepción en Unity, no se sobrescribe el fichero malo y se usa la copia anterior si existe → tareas 8 y 11.
5. **Nombres límite**: espacios al principio y al final, emoji, otro alfabeto, 2 y 17 caracteres, letras con tilde descompuesta (NFD) → tarea 8.

---

### Task 1: JSON mínimo en Legado.Core

**Files:**
- Create: `src/Legado.Core/Json/JsonKind.cs`, `src/Legado.Core/Json/JsonValue.cs`, `src/Legado.Core/Json/JsonParser.cs`, `src/Legado.Core/Json/JsonWriter.cs`
- Test: `tests/Legado.Core.Tests/Json/JsonParserTests.cs`, `tests/Legado.Core.Tests/Json/JsonWriterTests.cs`

**Interfaces:**
- Produces: `enum JsonKind { Null, Bool, Number, String, Array, Object }`. `sealed class JsonValue` con `JsonKind Kind`; las fábricas `static JsonValue Null`, `From(bool)`, `From(double)`, `From(string)`, `Array(IEnumerable<JsonValue>)` y `Object(IEnumerable<KeyValuePair<string, JsonValue>>)` (conserva el orden); los accesores `bool AsBool()`, `double AsDouble()`, `int AsInt()` (lanza `FormatException` si el número no es entero o no cabe en `int`), `string AsString()`, `IReadOnlyList<JsonValue> AsArray()` e `IReadOnlyList<KeyValuePair<string, JsonValue>> AsObject()`; y `JsonValue Get(string key)` (`FormatException` «falta la clave …») y `bool TryGet(string key, out JsonValue value)`. Un accesor del tipo equivocado lanza `FormatException`. `static class JsonParser { const int MaxDepth = 64; static JsonValue Parse(string text); }` lanza `FormatException`. `static class JsonWriter { static string Write(JsonValue value); }` escribe con sangría de 2 espacios, los números con `"R"` en cultura invariante y los enteros sin `.0`.

- [ ] **Step 1: Escribir los tests que fallan.** `Parses_all_kinds` (objeto con null, true, 1.5, -3, "a", [1,2] y objeto anidado). `Numbers_ignore_current_culture` (con `CultureInfo.CurrentCulture = es-ES`, `Parse("1.5").AsDouble() == 1.5`). `Duplicate_key_throws`. `Trailing_content_throws` (`"{} x"`). `Depth_over_64_throws`. `Unterminated_string_throws`. `AsInt_rejects_fraction` (`1.5`). `Get_missing_key_throws_with_key_name`. `Writer_round_trips` (`Parse(Write(v))` es estructuralmente igual a `v`, con el orden de claves conservado). `Writer_escapes_quotes_backslash_and_control_chars`. `Writer_writes_integers_without_decimal_point` (`From(200)` → `200`).
- [ ] **Step 2: Ejecutar para ver que fallan.** `scripts/test-local.sh Json` → FAIL de compilación (`JsonParser` no existe).
- [ ] **Step 3: Implementar** un descenso recursivo con los mismos escapes que `JsonStringMapParser` y números con `double.Parse(..., NumberStyles.Float, CultureInfo.InvariantCulture)`.
- [ ] **Step 4: Ejecutar para ver que pasan.** `scripts/test-local.sh Json` → PASS. Ejecutar también la suite completa: `scripts/test-local.sh` → PASS.
- [ ] **Step 5: Commit.** `feat(core): lector y escritor JSON mínimos sin dependencias`

### Task 2: Contenido de la fase 1 en datos embebidos

**Files:**
- Create: `src/Legado.Core/Combat/Vec3.cs`
- Create: `src/Legado.Core/Content/ProgressionData.cs`, `AbilityData.cs`, `ItemData.cs`, `EnemyData.cs`, `EnemyRules.cs`, `IslandLayout.cs`, `ContentCatalog.cs`, `ContentException.cs`
- Create: `src/Legado.Core/Content/Data/progression.json`, `abilities.json`, `items.json`, `enemies.json`, `test_island.json`
- Modify: `src/Legado.Core/Legado.Core.csproj` (`EmbeddedResource` de los 5 JSON)
- Test: `tests/Legado.Core.Tests/Content/ContentCatalogTests.cs`, `tests/Legado.Core.Tests/Content/ContentValidationTests.cs`

**Interfaces:**
- Consumes: `JsonParser` y `JsonValue` (tarea 1).
- Produces:
  - `readonly struct Vec3 : IEquatable<Vec3>` en `Legado.Core.Combat`, con `(double x, double y, double z)`, `X`, `Y`, `Z` y `static double Distance(Vec3 a, Vec3 b)`. Se escribe a mano, como `Vec2`.
  - `enum EquipSlot { Weapon, Head, Torso, Legs }` y `enum AbilityKind { Melee, Charge, AreaAroundSelf, SelfBuff }`.
  - `sealed record ProgressionData(int MaxLevel, IReadOnlyList<int> XpToNext, int HealthBase, int HealthPerLevel, int PowerBase, int PowerPerLevel, double RegenDelaySeconds, double RegenFractionPerSecond, double ForwardSpeed, double BackwardSpeed, double StrafeSpeed, double TurnDegreesPerSecond, double PlayerRadius, double RespawnWaitSeconds, double GlobalCooldown, int BagCapacity, double LootInteractDistance, double CorpseTouchDistance)`. `XpToNext[i]` es la experiencia necesaria para subir del nivel i + 1.
  - `sealed record AbilityData(string Id, AbilityKind Kind, int UnlockLevel, double Range, double MinRange, double CastTime, double Cooldown, bool InterruptedByMovement, double DamageCoefficient, double AreaRadius, int MaxTargets, double ChargeSpeed, double ChargeStopDistance, double DamageTakenMultiplier, double BuffDuration)` con `string NameKey` (`"ability." + Id + ".name"`), `string DescriptionKey` (`".description"`) y `AbilityDefinition ToDefinition()` (tarea 4).
  - `sealed record ItemData(string Id, EquipSlot Slot, int Level, int Power, int Health, bool Castaway)` con `NameKey` (`"item." + Id + ".name"`) y `DescriptionKey`.
  - `sealed record EnemyData(string Id, double Radius, bool AttacksOnSight, double HealthMultiplier, double DamageMultiplier, double AttackInterval, double AttackRange, int EquipmentChancePercent, int MinLevel, int MaxLevel)` con `NameKey` (`"enemy." + Id + ".name"`).
  - `sealed record EnemyRules(double LeashDistance, double ChaseSpeed, double ReturnSpeed, double RespawnSeconds, double RespawnBlockRadius, int HealthBase, int HealthPerLevel, double DamageBase, double DamagePerLevel, int XpBase, int XpPerLevel, int DoubloonsMinPerLevel, int DoubloonsMaxPerLevel, double LootBodySeconds)` con `int Health(EnemyData e, int level)` (redondeo de mitades hacia arriba de `mult × (base + perLevel × N)`), `int Damage(EnemyData e, int level)` (`⌊mult × (base + perLevel × N)⌋`), `int Experience(int level)` y `(int Min, int Max) Doubloons(int level)`.
  - `sealed record RespawnPointData(string Id, string LabelKey, string ButtonKey, Vec3 Position)`, `sealed record EnemySpawnData(string SpawnId, string EnemyId, int Level, Vec3 Position)` y `sealed record IslandLayout(string Id, double GroundSize, string PlayerStartPointId, IReadOnlyList<RespawnPointData> RespawnPoints, IReadOnlyList<EnemySpawnData> EnemySpawns)`.
  - `sealed class ContentCatalog` con `ProgressionData Progression`, `IReadOnlyList<AbilityData> Abilities` (en el orden de la barra), `IReadOnlyDictionary<string, ItemData> Items`, `EnemyRules EnemyRules`, `IReadOnlyDictionary<string, EnemyData> Enemies` e `IslandLayout TestIsland`. Métodos: `AbilityData Ability(string id)`, `ItemData Item(string id)` y `EnemyData Enemy(string id)` (los tres lanzan `KeyNotFoundException`); `ItemData EquipmentFor(EquipSlot slot, int level)` (pieza que no es de náufrago); `IReadOnlyCollection<string> LocalizationKeys()`; `static ContentCatalog LoadEmbedded()`; y `static ContentCatalog Parse(IReadOnlyDictionary<string, string> jsonByFileName)`. `ContentException : Exception`, con el fichero y el campo en el mensaje.

- [ ] **Step 1: Escribir los JSON con los valores de Global Constraints.**
  - `progression.json`: `maxLevel 10`, `xpToNext [200..1000]`, vida 100/20, poder 10/2, regeneración 5 s y 0,05, velocidades 6/3/6/180, radio 0,5, espera 3, recarga global 1,5 y bolsa 20, `lootInteractDistance 5` y `corpseTouchDistance 3`.
  - `abilities.json`: la tabla de habilidades. Para `ramming_charge`, `range 25`, `minRange 5`, `chargeSpeed 30` y `chargeStopDistance 1`. Para `deck_sweep`, `areaRadius 6` y `maxTargets 5`. Para `closed_guard`, `damageTakenMultiplier 0.5` y `buffDuration 6`. Los campos que no aplican a una habilidad van a 0.
  - `items.json`: las 40 piezas `weapon_01`…`legs_10` según la fórmula del §4.1 y las 3 de náufrago, con `castaway: true`.
  - `enemies.json`: el objeto `rules` (40, 6, 8, 180, 20, 60, 30, 5, 2.5, 40, 10, 1, 2 y `lootBodySeconds 300`) y `tar_crab` (0,7, `attacksOnSight false`, 1,0, 1,0, 2,0, 2,5, 8, niveles 1-3).
  - `test_island.json`: `groundSize 240`; `port` (`place.port`, `respawn.port`) e `island_heart` (`place.island_heart`, `respawn.jungle`) separados unos 160 m en el eje Z; inicio en `port`; 10 apariciones de `tar_crab` (4 de nivel 1, 3 de nivel 2 y 3 de nivel 3). La disposición es técnica (diseño §17).
- [ ] **Step 2: Escribir los tests que fallan.**
  - En `ContentCatalogTests`: `Progression_matches_approved_table` (`XpToNext[L-1] == 100 * (L + 1)` y el resto de valores, incluidos `LootInteractDistance == 5` y `CorpseTouchDistance == 3`). `Loot_body_lasts_300_seconds` (`EnemyRules.LootBodySeconds == 300`). `Abilities_match_approved_table` (los 5 ids en orden, sus niveles y todos sus campos). `Item_stats_follow_slot_formula` (para N en 1..10, arma 2N, cabeza 4N, torso 6N y piernas 5N). `Castaway_items_match_table`. `Tar_crab_resolved_values` (`Health` 90/120/150, `Damage` 7/10/12, `Experience` 50/60/70 y `Doubloons` (1,2)/(2,4)/(3,6)). `Enemy_rules_resolve_level_10_table_row` (con un `EnemyData` de prueba: 360; ×0,8 → 288; ×1,3 → 468; daño 30 y ×0,8 → 24). `Test_island_population_is_4_3_3`. `Spawns_inside_ground_and_at_least_25m_from_respawn_points`. `LocalizationKeys_contains_names_of_abilities_items_enemy_and_places`.
  - En `ContentValidationTests` (con `Parse` y JSON en línea), lanzan `ContentException`: campo ausente, recarga negativa, id de objeto duplicado, aparición con un enemigo desconocido, nivel de aparición fuera de `MinLevel..MaxLevel`, `xpToNext` con una longitud distinta de `maxLevel − 1`, `minRange > range` y `PlayerStartPointId` inexistente.
- [ ] **Step 3: Ejecutar para ver que fallan.** `scripts/test-local.sh Content` → FAIL.
- [ ] **Step 4: Implementar** el cargador con `JsonParser`, la validación (cada error es una `ContentException` que dice qué fichero y qué campo fallan) y `LoadEmbedded()`, que lee los recursos por su `LogicalName`.
- [ ] **Step 5: Ejecutar para ver que pasan.** `scripts/test-local.sh Content` → PASS y la suite completa en verde.
- [ ] **Step 6: Commit.** `feat(core): contenido de la fase 1 en JSON embebido y validado`

### Task 3: Personaje: niveles, estadísticas, vida y movimiento

**Files:**
- Create: `src/Legado.Core/Progression/ExperienceTrack.cs`, `src/Legado.Core/Progression/CharacterStats.cs`, `src/Legado.Core/Combat/CombatMath.cs`, `src/Legado.Core/Combat/Vitality.cs`, `src/Legado.Core/Movement/Locomotion.cs`
- Test: `tests/Legado.Core.Tests/Progression/ExperienceTrackTests.cs`, `CharacterStatsTests.cs`, `tests/Legado.Core.Tests/Combat/CombatMathTests.cs`, `VitalityTests.cs`, `tests/Legado.Core.Tests/Movement/LocomotionTests.cs`

**Interfaces:**
- Consumes: `ProgressionData` e `ItemData` (tarea 2).
- Produces:
  - `sealed class ExperienceTrack { ExperienceTrack(ProgressionData data, int level, int xpIntoLevel); int Level; int XpIntoLevel; int XpToNext; bool IsMaxLevel; LevelUpResult Add(int amount); }`. `XpToNext` vale 0 en el nivel máximo. El constructor lanza si el nivel está fuera de 1..MaxLevel o si `xpIntoLevel` está fuera de `[0, XpToNext)`.
  - `sealed record LevelUpResult(int XpApplied, int LevelsGained, int NewLevel)`.
  - `sealed record StatBlock(int MaxHealth, int Power)` y `static StatBlock CharacterStats.Compute(ProgressionData p, int level, IEnumerable<ItemData> equipped)`.
  - `static class CombatMath { int RoundHalfUp(double x); int AbilityDamage(double coefficient, int power, double fruitBonus); int ScaleIncomingDamage(int raw, double multiplier); }`. Los dos últimos devuelven como mínimo 1.
  - `sealed class Vitality`, con el constructor `Vitality(int max, double regenDelaySeconds, double regenFractionPerSecond)`, las propiedades `int Current`, `int Max` y `bool IsDead`, y los métodos `int TakeDamage(int amount, double now)` (aplica el multiplicador activo y devuelve el daño aplicado), `void NotifyDealtDamage(double now)`, `void ApplyDamageTakenMultiplier(double multiplier, double durationSeconds, double now)`, `void RaiseMaxBy(int delta)`, `void SetMax(int newMax)` (si sube, la actual sube lo mismo; si baja, la actual se recorta al nuevo máximo solo si lo supera), `void RestoreFull()` y `void Update(double now)`.
  - `static (double Strafe, double Forward) Locomotion.LocalVelocity(double forwardInput, double strafeInput, ProgressionData p)`: devuelve m/s en el espacio local.

- [ ] **Step 1: Escribir los tests que fallan.**
  - `ExperienceTrack`: si al nivel 1 con 199 se le suma 1, pasa al nivel 2 con 0. Desde el nivel 1, sumar 500 lleva al nivel 3 con 0 (`LevelsGained 2`). Desde el nivel 1, sumar 5.400 lleva al nivel 10 con `XpApplied 5400`, y sumar 6.000 lleva al nivel 10 con `XpApplied 5400` (el resto se descarta). En el nivel 10, sumar 100 da `XpApplied 0`. `Add(-1)` lanza. El constructor con nivel 0 u 11, o con `xpIntoLevel` ≥ `XpToNext`, lanza.
  - `CharacterStats`: nivel 1 con el equipo de náufrago → (111, 12). Nivel 5 con 4 piezas de nivel 4 → (240, 26). Nivel 10 con 4 piezas de nivel 9 → (415, 46). Nivel 10 sin equipo → (280, 28).
  - `CombatMath`: `AbilityDamage(1.0, 12, 0)` es 12; `(2.5, 12, 0)` es 30; `(2.5, 46, 0.1)` es 127; `(1.5, 46, 0.1)` es 76; `(1.0, 46, 0.1)` es 51; `(0.01, 1, 0)` es 1. `ScaleIncomingDamage(7, 0.5)` es 4 y `(1, 0.5)` es 1. `RoundHalfUp(2.5)` es 3.
  - `Vitality` (máximo 100): daño 40 en t = 0; `Update(4.99)` y `Update(5.0)` dejan 60; `Update(6.0)` deja 65; `Update(13.0)` deja 100. `NotifyDealtDamage(3)` retrasa la regeneración hasta t = 8. `Regen_is_update_rate_independent`: 60 tics por segundo hasta t = 9 dan lo mismo que un solo `Update(9)`, es decir, 80. Muerto no regenera. La vida no baja de 0. Con `ApplyDamageTakenMultiplier(0.5, 6, 0)`, un daño de 7 en t = 5,9 aplica 4 y otro en t = 6,0 aplica 7. `RaiseMaxBy(20)` sube `Current` y `Max` en 20. Un daño negativo lanza. `SetMax`: con 100/111, `SetMax(123)` deja 112/123; con 111/111, `SetMax(105)` deja 105/105; con 50/111, `SetMax(105)` deja 50/105; `SetMax(0)` lanza.
  - `Locomotion`: (1, 0) → (0, 6); (−1, 0) → (0, −3); (0, 1) → (6, 0); (1, 1) tiene módulo 6; (−1, 1) tiene módulo 3; (0, 0) → (0, 0).
- [ ] **Step 2: Ejecutar para ver que fallan.** `scripts/test-local.sh "ExperienceTrack|CharacterStats|CombatMath|Vitality|Locomotion"` → FAIL. Si el filtro del ShimRunner no admite alternativas, ejecutar cada nombre por separado.
- [ ] **Step 3: Implementar.** `Vitality` regenera de forma analítica: guarda el instante de la última acción de combate y la vida que tenía entonces, y en `Update(t)` calcula `min(Max, base + ⌊Max × 0,05 × (t − inicio)⌋)`, con `inicio = última acción + 5`. Así el resultado no depende del ritmo de los tics. `Locomotion` normaliza la entrada y usa 3 m/s cuando `forwardInput < 0`, y 6 m/s en el resto de casos.
- [ ] **Step 4: Ejecutar para ver que pasan.** Los tests de esta tarea → PASS, y la suite completa en verde.
- [ ] **Step 5: Commit.** `feat(core): niveles, estadísticas, vida con regeneración gradual y velocidades`

### Task 4: Habilidades del Espadachín: recarga global, alcance 3D, rechazo en movimiento y salto

**Files:**
- Modify: `src/Legado.Core/Combat/Abilities/AbilityDefinition.cs`, `AbilityUseResult.cs`, `CooldownTracker.cs`, `CastController.cs`
- Create: `src/Legado.Core/Combat/RangeRules.cs`, `src/Legado.Core/Combat/Abilities/CastRequest.cs`, `Spellbook.cs`, `AreaTargeting.cs`, `ChargePlanner.cs`
- Modify: `src/Legado.Core/Content/AbilityData.cs` (`ToDefinition`)
- Test: `tests/Legado.Core.Tests/Combat/Abilities/CastControllerTests.cs` (ampliar), `CooldownTrackerTests.cs` (ampliar), `SpellbookTests.cs`, `AreaTargetingTests.cs`, `ChargePlannerTests.cs`, `tests/Legado.Core.Tests/Combat/RangeRulesTests.cs`

**Interfaces:**
- Consumes: `Vec3`, `AbilityData` y `ContentCatalog` (tarea 2).
- Produces:
  - `AbilityDefinition`: nuevo constructor `(string Id, double Range, double CastTime, double Cooldown, int Damage, bool InterruptedByMovement, double MinRange, bool RequiresTarget)`, que valida `0 ≤ MinRange ≤ Range`. El constructor de 6 parámetros encadena con `MinRange 0` y `RequiresTarget true`. Las propiedades `MinRange` y `RequiresTarget` son nuevas.
  - `AbilityUseResult` añade **al final** `OnGlobalCooldown`, `TooClose`, `MovingCast` y `NotLearned`.
  - `CooldownTracker(double globalCooldown)` (el constructor sin parámetros deja la recarga global en 0), `double GlobalRemaining(double now)` y `void TriggerGlobal(double now)`.
  - `sealed record CastRequest(bool HasTarget, double EdgeDistance, bool IsMoving)`.
  - `CastController.TryUse(AbilityDefinition a, CastRequest r, double now, CooldownTracker cd)`. Comprueba en este orden: `AlreadyCasting` → `OnGlobalCooldown` → `OnCooldown` → (si `RequiresTarget`: `NoTarget` → `OutOfRange` (`> Range`) → `TooClose` (`< MinRange`)) → `MovingCast` (si `InterruptedByMovement && CastTime > 0 && IsMoving`). Después dispara la recarga global en `now` y devuelve `Completed` (que aplica la recarga propia) o `Started`. La firma antigua `TryUse(a, hasTarget, distance, now, cd)` delega con `IsMoving false` y se borra en la tarea 12. Nuevo `void NotifyJumped(double now)`, con la misma semántica que `NotifyMoved`.
  - `static double RangeRules.EdgeDistance(Vec3 a, double radiusA, Vec3 b, double radiusB)`, que devuelve `max(0, |a − b| − ra − rb)` y lanza con un radio negativo.
  - `static IReadOnlyList<AbilityData> Spellbook.Unlocked(IReadOnlyList<AbilityData> all, int level)` y `static bool Spellbook.IsUnlocked(AbilityData a, int level)`.
  - `sealed record AreaCandidate(string Id, Vec3 Position, double Radius)` y `static IReadOnlyList<string> AreaTargeting.Select(Vec3 center, double casterRadius, double areaRadius, int maxTargets, IReadOnlyList<AreaCandidate> candidates)`: cuenta los que tienen distancia de borde ≤ radio, ordenados por distancia y, a igualdad, por `Id` ordinal; devuelve como mucho `maxTargets`.
  - `sealed record ChargePlan(Vec3 Destination, double Duration)` y `static ChargePlan ChargePlanner.Plan(Vec3 from, double fromRadius, Vec3 target, double targetRadius, double stopDistance, double speed)`.
  - `AbilityData.ToDefinition()`: `RequiresTarget` es true para `Melee` y `Charge`, y `Damage` vale 0 (el daño sale de `DamageCoefficient`).

- [ ] **Step 1: Escribir los tests que fallan.**
  - Recarga global (con `new CooldownTracker(1.5)` y las definiciones del catálogo): `slash` en t = 0 da `Completed`; `boarding_cleave` en t = 1,49 da `OnGlobalCooldown` y en t = 1,5 da `Completed`; después, `boarding_cleave` en t = 7,49 da `OnCooldown` y en t = 7,5 da `Completed`. `slash` vuelve a estar listo en t = 1,5, porque solo tiene la recarga global. Un lanzamiento con tiempo interrumpido mantiene la recarga global, pero no pone la recarga propia.
  - `Moving_interruptible_cast_is_rejected` (definición de prueba con lanzamiento de 1 s e interrumpible: `IsMoving true` → `MovingCast`, sin recarga global ni recarga propia). `Moving_instant_ability_is_allowed`. `Jump_interrupts_interruptible_cast` (`NotifyJumped(0.5)` → `Update(1.0)` devuelve null y `LastCastInterrupted` es true). `Jump_does_not_interrupt_non_interruptible`.
  - Embestida: `EdgeDistance 4.99` → `TooClose`; 5,0 y 25,0 → `Completed`; 25,01 → `OutOfRange`. `Self_abilities_ignore_target` (`deck_sweep` sin objetivo → `Completed`).
  - `RangeRules`: de (0,0,0) con radio 0,5 a (3,7,0,0) con radio 0,7 hay 2,5. De (0,0,0) a (0,4,3) con radios 0 hay 5 (la altura cuenta). Si se solapan, 0. Un radio negativo lanza.
  - `Spellbook`: en el nivel 1, `[slash, boarding_cleave]`; en el 3, se añade `ramming_charge`; en el 6, `deck_sweep`; en el 9, los 5.
  - `AreaTargeting`: con 7 candidatos dentro del radio devuelve los 5 más cercanos; uno con distancia de borde exactamente 6,0 entra y otro con 6,01 no; el empate se resuelve por `Id`.
  - `ChargePlanner`: desde (0,0,0) con radio 0,5 hacia (26,2,0,0) con radio 0,7, `stopDistance 1` y velocidad 30 → destino (24,0,0) y duración 0,8. Si ya está a menos de `stopDistance`, la duración es 0 y el jugador no se mueve.
- [ ] **Step 2: Ejecutar para ver que fallan.** `scripts/test-local.sh Abilities` y `scripts/test-local.sh RangeRules` → FAIL.
- [ ] **Step 3: Implementar** los cambios con las firmas de arriba. Los tests existentes de `CastController` y `CooldownTracker` siguen en verde sin tocarlos.
- [ ] **Step 4: Ejecutar para ver que pasan.** → PASS y la suite completa en verde.
- [ ] **Step 5: Commit.** `feat(core): recarga global, alcance 3D de borde a borde y habilidades del Espadachín`

### Task 5: Equipo, bolsa, doblones, náufrago y botín

**Files:**
- Create: `src/Legado.Core/Items/Inventory.cs`, `src/Legado.Core/Items/InventoryResults.cs` (`EquipResult`, `TakeResult`, `CarriedGoods`)
- Create: `src/Legado.Core/Randomness/IGameRandom.cs`, `src/Legado.Core/Randomness/SeededRandom.cs`
- Create: `src/Legado.Core/Loot/LootRoller.cs`, `src/Legado.Core/Loot/EnemyLoot.cs`, `src/Legado.Core/Loot/LootBody.cs`
- Test: `tests/Legado.Core.Tests/Items/InventoryTests.cs`, `tests/Legado.Core.Tests/Loot/LootRollerTests.cs`, `LootBodyTests.cs`, `tests/Legado.Core.Tests/Randomness/SeededRandomTests.cs`, `tests/Legado.Core.Tests/ScriptedRandom.cs`

**Interfaces:**
- Consumes: `ContentCatalog`, `ItemData`, `EquipSlot`, `EnemyData` y `EnemyRules` (tarea 2); `IRandomSource` (existente).
- Produces:
  - `interface IGameRandom : IRandomSource { int Range(int minInclusive, int maxInclusive); }` y `sealed class SeededRandom : IGameRandom { SeededRandom(int seed); }`. En los tests, `ScriptedRandom(params int[] values)` devuelve los valores en orden para los dos métodos.
  - `enum EquipResult { Equipped, LevelTooLow, BagFull, InvalidIndex }`, `enum TakeResult { Taken, BagFull, InvalidIndex, TooFar }` y `sealed record CarriedGoods(IReadOnlyDictionary<EquipSlot, string> Equipped, IReadOnlyList<string> Bag, int Doubloons)`.
  - `sealed class Inventory`:
    - Fábricas: `static Inventory NewCharacter(ContentCatalog c)` (náufrago puesto) y `static Inventory Restore(ContentCatalog c, IReadOnlyDictionary<EquipSlot, string> equipped, IReadOnlyList<string> castawayHold, IReadOnlyList<string> bag, int doubloons)`, que lanza `ArgumentException` si el contenido no es válido.
    - Estado: `IReadOnlyDictionary<EquipSlot, string> Equipped`, `IReadOnlyList<string> CastawayHold`, `IReadOnlyList<string> Bag`, `int Doubloons`, `bool BagFull` e `IEnumerable<ItemData> EquippedItems()`.
    - Acciones: `bool TryAddToBag(string itemId)`, `EquipResult EquipFromBag(int bagIndex, int characterLevel)`, `EquipResult EquipFromHold(string itemId)`, `bool DestroyFromBag(int bagIndex)`, `void AddDoubloons(int amount)` y `void EquipCastawayInEmptySlots()`.
    - Muerte: `CarriedGoods StripForDeath()`.
  - `sealed record EnemyLoot(int Doubloons, IReadOnlyList<string> Items)` y `static EnemyLoot LootRoller.Roll(ContentCatalog c, EnemyData e, int level, IGameRandom random)`.
  - `sealed class LootBody { LootBody(string id, Vec3 position, IReadOnlyList<string> items, double expiresAt); string Id; Vec3 Position; IReadOnlyList<string> Items; bool IsEmpty; bool IsExpired(double now); TakeResult Take(int index, Inventory inv); int TakeAll(Inventory inv); }`. `expiresAt` = instante de la muerte + `EnemyRules.LootBodySeconds` (300 s).

- [ ] **Step 1: Escribir los tests que fallan.**
  - `Inventory` y náufrago:
    - `NewCharacter` lleva puestos el arma, el torso y las piernas de náufrago, sin nada en la cabeza; la bolsa y el hueco aparte están vacíos y tiene 0 doblones.
    - `EquipFromBag` de `weapon_02` con nivel 1 da `LevelTooLow` y no cambia nada; con nivel 2 da `Equipped`, y el sable oxidado pasa a `CastawayHold` (no a la bolsa).
    - Equipar `weapon_03` con `weapon_02` puesto intercambia las dos piezas en la misma posición de la bolsa.
    - `EquipFromHold("rusty_cutlass")` con `weapon_02` puesto y la bolsa llena da `BagFull`.
    - `TryAddToBag` acepta 20 objetos y rechaza el 21.º.
    - `DestroyFromBag` quita el objeto; un índice fuera de rango devuelve false.
    - `StripForDeath` con `weapon_02`, el torso de náufrago, 3 objetos en la bolsa y 7 doblones devuelve el arma, los 3 objetos y los 7 doblones. Después solo quedan puestos el torso y las piernas de náufrago, y el sable sigue en el hueco aparte.
    - `EquipCastawayInEmptySlots` vuelve a poner el sable desde el hueco aparte.
    - `Restore` con un id desconocido, una pieza en el hueco equivocado, más de 20 objetos en la bolsa, doblones negativos o una pieza de náufrago repetida o ausente lanza.
  - `LootRoller` (orden fijo de tiradas: `Range(N, 2N)` para los doblones → `NextPercent()` → `Range(0, 3)` para el hueco):
    - Cangrejo de nivel 2 con `ScriptedRandom(3, 7, 2)` → 3 doblones y `[torso_02]`.
    - Con `ScriptedRandom(2, 8)` → sin objetos (8 no es menor que 8).
    - `Doubloons_stay_within_N_2N` con `SeededRandom` durante 1.000 tiradas en los niveles 1-3.
  - `LootBody`:
    - `Take` con la bolsa llena da `BagFull` y el objeto sigue en el cuerpo.
    - `TakeAll` con 1 hueco libre y 2 objetos coge 1 y deja 1, sin duplicados.
    - `IsExpired` es false justo antes de `expiresAt` y true en ese instante.
  - `SeededRandom`: la misma semilla da la misma secuencia; `Range(1, 2)` produce solo 1 y 2, y aparecen los dos; `NextPercent` va de 0 a 99.
- [ ] **Step 2: Ejecutar para ver que fallan.** `scripts/test-local.sh Inventory`, `Loot` y `SeededRandom` → FAIL.
- [ ] **Step 3: Implementar.** Las piezas de náufrago nunca entran en la bolsa: si no están puestas, están en `CastawayHold`. Por eso no se pueden destruir ni perder.
- [ ] **Step 4: Ejecutar para ver que pasan.** → PASS y la suite completa en verde.
- [ ] **Step 5: Commit.** `feat(core): equipo, bolsa, doblones, equipo de náufrago y botín`

### Task 6: Muerte, cadáveres y reaparición

**Files:**
- Create: `src/Legado.Core/Combat/Corpses/Corpse.cs`, `CorpseRegistry.cs`, `RecoverResult.cs`, `src/Legado.Core/Combat/RespawnRules.cs`
- Test: `tests/Legado.Core.Tests/Combat/Corpses/CorpseRegistryTests.cs`, `tests/Legado.Core.Tests/Combat/RespawnRulesTests.cs`

**Interfaces:**
- Consumes: `Inventory` y `CarriedGoods` (tarea 5); `Vec3` y `RespawnPointData` (tarea 2); `DeathRules` (existente).
- Produces:
  - `sealed class Corpse { Corpse(string id, Vec3 position, DateTimeOffset createdAtUtc, DateTimeOffset expiresAtUtc, IReadOnlyDictionary<EquipSlot, string> equipped, IReadOnlyList<string> bag, int doubloons); … bool IsEmpty; }`.
  - `enum RecoverResult { Recovered, Partial, NotFound }`.
  - `sealed class CorpseRegistry` con:
    - `CorpseRegistry()`.
    - `Corpse CreateOnDeath(Inventory inv, Vec3 position, DateTimeOffset nowUtc)`: llama a `StripForDeath`, y la vida del cadáver es `DeathRules.Resolve(new DeathContext(DeathCause.Monster, true, false)).CorpseLifetime`.
    - `IReadOnlyList<Corpse> All` e `int NextSequence`.
    - `IReadOnlyList<Corpse> RemoveExpired(DateTimeOffset nowUtc)`: un cadáver caduca cuando `nowUtc >= ExpiresAtUtc`.
    - `RecoverResult Recover(string corpseId, Inventory inv)` y `Corpse? FindTouching(Vec3 playerPosition, double touchDistance)`.
    - `static CorpseRegistry Restore(IEnumerable<Corpse> corpses, int nextSequence)`.
    - Los ids son `"corpse-" + secuencia`.
  - `static RespawnPointData RespawnRules.Nearest(Vec3 deathPosition, IReadOnlyList<RespawnPointData> points)`: distancia 3D en línea recta; a igualdad, el primero de la lista.
  - `static bool RespawnRules.CanRespawn(double diedAt, double now, double waitSeconds)`.

- [ ] **Step 1: Escribir los tests que fallan.**
  - `Each_death_leaves_its_own_corpse`: dos muertes dan dos cadáveres con ids distintos y lo suyo en cada uno. La segunda muerte, sin nada encima, también deja un cadáver con 0 doblones.
  - `Corpse_lasts_30_minutes_real_time`: creado a las 10:00 UTC, sigue a las 10:29:59,999 y `RemoveExpired` lo devuelve a las 10:30:00.
  - `Expiry_is_absolute_even_if_clock_goes_back`: con `nowUtc` anterior a la creación sigue presente, y a las 10:30 caduca igual.
  - `Recover_returns_everything_at_once`: doblones, equipo y bolsa. El equipo vuelve a sus huecos y la pieza de náufrago que los ocupaba pasa a `CastawayHold`. Resultado `Recovered` y el cadáver desaparece.
  - `Recover_with_full_bag_is_partial`: lo que no cabe se queda en el cadáver (`Partial`), y una segunda recuperación con sitio da `Recovered`. No se duplica nada: la suma de los objetos del inventario y del cadáver es constante.
  - `Recover_respects_equipped_non_castaway_item`: con `weapon_02` puesto, el `weapon_03` del cadáver va a la bolsa y `weapon_02` sigue puesto. Si la bolsa está llena, `weapon_03` se queda en el cadáver (`Partial`).
  - `Recover_equips_into_empty_or_castaway_slot`: la cabeza vacía recibe la pieza del cadáver; el torso con la camisa de náufrago recibe la del cadáver y la camisa pasa a `CastawayHold`.
  - `Second_corpse_follows_same_rule`: tras recuperar un primer cadáver con un arma, el arma del segundo cadáver va a la bolsa.
  - `FindTouching`: con `touchDistance` 3 (del catálogo), lo encuentra a 3,0 m y no a 3,01 m.
  - `RespawnRules`: de los dos puntos de la isla elige el más cercano en 3D; a igualdad, el primero. `CanRespawn` es false en 2,99 s y true en 3,0 s.
- [ ] **Step 2: Ejecutar para ver que fallan.** `scripts/test-local.sh Corpse` y `scripts/test-local.sh Respawn` → FAIL.
- [ ] **Step 3: Implementar.**
- [ ] **Step 4: Ejecutar para ver que pasan.** → PASS y la suite completa en verde.
- [ ] **Step 5: Commit.** `feat(core): cadáveres múltiples de 30 minutos, recuperación y reaparición más cercana`

### Task 7: Comportamiento del Cangrejo de brea

**Files:**
- Create: `src/Legado.Core/Enemies/EnemyState.cs`, `EnemyBrain.cs`, `EnemyTick.cs`
- Test: `tests/Legado.Core.Tests/Enemies/EnemyBrainTests.cs`

**Interfaces:**
- Consumes: `EnemyData` y `EnemyRules` (tarea 2); `RangeRules` (tarea 4).
- Produces:
  - `enum EnemyState { Idle, Chasing, Returning, Dead }`.
  - `sealed record EnemyHit(int Applied, bool Killed)` y `sealed record EnemyTick(Vec3? MoveTarget, double MoveSpeed, int Attacks, bool Respawned, bool Healed)`.
  - `sealed class EnemyBrain`:
    - Constructor: `EnemyBrain(string spawnId, EnemyData data, EnemyRules rules, int level, Vec3 origin)`. Lanza `NotSupportedException` si `data.AttacksOnSight`, porque la detección llega en la fase 2.
    - Propiedades: `string SpawnId`, `EnemyData Data`, `int Level`, `Vec3 Origin`, `Vec3 Position`, `EnemyState State`, `int Health`, `int MaxHealth`, `int DamagePerHit`, `int Experience`, `bool IsImmune` y `double? RespawnAt`.
    - Métodos: `EnemyHit ReceiveDamage(int amount, double now)` y `EnemyTick Tick(double now, Vec3 position, Vec3 playerPosition, double playerRadius, bool playerAlive)`.

- [ ] **Step 1: Escribir los tests que fallan** (cangrejo de nivel 1 del catálogo con origen en (0,0,0)).
  - `Does_not_attack_unless_attacked`: con el jugador a 1 m sigue `Idle` y no ataca.
  - `Damage_aggroes_and_chases_at_6`: después de `ReceiveDamage(12, 0)` pasa a `Chasing`, con `MoveTarget` = jugador y `MoveSpeed 6`.
  - `Attacks_every_2s_in_melee_range`: en rango (borde ≤ 2,5) ataca en el primer tic y vuelve a atacar en t = 2,0, no en 1,99. Mientras está en rango, `MoveTarget` es null.
  - `Attacks_are_update_rate_independent`: con el jugador siempre en rango hasta t = 6, los tics de 0,05 s y un único tic en t = 6 suman el mismo número de ataques (4, en 0, 2, 4 y 6). Un tic que llega tarde y fuera de rango no acumula ataques pendientes.
  - `Leash_at_40m_from_origin`: con la posición a 40,01 m del origen pasa a `Returning`, con `MoveSpeed 8`, `MoveTarget` = origen e `IsImmune` true; `ReceiveDamage` aplica 0.
  - `Heals_to_full_on_arrival`: al llegar al origen (tolerancia técnica de 0,5 m) da `Idle`, `Health == MaxHealth` y `Healed` true.
  - `Returns_when_player_dies`.
  - `Death_schedules_respawn_at_180s`: matarlo en t = 10 deja `Dead` y `RespawnAt` 190; no reaparece en t = 189,99.
  - `Respawn_delayed_while_player_within_20m`: en t = 190 con el jugador a 19,99 m del origen sigue `Dead`; en t = 200 con el jugador a 20,0 m reaparece con `Respawned` true, vida llena, en el origen y en `Idle`.
  - `Dead_enemy_ignores_damage`.
- [ ] **Step 2: Ejecutar para ver que falla.** `scripts/test-local.sh EnemyBrain` → FAIL.
- [ ] **Step 3: Implementar.** El próximo ataque se ancla al calendario: mientras haya ataques debidos y el jugador esté en rango, se suma el intervalo al próximo ataque; si está fuera de rango y el ataque ya tocaba, el próximo ataque pasa a `now`. La distancia de persecución se mide en 3D desde `Origin` hasta la posición que pasa Unity.
- [ ] **Step 4: Ejecutar para ver que pasa.** → PASS y la suite completa en verde.
- [ ] **Step 5: Commit.** `feat(core): comportamiento del Cangrejo de brea (persecución, vuelta inmune y reaparición)`

### Task 8: Estado del personaje, nombre y guardado versionado

**Files:**
- Create: `src/Legado.Core/Characters/CharacterState.cs`, `src/Legado.Core/Characters/NameRules.cs`, `src/Legado.Core/Saving/SaveGameCodec.cs`, `src/Legado.Core/Saving/SaveGameException.cs`
- Test: `tests/Legado.Core.Tests/Characters/NameRulesTests.cs`, `tests/Legado.Core.Tests/Saving/SaveGameCodecTests.cs`

**Interfaces:**
- Consumes: `ExperienceTrack` (tarea 3), `Inventory` (tarea 5), `CorpseRegistry` y `Corpse` (tarea 6), y `JsonParser` y `JsonWriter` (tarea 1).
- Produces:
  - `enum NameError { None, Empty, Invalid }` y `static class NameRules { const int MinLength = 3; const int MaxLength = 16; static NameError Validate(string? raw, out string normalized); }`.
  - `sealed class CharacterState { CharacterState(string name, ExperienceTrack progress, Inventory inventory, CorpseRegistry corpses, Vec3? savedPosition, int? savedHealth); string Name; ExperienceTrack Progress; Inventory Inventory; CorpseRegistry Corpses; Vec3? SavedPosition; int? SavedHealth; static CharacterState CreateNew(string name, ContentCatalog c); }`. `CreateNew` lanza `ArgumentException` con un nombre no válido y deja `SavedPosition` y `SavedHealth` a null (personaje nuevo: punto de inicio y vida llena). La partida actualiza los dos antes de cada guardado (P5).
  - `static class SaveGameCodec { const string Format = "legado-save"; const int CurrentVersion = 1; static string Serialize(CharacterState s, DateTimeOffset savedAtUtc); static CharacterState Deserialize(string json, ContentCatalog c); }`. Cualquier fallo lanza `SaveGameException`.
  - Esquema de la versión 1 (claves exactas): `format`, `version`, `savedAtUtc` (ISO 8601 con `"o"`) y `character`, que contiene `name`, `level`, `xpIntoLevel`, `position` [x, y, z] (o `null` en un personaje nuevo), `health` (vida actual, o `null` en un personaje nuevo), `doubloons`, `equipped` (`weapon`/`head`/`torso`/`legs` → id), `castawayHold` [ids], `bag` [ids], `nextCorpseSequence` y `corpses` [`id`, `position` [x, y, z], `createdAtUtc`, `expiresAtUtc`, `equipped`, `bag`, `doubloons`]. Las misiones, la fruta y el bloqueo semanal se añaden en las fases 2 y 3 con la versión 2 y una migración desde la 1.

- [ ] **Step 1: Escribir los tests que fallan.**
  - `NameRules`, casos válidos: `"Íñigo"`; `"Ana-María"`; `"  Bob  "` se normaliza a `"Bob"`; 3 letras; 16 letras; `"Íñigo"` (NFD) se normaliza a la forma NFC `"Íñigo"`.
  - `NameRules`, casos `Empty`: `null`, `""` y `"   "`.
  - `NameRules`, casos `Invalid`: `"Al"` (2); 17 letras; `"Bob1"`; `"Bob😀"`; `"Жора"` (letras fuera del alfabeto latino); `"Bob_X"`; un tabulador dentro del nombre.
  - Las letras válidas son las de `char.IsLetter` dentro de los bloques latinos U+0041-U+024F.
  - `SaveGameCodec`, casos que funcionan: `Round_trip_preserves_everything` (personaje de nivel 4 con 120 de experiencia, en la posición (12,5, 0, −40,25) con 87 de vida, `weapon_03` puesto, sable en el hueco aparte, 3 objetos en la bolsa, 15 doblones y 2 cadáveres con contenido y fechas). `Output_has_format_and_version_1`. `Serialize_is_culture_independent` (con `es-ES`, las posiciones se escriben con punto decimal).
  - `SaveGameCodec`, casos que lanzan `SaveGameException`: `Truncated_json_throws_SaveGameException`, `Unknown_future_version_throws`, `Wrong_format_throws` y `Invalid_content_throws` (id desconocido, nivel 11, `xpIntoLevel` ≥ `XpToNext`, nombre no válido, bolsa de 21, `health` negativa, `position` sin 3 números).
  - `New_character_saves_null_position_and_health` y los recupera como null.
  - `Expired_corpses_are_kept_on_load`: la caducidad la aplica la partida, no el códec.
- [ ] **Step 2: Ejecutar para ver que fallan.** `scripts/test-local.sh NameRules` y `scripts/test-local.sh SaveGame` → FAIL.
- [ ] **Step 3: Implementar** sobre `JsonValue`, `JsonWriter` y `JsonParser`. `Deserialize` reconstruye con `Inventory.Restore` y `CorpseRegistry.Restore` y convierte sus excepciones en `SaveGameException`.
- [ ] **Step 4: Ejecutar para ver que pasan.** → PASS y la suite completa en verde.
- [ ] **Step 5: Commit.** `feat(core): estado del personaje, reglas del nombre y guardado JSON versionado`

### Task 9: Simulación de la partida (GameSession)

**Files:**
- Create: `src/Legado.Core/Simulation/GameSession.cs`, `src/Legado.Core/Simulation/SessionEvent.cs`
- Test: `tests/Legado.Core.Tests/Simulation/GameSessionCombatTests.cs`, `GameSessionDeathTests.cs`, `GameSessionInventoryTests.cs`

**Interfaces:**
- Consumes: todo lo anterior.
- Produces:
  - `enum SessionEventKind { DamageDealt, DamageTaken, EnemyKilled, ExperienceGained, DoubloonsGained, LevelUp, AbilityUnlocked, AbilityRejected, ChargeStarted, LootBodyCreated, LootBodyRemoved, EnemyRespawned, PlayerDied, PlayerRespawned, CorpseCreated, CorpseRecovered, CorpsePartiallyRecovered, CorpseExpired, SaveRequested }`.
  - `sealed record SessionEvent(SessionEventKind Kind, string? SubjectId, int Amount, AbilityUseResult? Rejection, Vec3? Position, double Duration)`.
  - `sealed class GameSession`:
    - Constructor: `GameSession(ContentCatalog content, CharacterState character, IGameRandom random, double now, DateTimeOffset utcNow)`, que usa `content.TestIsland`.
    - Estado: `CharacterState Character`, `Vitality PlayerHealth`, `StatBlock Stats`, `Vec3 PlayerPosition`, `bool PlayerDead`, `CooldownTracker Cooldowns`, `IReadOnlyList<AbilityData> UnlockedAbilities`, `IReadOnlyList<EnemyBrain> Enemies`, `IReadOnlyList<LootBody> LootBodies` y `RespawnPointData NearestRespawnPoint`.
    - Arranque: `static Vec3 StartPosition(ContentCatalog c, CharacterState s)` devuelve `s.SavedPosition` si existe y, si no, la posición de `PlayerStartPointId`. La vida inicial es `SavedHealth` (recortada al máximo actual) o la vida llena si es null. Antes de emitir `SaveRequested`, la partida copia la posición y la vida actuales en `Character` (P5). Si se guarda estando muerto, se guarda la posición de la muerte y vida 0, y al cargar el jugador sigue muerto y puede reaparecer tras la espera de 3 s.
    - Combate y tiempo:
      - `IReadOnlyList<SessionEvent> UseAbility(string abilityId, string? targetSpawnId, double now, bool isMoving)`.
      - `IReadOnlyList<SessionEvent> Tick(double now, DateTimeOffset utcNow, Vec3 playerPosition, IReadOnlyDictionary<string, Vec3> enemyPositions)`.
      - `void NotifyMoved(double now)` y `void NotifyJumped(double now)`.
    - Muerte: `bool CanRespawn(double now)` e `IReadOnlyList<SessionEvent> Respawn(double now)`.
    - Botín y equipo: `TakeResult TakeLoot(string bodyId, int index)`, `int TakeAllLoot(string bodyId)` (−1 si el cuerpo está demasiado lejos), `EquipResult Equip(int bagIndex)`, `EquipResult EquipFromHold(string itemId)` y `bool Destroy(int bagIndex)`.

- [ ] **Step 1: Escribir los tests que fallan** (catálogo embebido y `ScriptedRandom`).
  - Combate:
    - `Kill_level1_crab_gives_50xp_and_doubloons`: `slash` (12) y `boarding_cleave` (30) respetan la recarga global y dejan al cangrejo de 90 a 0. Salen `EnemyKilled`, `ExperienceGained 50`, `DoubloonsGained` en 1-2 y `SaveRequested`.
    - `Locked_ability_is_rejected_NotLearned` (`ramming_charge` en el nivel 1).
    - `Out_of_range_uses_edge_distance` (centros a 3,7 m, con radios 0,5 y 0,7 → en rango; a 3,71 m → `OutOfRange`).
    - `Level_up_raises_health_by_20_and_unlocks_charge_at_3`: salen `LevelUp` y `AbilityUnlocked` con `SubjectId "ramming_charge"`, y la vida actual sube 20.
    - `Charge_applies_damage_on_arrival`: `ChargeStarted` con destino y duración, y el daño llega en el `Tick` posterior a `now + Duration`, no antes.
    - `Deck_sweep_hits_at_most_5`.
    - `Closed_guard_halves_crab_damage_for_6s` (7 → 4).
    - `Damage_aggroes_crab_and_regen_waits_5s_after_dealing_damage`.
  - Muerte y cadáveres:
    - `Player_death_creates_corpse_and_strips_carried`: salen `PlayerDied` y `CorpseCreated` en la posición de la muerte. El náufrago sigue puesto, la experiencia y el nivel no cambian y el cangrejo vuelve a su sitio.
    - `Respawn_waits_3s_and_uses_nearest_point`: salen `PlayerRespawned` con `Position` del punto más cercano, vida llena, náufrago en los huecos vacíos y `SaveRequested`.
    - `Dead_player_cannot_use_abilities`.
    - `Approaching_corpse_recovers_it`: a 3,01 m no pasa nada; a 3,0 m sale `CorpseRecovered` sin ninguna acción del jugador.
    - `Load_resumes_saved_position_and_health`: un personaje con `SavedPosition` (5, 0, 7) y `SavedHealth` 60 arranca ahí con 60; uno nuevo arranca en `port` con la vida llena.
    - `Corpse_expires_by_utc_even_without_ticks_for_30_minutes` (un solo `Tick` con `utcNow` 30 minutos más tarde → `CorpseExpired`).
  - Inventario:
    - `Loot_body_holds_item_when_bag_full`.
    - `Loot_within_5m_is_allowed_and_beyond_is_TooFar` (distancia de borde ≤ 5 → `Taken`; 5,01 → `TooFar`).
    - `Loot_body_disappears_after_300s_with_its_items` (sigue en 299,99 s; en 300 s sale `LootBodyRemoved` y los objetos se pierden).
    - `Equip_recomputes_stats` (el Poder sube con `weapon_02` en el nivel 2).
    - `Equipping_armor_raises_current_health_and_removing_clamps` (regla de `Vitality.SetMax`).
    - `Destroy_requests_save`.
- [ ] **Step 2: Ejecutar para ver que fallan.** `scripts/test-local.sh GameSession` → FAIL.
- [ ] **Step 3: Implementar.**
  - La partida orquesta: no contiene reglas nuevas, solo llama a las de las tareas 3-8.
  - Los enemigos sin posición en `enemyPositions` conservan la última conocida.
  - Para los cuerpos de los enemigos: un enemigo sin objetos no deja cuerpo, y los ids de los cuerpos son `"body-" + secuencia`.
  - Se emite `SaveRequested` al subir de nivel, al matar, al coger botín, al equipar, al destruir, al morir, al reaparecer y al recuperar o perder un cadáver.
- [ ] **Step 4: Ejecutar para ver que pasan.** → PASS y la suite completa en verde.
- [ ] **Step 5: Commit.** `feat(core): simulación de la partida de la fase 1 sobre las reglas compartidas`

### Task 10: Textos y formato del cliente

**Files:**
- Modify: `src/Legado.Client.Logic/Legado.Client.Logic.csproj` (`ProjectReference` a `Legado.Core`), `src/Legado.Client.Logic/Hud/HudFormat.cs`, `src/Legado.Client.Logic/Localization/es.json`, `en.json`
- Create: `src/Legado.Client.Logic/Localization/MessageKeys.cs`, `src/Legado.Client.Logic/Localization/TextFormat.cs`
- Modify: `tests/Legado.Client.Logic.Tests/Legado.Client.Logic.Tests.csproj` (referencia a `Legado.Core`)
- Test: `tests/Legado.Client.Logic.Tests/Hud/HudFormatTests.cs` (ampliar), `Localization/MessageKeysTests.cs`, `Localization/ContentKeysTests.cs`, `Localization/TextFormatTests.cs`

**Interfaces:**
- Consumes: `AbilityUseResult`, `EquipResult`, `TakeResult` y `ContentCatalog.LocalizationKeys()`.
- Produces:
  - `HudFormat`:
    - `static NumberFormatInfo NumberFormat(string language)`: clona la invariante y pone «,» como separador decimal en `es`. No depende de las culturas instaladas, porque Unity puede ejecutarse con globalización invariante.
    - `static string Cooldown(double remainingSeconds, string language)`: devuelve «1,2» en `es` y «1.2» en `en`, con las mismas reglas que ahora. La sobrecarga antigua se borra en la tarea 12.
    - `static string Meters(double meters)`: entero redondeado.
    - `static string TimeLeft(TimeSpan t)`: `"mm:ss"`, con los segundos redondeados hacia arriba.
  - `static string TextFormat.Format(Localizer loc, string key, params object[] args)`: sustituye `{n}` con el formato numérico del idioma actual.
  - `MessageKeys`:
    - `static string? ForRejection(AbilityUseResult r)`: `OnCooldown` → `error.on_cooldown`; `NoTarget` → `error.no_target`; `OutOfRange` → `error.out_of_range`; `AlreadyCasting` → `error.already_casting`; `OnGlobalCooldown` → `error.global_cooldown`; `MovingCast` → `error.moving_cast`; `TooClose` → la clave de «demasiado cerca» de `textos-fase1.md`; `NotLearned` → null (los huecos bloqueados se ven vacíos).
    - `static string? ForEquip(EquipResult r)`: `LevelTooLow` → `error.level_too_low_item`; `BagFull` → `error.bag_full`.
    - `static string? ForTake(TakeResult r)`: `BagFull` → `error.bag_full`; `TooFar` → `error.out_of_range`.

- [ ] **Step 1: Añadir a `es.json`/`en.json` los textos aprobados, copiados literalmente de la narrativa.**
  - §1.5: nombre y descripción de las 5 habilidades (`ability.<id>.name`/`.description`).
  - §1.6: las 3 piezas de náufrago (`item.<id>.name`/`.description`) e `item.tag.castaway`.
  - `enemy.tar_crab.name` («Cangrejo de brea» / «Tar Crab»).
  - §5.1: todas las claves.
  - §5.2: `death.*`, `respawn.port`, `respawn.jungle`, `corpse.marker`, `corpse.time_left`, `corpse.recovered`, `corpse.partial`, `corpse.expired`, `place.port` y `place.island_heart`.
  - §5.3: todas salvo `error.cannot_destroy_quest_item`.
  - §5.5: `error.moving_cast`, `error.global_cooldown`, `level.up`, `level.ability_unlocked`, `level.max` y `xp.gained`.
  - Las claves `ability.test_*` y `target.training_dummy` se quedan hasta la tarea 12.
  - De `docs/superpowers/specs/2026-12-01-textos-fase1.md`, con sus claves y textos es/en tal cual: los 40 nombres de equipo, el error de «demasiado cerca» y las etiquetas Poder, Vida, Nivel y Experiencia. Los nombres de equipo deben usar las claves `item.<id>.name` de `items.json` (`item.weapon_01.name` … `item.legs_10.name`); si el fichero usa otras claves o aún no tiene la aprobación de Nacho, se para y se avisa al productor.
- [ ] **Step 2: Escribir los tests que fallan.**
  - `Cooldown_uses_comma_in_spanish` (`(1.23, "es")` → «1,2») y `Cooldown_uses_point_in_english`; `(6, "es")` → «6». `Meters(12.4)` → «12». `TimeLeft(29:59.2)` → «30:00»; `TimeLeft(0)` → «00:00».
  - `Format_uses_language_decimal_separator`.
  - `Every_rejection_maps_to_existing_key_or_null`.
  - `Every_content_localization_key_exists_in_es_and_en` (con `ContentCatalog.LoadEmbedded().LocalizationKeys()`).
  - `Phase1_texts_file_keys_exist`: las claves del error «demasiado cerca» y de las etiquetas Poder, Vida, Nivel y Experiencia de `textos-fase1.md` existen en los dos idiomas (lista estática en el test, copiada del fichero).
  - `Placeholders_match_between_languages`: el conjunto de `{n}` de cada clave coincide en `es` y en `en`.
  - El test de paridad de claves que ya existe sigue en verde.
- [ ] **Step 3: Ejecutar para ver que fallan.** `scripts/test-local.sh HudFormat` y `scripts/test-local.sh Keys` → FAIL.
- [ ] **Step 4: Implementar.**
- [ ] **Step 5: Ejecutar para ver que pasan.** → PASS y la suite completa en verde. Ejecutar también `bash scripts/sync-unity-libs.sh --configfile tools/offline.nuget.config`, que debe copiar las dos DLL sin errores.
- [ ] **Step 6: Commit.** `feat(client): textos de la fase 1 en español e inglés y decimales según el idioma`

### Task 11: Unity: arranque, nombre, menú, guardado en disco y título de ventana

**Files:**
- Create: `src/Legado.Client.Logic/Saving/SaveFileStore.cs`; test: `tests/Legado.Client.Logic.Tests/Saving/SaveFileStoreTests.cs`
- Create: `client/Assets/Scripts/Flow/GameFlow.cs`, `client/Assets/Scripts/UI/StartScreenView.cs`, `client/Assets/Scripts/UI/ConfirmDialogView.cs`
- Modify: `client/Assets/Scripts/World/WorldBootstrap.cs` (arranca `GameFlow`; el mundo se monta después de elegir personaje), `client/Assets/Editor/ProjectSetup.cs` (`ApplyPlayerSettings`)
- Test: `client/Assets/Tests/EditMode/ProjectSetupTests.cs`, `client/Assets/Tests/EditMode/StartScreenTests.cs`

**Interfaces:**
- Consumes: `SaveGameCodec`, `CharacterState`, `NameRules` y `ContentCatalog` (tareas 2 y 8); `LocalizationHub` (existente).
- Produces:
  - `enum SaveLoadStatus { Loaded, Missing, RecoveredFromBackup, Corrupt }`.
  - `sealed class SaveFileStore`, con `SaveFileStore(string directory)` y las constantes `FileName = "character.json"` y `BackupFileName = "character.bak.json"`. Métodos:
    - `bool Exists`.
    - `SaveLoadStatus TryLoad(ContentCatalog c, out CharacterState? state)`.
    - `void Save(CharacterState s, DateTimeOffset utcNow)`: escribe `.tmp`, pasa el actual a `.bak` y renombra el temporal.
    - `void Delete()`: borra el principal, la copia y el temporal.

    Si el principal y la copia están corruptos, el principal se renombra a `character.corrupt-<yyyyMMddHHmmss>.json` y devuelve `Corrupt`. Nunca lanza por un contenido malo.
  - `GameFlow` (MonoBehaviour): crea `SaveFileStore(Application.persistentDataPath)`, muestra `StartScreenView` y, al confirmar, llama a `WorldBootstrap.BuildWorld(CharacterState)` (tarea 12). Guarda en `OnApplicationQuit` y cuando llega `SaveRequested`.
  - `ProjectSetup.ProductName = "El Legado del Rey Ahogado"` y `ProjectSetup.ApplyPlayerSettings()`, que fija `PlayerSettings.productName` y se llama desde `Run()`. El ejecutable sigue siendo `Legado.exe`.

- [ ] **Step 1: Tests de `SaveFileStore` que fallan** (en un directorio temporal): `Missing_when_no_file`; `Save_then_load_round_trips`; `Second_save_keeps_previous_as_backup`; `Corrupt_main_loads_backup` → `RecoveredFromBackup`; `Both_corrupt_renames_and_returns_Corrupt` (el fichero renombrado existe y conserva su contenido); `Future_version_is_treated_as_corrupt_without_overwriting`; `Delete_removes_all`. Ejecutar `scripts/test-local.sh SaveFileStore` → FAIL. Implementar y volver a ejecutar → PASS.
- [ ] **Step 2: Pantalla de inicio en uGUI por código**, como `HudBuilder`.
  - Sin guardado: `name.title`, un campo con `name.placeholder`, el botón `name.confirm` y el error `name.error.empty` o `name.error.invalid` según `NameRules.Validate`.
  - Con guardado: `menu.continue` y `menu.delete_character`. Este último abre `ConfirmDialogView` con `menu.delete_character.confirm` ({0} = nombre), `menu.delete_character.yes` y `common.cancel`; al confirmar, llama a `Delete()` y vuelve a la pantalla de nombre.
  - El selector de idioma está visible en esta pantalla.
  - Con `Corrupt`, se va a la pantalla de nombre sin texto nuevo y se registra un aviso con `Debug.LogWarning`.
- [ ] **Step 3: Tests EditMode.** `ProductName_is_exact_title` y `ApplyPlayerSettings_sets_productName`. `Name_validation_maps_to_error_keys` sobre un método estático de `StartScreenView` (`static string? ErrorKeyFor(NameError e)`).
- [ ] **Step 4: Verificar.** Revisión estática: ningún literal visible en el código, salvo `ProductName`. Push y `unity.yml` en verde (tests EditMode y build).
- [ ] **Step 5: Commit.** `feat(client): pantalla de nombre, borrar personaje, guardado local y título de ventana`

### Task 12: Unity: isla de prueba, Cangrejos de brea y combate del Espadachín

**Files:**
- Modify: `client/Packages/manifest.json` (`com.unity.ai.navigation` con una versión compatible con 6000.3 y `com.unity.modules.ai`), `client/Assets/Scripts/Legado.Client.asmdef` (`Unity.AI.Navigation`)
- Modify: `client/Assets/Scripts/World/WorldBootstrap.cs` (`BuildWorld(CharacterState)`: suelo de `GroundSize`, marcas de los puntos de reaparición, cangrejos desde `TestIsland`, `NavMeshSurface` construida en tiempo de ejecución), `client/Assets/Scripts/Player/PlayerController.cs`, `client/Assets/Scripts/Player/PlayerInputReader.cs`, `client/Assets/Scripts/Combat/PlayerCombat.cs`, `client/Assets/Scripts/UI/ActionBarView.cs`, `client/Assets/Scripts/UI/TargetFrameView.cs`, `client/Assets/Scripts/UI/FloatingDamage.cs`, `client/Assets/Scripts/UI/HudBuilder.cs`, `client/Assets/Scripts/Provisional/ProvisionalValues.cs`
- Create: `client/Assets/Scripts/Simulation/GameSessionHost.cs`, `client/Assets/Scripts/Enemies/EnemyView.cs`
- Delete: `client/Assets/Scripts/Provisional/TestAbilities.cs`, `client/Assets/Scripts/Provisional/TrainingDummy.cs`, y en `src/` la firma antigua de `CastController.TryUse`, el parámetro y la propiedad `Damage` de `AbilityDefinition` (con sus tests), la sobrecarga antigua de `HudFormat.Cooldown` y las claves `ability.test_*` y `target.training_dummy`
- Test: `client/Assets/Tests/EditMode/ActionBarSlotsTests.cs`, `client/Assets/Tests/EditMode/SessionEventRoutingTests.cs`

**Interfaces:**
- Consumes: `GameSession` y `SessionEvent` (tarea 9); `Locomotion` (tarea 3); `MessageKeys`, `HudFormat` y `TextFormat` (tarea 10); `GameFlow` (tarea 11).
- Produces:
  - `GameSessionHost` (MonoBehaviour):
    - Propiedades: `GameSession Session` y `event Action<SessionEvent> EventRaised`.
    - En cada `Update` llama a `Session.Tick(Time.timeAsDouble, DateTimeOffset.UtcNow, …)` con las posiciones de `EnemyView` y publica los eventos. `SaveRequested` llega a `GameFlow`.
    - La semilla de `SeededRandom` sale de `Environment.TickCount`.
  - `EnemyView` (MonoBehaviour, `Targetable` con id = `SpawnId` y nombre `enemy.tar_crab.name`): mueve su `NavMeshAgent` hacia `MoveTarget` a `MoveSpeed`. Muerto se oculta y desactiva su `Targetable`; al reaparecer vuelve a su origen. Si no hay malla de navegación, se mueve en línea recta (sustituto técnico).
  - `PlayerController`: la velocidad sale de `Locomotion.LocalVelocity`. Nuevas propiedades `JumpedThisFrame` y `void BeginCharge(Vector3 destination, double duration)`, que mueve el cuerpo de forma lineal e ignora la entrada mientras dura la carga. Radio del `CharacterController`: 0,5.
  - `PlayerCombat`: las teclas 1-5 corresponden a `content.Abilities[i]`, y si la habilidad no está desbloqueada el hueco está vacío y no hace nada. La tecla 6 queda vacía. Envía `NotifyMoved` y `NotifyJumped`. Los errores salen de `MessageKeys.ForRejection`.
  - `static string? ActionBarSlots.AbilityIdFor(int slot, IReadOnlyList<AbilityData> all, int level)` en `PlayerCombat.cs`.

- [ ] **Step 1:** Mundo: la isla de prueba según `TestIsland` (los cangrejos son primitivas aplanadas; si se usa un modelo CC0, se añade a `client/CREDITS.md`), los puntos de reaparición marcados y el personaje en `GameSession.StartPosition`. Se quita el muñeco de prácticas.
- [ ] **Step 2:** Combate y HUD de combate:
  - La barra de acciones muestra los 5 huecos con el nombre localizado. El velo de recarga usa `max(GlobalRemaining, Remaining(id))` y el texto, `HudFormat.Cooldown(…, hub.Language)`.
  - El marco de objetivo muestra el nombre, el nivel y la vida del cangrejo con `HudFormat.Health`.
  - Los números flotantes salen de `DamageDealt` y `DamageTaken`.
  - `ChargeStarted` llama a `BeginCharge`.
- [ ] **Step 3: Limpieza** en `src/` de lo listado en Delete. `scripts/test-local.sh` en verde tras borrar los tests de `Damage` y de la firma antigua. `ProvisionalValues` conserva solo los valores técnicos de tacto (gravedad, salto, cámara y Tab).
- [ ] **Step 4: Tests EditMode.** `AbilityIdFor` en el nivel 1 devuelve `slash`, `boarding_cleave` y luego null, null, null y null; en el nivel 9, los 5. `SessionEventRoutingTests` comprueba que el host enruta `SaveRequested` a una función de guardado falsa. El smoke test sigue usando `Localizer`. `GameFlow` guarda con `SavedPosition` y `SavedHealth` al día (los copia la partida antes de `SaveRequested`; al salir, `GameFlow` pide a la partida que los copie antes de guardar).
- [ ] **Step 5: Verificar.** Revisión estática y `unity.yml` en verde.
- [ ] **Step 6: Commit.** `feat(client): isla de prueba con Cangrejos de brea y combate del Espadachín`

### Task 13: Unity: HUD de personaje, bolsa, equipo, botín, muerte y cadáveres

**Files:**
- Create: `client/Assets/Scripts/UI/PlayerFrameView.cs`, `BagView.cs`, `EquipmentView.cs`, `ItemTooltipView.cs`, `LootWindowView.cs`, `DeathScreenView.cs`, `CorpseMarkerView.cs`, `MessageFeedView.cs`
- Modify: `client/Assets/Scripts/UI/HudBuilder.cs`, `client/Assets/Scripts/UI/ErrorMessageView.cs`, `client/Assets/Scripts/Player/PlayerInputReader.cs` (`BagTogglePressed` con `<Keyboard>/b`, `EquipmentTogglePressed` con `<Keyboard>/c`, `RightClickedWithoutDrag`), `client/Assets/Scripts/Combat/TargetingController.cs` (clic derecho sin arrastre sobre el cuerpo de un enemigo abre su botín)
- Test: `client/Assets/Tests/EditMode/HudTextsTests.cs`

**Interfaces:**
- Consumes: `GameSessionHost` (tarea 12), `GameSession` (tarea 9), `HudFormat`, `TextFormat` y `MessageKeys` (tarea 10) y `ConfirmDialogView` (tarea 11).
- Produces:
  - `static string? MessageFeedView.KeyFor(SessionEvent e)`: `ExperienceGained` → `xp.gained`, `DoubloonsGained` → `doubloons.gained`, `LevelUp` → `level.up`, `AbilityUnlocked` → `level.ability_unlocked`, `CorpseRecovered` → `corpse.recovered`, `CorpsePartiallyRecovered` → `corpse.partial`, `CorpseExpired` → `corpse.expired` y `AbilityRejected` → `MessageKeys.ForRejection`.
  - `static string DeathScreenView.RespawnButtonKey(RespawnPointData p)`, que devuelve `p.ButtonKey`.

- [ ] **Step 1: Marco del jugador.** Nombre, vida (`HudFormat.Health`), nivel, y barra de experiencia o `level.max` en el nivel 10, con las etiquetas «Nivel» y «Experiencia» de `textos-fase1.md`.
- [ ] **Step 2: Bolsa (`bag.title`) y equipo (`equipment.title`).**
  - Bolsa de 20 huecos. Al hacer clic en una pieza se equipa; si no se puede, sale `error.level_too_low_item` ({0} = nivel) o `error.bag_full`. El botón `bag.destroy` abre `ConfirmDialogView` con `bag.destroy.confirm`.
  - Equipo: los 4 huecos (`slot.*`) y el hueco aparte `slot.castaway`; al hacer clic en una pieza de náufrago se equipa (`EquipFromHold`). El total de doblones se muestra con la etiqueta `doubloons`.
  - El detalle de un objeto muestra su nombre, su estadística con la etiqueta Poder o Vida de `textos-fase1.md`, `item.required_level` e `item.tag.castaway`.
  - **B** abre y cierra la bolsa y **C** abre y cierra el equipo.
- [ ] **Step 3: Ventana de botín** (`loot.title`, `loot.take`, `loot.take_all`). Se abre con clic derecho sin arrastre sobre el cuerpo de un enemigo, a 5 m como máximo; más lejos sale `error.out_of_range` (`MessageKeys.ForTake(TooFar)`). Con la bolsa llena, el objeto se queda y sale `error.bag_full`. La ventana se cierra si el cuerpo desaparece (a los 300 s). El clic derecho con arrastre sigue girando la cámara (esquema WoW).
- [ ] **Step 4: Muerte y cadáveres.**
  - Pantalla de muerte con `death.title`, `death.body` y el botón `death.respawn` ({0} = `respawn.port` o `respawn.jungle`, el más cercano), desactivado hasta que `CanRespawn` sea true.
  - Una marca por cadáver con icono, `corpse.marker` ({0} = `HudFormat.Meters`) y `corpse.time_left` ({0} = `HudFormat.TimeLeft`). La marca queda pegada al borde de la pantalla si el cadáver está detrás de la cámara (técnico).
- [ ] **Step 5: Mensajes.** `MessageFeedView` usa `TextFormat.Format`, y `ErrorMessageView` se suscribe a `GameSessionHost.EventRaised`.
- [ ] **Step 6: Tests EditMode.** Comprobar el mapeo de `KeyFor` para cada `SessionEventKind`, sea a una clave o a null. Comprobar que cada clave usada por las vistas existe en `es` y en `en` (una lista estática `HudTexts.AllKeys` comparada con `Localizer.Keys`).
- [ ] **Step 7: Verificar.** Revisión estática y `unity.yml` en verde.
- [ ] **Step 8: Commit.** `feat(client): HUD de personaje, bolsa, equipo, botín, muerte y cadáveres`

### Task 14: Runbook, valores provisionales y ejecutable jugable en CI

**Files:**
- Modify: `docs/client/README.md` (§4, §5, §8 y §9), `CLAUDE.md` (plan activo), `docs/superpowers/plans/2026-11-26-roadmap.md` (enlace a este plan en la fila 3, sin cambiar su estado), `README.md` (estado del subproyecto 3: fase 1 en curso)
- Check: `.github/workflows/unity.yml` y `core-tests.yml` (los JSON de `src/**` ya disparan los dos; solo se cambian si falta algo)

- [ ] **Step 1: Runbook.**
  - §5 Controles: atrás a 3 m/s; teclas 1-5 con las habilidades por nivel; B (bolsa), C (equipo), clic derecho sobre el cuerpo de un enemigo a 5 m o menos (botín); el cadáver se recupera solo al acercarse a 3 m; Tab y clic como antes.
  - §8: una tabla con los valores de juego (que salen de los JSON de `src/Legado.Core/Content/Data/`, provisionales según la tabla aprobada) y otra con los valores técnicos de tacto que siguen en `ProvisionalValues.cs`. Las 11 decisiones del 30/11 pasan a «aplicadas».
  - Dónde está el guardado (`%USERPROFILE%\AppData\LocalLow\<compañía>\El Legado del Rey Ahogado\character.json`), cómo borrar el personaje y qué pasa con un guardado corrupto.
  - Qué es provisional: la isla de prueba, los cangrejos dibujados con primitivas y las posiciones de `test_island.json`.
- [ ] **Step 2: Verificar el ejecutable.**
  - `scripts/test-local.sh` en verde.
  - `unity.yml` en verde en la rama, con el artefacto `Legado-Windows` (que contiene `Legado.exe`).
  - Lista de prueba manual para Nacho en el runbook: crear el pirata; matar un cangrejo de nivel 1 y ver +50 de experiencia y los doblones; subir al nivel 3 y ver la Embestida; equipar una pieza; morir, reaparecer en el punto más cercano y recuperar el cadáver; cerrar y volver a abrir y ver que todo sigue igual; borrar el personaje.
- [ ] **Step 3: Commit.** `docs(client): controles, valores y guardado de la fase 1 del subproyecto 3`

---

## Decisiones de Nacho (01/12)

Respuestas a las preguntas que dejó abiertas la primera versión de este plan. Ya están en Global Constraints y en las tareas afectadas.

1. **P1 · Controles (esquema WoW).** El clic derecho sobre el cuerpo de un enemigo abre su botín, a una distancia máxima de 5 m. B abre y cierra la bolsa. C abre y cierra el equipo. El propio cadáver se recupera solo al acercarse a 3 m. → Tareas 2, 9, 13 y 14.
2. **P2 · Recuperar un cadáver con el hueco ocupado por una pieza que no es de náufrago.** Se respeta la pieza puesta: la del cadáver va a la bolsa y, si no cabe, se queda en el cadáver. Una pieza del cadáver solo se pone sola si el hueco está vacío o tiene la de náufrago. → Tareas 6 y 9.
3. **P3 · Textos que faltan** (40 nombres de equipo, «demasiado cerca» de la Embestida y las etiquetas Poder, Vida, Nivel y Experiencia). Los escribe `narrativa` con el patrón «material por nivel + pieza» y Nacho aprueba la lista. Se entregan en `docs/superpowers/specs/2026-12-01-textos-fase1.md`, y las tareas los toman de ese fichero (claves y textos es/en). → Tareas 10 y 13.
4. **P4 · Cuerpo de un enemigo con botín sin recoger.** Dura 5 minutos; después desaparece con el botín. → Tareas 2, 5 y 9.
5. **P5 · Al cargar la partida.** El pirata aparece en el último sitio donde estaba y con la vida que tenía; el guardado incluye la posición y la vida actual. → Tareas 8, 9, 11 y 12.
6. **P6 · Vida al cambiar de armadura.** Al ponerse armadura, la vida actual sube lo mismo que la máxima. Al quitarla, la actual se recorta si supera el nuevo máximo. Es la misma regla que al subir de nivel. → Tareas 3 y 9.

Única dependencia abierta: la tarea 10 (y después la 13) necesita que `textos-fase1.md` exista y esté aprobado por Nacho. Hasta entonces, las tareas 1-9 pueden avanzar sin bloqueo.
