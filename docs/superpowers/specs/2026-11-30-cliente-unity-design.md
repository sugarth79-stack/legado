# Subproyecto 2 · Cliente Unity base — Diseño

Aprobado por Nacho el 30-11-2026. Hoja de ruta: `docs/superpowers/plans/2026-11-26-roadmap.md` (fila 2).

## Propósito

Tener un cliente jugable mínimo que demuestre la base técnica del juego: un personaje low-poly que se mueve y combate contra un muñeco de prácticas con controles y cámara estilo WoW, usando las reglas compartidas de `Legado.Core`, con interfaz en español e inglés, compilado y probado en CI.

## Objetivos

- Ejecutable de Windows descargable desde GitHub Actions con: un trozo de isla, el personaje animado, un muñeco de prácticas, barra de acciones 1-6 con tres habilidades de prueba, marco de objetivo, barra de lanzamiento, recargas visibles, vida del muñeco y números de daño flotantes.
- Interfaz en español e inglés con selector de idioma.
- La lógica de combate vive en `Legado.Core` (reutilizable por el servidor del subproyecto 4); Unity solo representa, anima y lee la entrada.

## No objetivos

Multijugador, Nakama, enemigos que atacan, IA, razas/clases/frutas reales, barco, guardado, sonido, arte definitivo.

## Antiobjetivos

- Lógica de reglas duplicada o escrita solo en MonoBehaviours.
- Texto visible escrito directamente en código.
- Habilidades de prueba que se confundan con diseño real.
- Licencias de assets dudosas.

## Decisiones de Nacho (30-11-2026)

| Tema | Decisión |
| --- | --- |
| Dónde se compila y prueba | En su PC (Windows) y en CI de GitHub con GameCI |
| Licencia de Unity | Unity Personal gratuita; credenciales y licencia (`.ulf`) como *secrets* de GitHub |
| Plataforma de pruebas | Windows (build StandaloneWindows64) |
| Controles y cámara | Esquema de WoW |
| Arte | Gratuito CC0 (Kenney / Quaternius) ahora; definitivo más adelante |
| Combate de prueba | 3 habilidades provisionales y muñeco de prácticas |

## Decisiones técnicas de Claude (aprobadas)

- Unity **6.3 LTS** (6000.3.x), **URP**, **Input System** nuevo.
- Reglas de combate en `Legado.Core`; Unity consume Legado.Core como **DLL compilada** copiada por script a `client/Assets/Plugins/LegadoCore/` (no versionada).
- CI con GameCI: tests de Unity y build de Windows como artefacto.
- Créditos de assets en `client/CREDITS.md`.

## Decisiones de implementación (Claude, dentro de lo aprobado)

- **Lógica de cliente sin Unity en una segunda librería** `src/Legado.Client.Logic` (netstandard2.1, C# 9, sin referencias a UnityEngine), con tests xUnit: matemáticas de cámara orbital, mapeo de entrada a movimiento, servicio de localización, formateo del HUD. Se copia como DLL igual que Legado.Core. Motivo: verificable fuera del editor y reduce el código que solo puede comprobarse en Unity.
- **Escena y configuración generadas por código**: un script de editor (`ProjectSetup`) crea el asset de URP, la escena, los ajustes de build y la configuración necesaria; el mundo de prueba lo monta en tiempo de ejecución un `WorldBootstrap`. Motivo: no escribir a mano YAML de escenas de Unity sin el editor.
- **Localización propia ligera**: ficheros JSON `es.json`/`en.json` y un servicio con claves, en `Legado.Client.Logic` + componente de Unity. Motivo: simple, testeable sin Unity; se puede migrar a Unity Localization más adelante si hace falta.
- **Assets**: modelos `.glb` CC0 de los Starter Kits de Kenney publicados en GitHub (`github.com/KenneyNL`), importados con **glTFast** (`com.unity.cloud.gltfast`). Personaje del Starter Kit 3D Platformer (animaciones idle/walk/jump; ataque simulado por código). Si una pieza falta, primitivas de Unity como sustituto.

## Habilidades de prueba (PROVISIONALES, no son diseño del juego)

| Id | Nombre (ES / EN) | Tipo | Alcance | Lanzamiento | Recarga | Daño | Se interrumpe al moverse |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `test_basic_attack` | Ataque básico / Basic attack | Cuerpo a cuerpo | 3 m | 0 s | 0 s (ritmo 1,5 s) | 5 | No |
| `test_heavy_strike` | Golpe fuerte / Heavy strike | Cuerpo a cuerpo | 3 m | 0 s | 6 s | 20 | No |
| `test_shot` | Disparo / Shot | Distancia | 30 m | 2 s | 0 s | 15 | Sí |

Muñeco de prácticas: 500 de vida, se regenera por completo 5 s después del último golpe, nunca muere (a 0 se queda en 0 hasta regenerarse). Selección con Tab: enemigo más cercano dentro de 40 m y en el cono frontal de 90°; Tab de nuevo recorre los siguientes por distancia. Estos valores viven en datos del cliente marcados como provisionales, no en `Legado.Core`.

## Controles (esquema WoW)

WASD avanzar/retroceder/girar; Q/E desplazamiento lateral; espacio saltar; clic derecho + arrastrar gira cámara y personaje; clic izquierdo + arrastrar gira solo la cámara; ambos botones avanzan; rueda zoom; Tab siguiente objetivo; clic izquierdo sobre enemigo lo selecciona; Esc deselecciona; 1-6 barra de acciones (1-3 con las habilidades de prueba).

## Verificación

- Aquí (sin Unity): `Legado.Core` y `Legado.Client.Logic` con tests xUnit (`scripts/test-local.sh` / `dotnet test`).
- CI (GameCI, requiere los *secrets* `UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD`): tests EditMode de Unity, build StandaloneWindows64 y artefacto descargable. El código de Unity solo se considera verificado cuando ese CI está en verde.
- Nacho: abrir el proyecto en Windows y jugar el ejecutable.
