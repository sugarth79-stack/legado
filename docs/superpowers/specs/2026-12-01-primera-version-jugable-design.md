# Subproyecto 3 · Primera versión jugable (un jugador)

Diseño aprobado por pregunta por Nacho el 01/12/2026. GDD de referencia: `docs/superpowers/specs/2026-11-26-legado-design.md`. Base técnica: subproyecto 2 (`docs/superpowers/specs/2026-11-30-cliente-unity-design.md`).

Marcas: **[Nacho]** = decidido por Nacho; **[GDD]** = viene del GDD; **[técnico]** = decisión técnica del equipo, revisable.

## 1. Intención

Probar por primera vez el bucle completo del juego en solitario, en una partida corta: crear el pirata, subir de nivel, equiparse, morir y recuperar el cadáver, entrar en la mazmorra de historia, derrotar al jefe y conseguir la primera fruta. Todo se construye para que el servidor del subproyecto 4 reutilice las reglas sin reescribirlas.

## 2. Objetivos, no objetivos y antiobjetivos

**Objetivos**
- Partida de **30-45 minutos**, del **nivel 1 al 10**, que termina con la fruta común y su poder en uso. [Nacho]
- Las reglas nuevas viven en la librería compartida con tests; Unity solo presenta y lee la entrada. [Nacho, enfoque B]
- Se aplican las 11 decisiones de controles y combate del 30/11 (`docs/client/README.md` §8). [Nacho]

**No objetivos** (llegan en otros subproyectos)
- Multijugador, servidor, PvP, saqueo de otros jugadores (4).
- Otras razas, clases y roles (9).
- Mercado y uso de los doblones (8); oficios; barco; tripulación; hambre y cansancio.
- Hierro abisal y buzo.

**Antiobjetivos**
- Inventar diseño: cualquier hueco nuevo se pregunta a Nacho.
- Reglas de juego escritas en scripts de Unity.
- Texto visible sin localizar en español e inglés.
- Quedarse atascado tras morir.

## 3. Personaje

- Una raza, **Humano**; una clase, **Espadachín**; rol **daño**. No hay pantalla de elección de raza, clase ni rol. [Nacho]
- Habilidades que se desbloquean al subir [Nacho]:

| Nivel | Habilidad |
| --- | --- |
| 1 | Ataque básico |
| 1 | Tajo fuerte |
| 3 | Carga: te lanza hacia el objetivo |
| 6 | Golpe en área contra enemigos cercanos |
| 9 | Defensa breve: reduce el daño recibido un tiempo |

- Las tres habilidades de prueba del subproyecto 2 se sustituyen por estas.
- **Recarga global de 1,5 s** común a todas las habilidades. [Nacho 30/11]

## 4. Progreso

- Experiencia por **matar enemigos** y por **4-5 misiones cortas** que abren el arco pirata "La Carta del Rey Ahogado" y llevan hasta la mazmorra. [Nacho]
- Nivel máximo en esta versión: **10**; la experiencia por encima se descarta. [Nacho; técnico]

## 5. Equipo, bolsa y doblones

- **4 huecos de equipo**: arma, cabeza, torso, piernas. **Bolsa de 20 huecos**. [Nacho]
- El equipo lo sueltan los enemigos y lo dan las misiones; tiene nivel y mejores estadísticas a más nivel. [Nacho]
- Los enemigos sueltan **doblones**; en esta versión solo se acumulan. [Nacho; GDD: doblones solo jugando]
- **Equipo de náufrago**: espada oxidada y ropa sin valor. No se pierde al morir, no se puede vender. Se lleva puesto al empezar y al reaparecer si los huecos están vacíos. [Nacho]
- El equipo tiene **nivel mínimo** para ponérselo. [Nacho]
- **Objetos de misión** (como la llave de las ruinas): no se pierden nunca al morir. [Nacho]
- **Botín**: los doblones se recogen solos al matar; los objetos se ven en una ventana al interactuar con el cuerpo del enemigo; con la bolsa llena, el objeto se queda en el cuerpo y no se puede coger. Se pueden **destruir** objetos desde la bolsa, con confirmación. [Nacho]

## 6. Muerte, cadáver y reaparición

- Al morir se pierde todo lo que se lleva (equipo puesto, bolsa, doblones), salvo el equipo de náufrago. Queda en el cadáver. [GDD]
- **No se pierde experiencia.** [Nacho]
- Cada muerte deja **su propio cadáver**; cada uno dura **30 minutos en tiempo real**, también con el juego cerrado. [GDD, Nacho]
- Reaparición en el **más cercano de 3 puntos**: puerto, centro de la isla, entrada de la mazmorra. [Nacho]
- La fruta se conserva al morir (es PvE). [GDD]
- **Recuperar el cadáver**: al tocarlo se recupera todo de golpe; el equipo vuelve a ponerse solo (el de náufrago pasa a un hueco aparte); lo que no quepa en la bolsa se queda en el cadáver para cogerlo después. Los cadáveres se marcan en pantalla con un icono y su distancia. [Nacho]
- Si se muere ahogado, el cadáver aparece en la **orilla más cercana**. [Nacho]
- El punto de reaparición más cercano se mide en línea recta desde donde se muere. [técnico]

## 7. Mundo: Isla Alquitrán (Tar Isle)

Isla pequeña del Mar de Brea, unos 5 minutos de punta a punta, rodeada de mar. [Nacho]

| Zona | Niveles | Qué hay |
| --- | --- | --- |
| Puerto | — | Personajes que dan misiones; punto de reaparición |
| Playa | 1-3 | Bestia de playa |
| Selva con campamento | 4-7 | Piratas rivales con espada y con pistola; punto de reaparición en el centro |
| Ruinas en lo alto | 8-10 | Entrada a la mazmorra; punto de reaparición |

- **Enemigos** [Nacho]: en la isla, bestia de playa, pirata rival con espada y pirata rival con pistola; dentro de la mazmorra, 2 tipos más; el jefe. Todos reaparecen al cabo de un tiempo.
- **Comportamiento** [Nacho]: la bestia de playa solo ataca si se la ataca; los piratas rivales y los enemigos de la cripta atacan al verte; si te alejas lo suficiente dejan de perseguirte, vuelven a su sitio y se curan. El **puerto es zona segura**: los enemigos no entran. Radios y distancias, en la tabla de números.
- El borde del mar se cierra con un límite invisible. [técnico]
- Arte: modelos low-poly gratuitos (Kenney, CC0) o equivalentes con licencia CC0. [técnico]

## 8. Mazmorra: La Cripta del Contramaestre (The Boatswain's Crypt)

- Mazmorra de historia en las ruinas, **10-15 minutos**, **nivel 10**, en solitario. [Nacho]
- **Tres salas** con enemigos; la puerta de cada sala se abre al limpiarla; **jefe** al final. [Nacho]
- **Para entrar**: la llave de las ruinas y nivel 10. [Nacho]
- **Morir dentro** [Nacho]: no gasta el intento semanal (el bloqueo se aplica solo al derrotar al jefe); las salas ya limpias siguen limpias; el jefe recupera toda la vida y vuelve a la fase 1; se reaparece en la entrada y se puede volver a entrar a por el cadáver.
- **Una vez por semana**, reinicio los miércoles 04:00 UTC (regla ya programada en Legado.Core). Truco de desarrollo para reiniciar el bloqueo, ausente en la versión de jugadores. [GDD, Nacho]

**Jefe**: antiguo contramaestre del Rey Ahogado, pirata no-muerto. Nombre propuesto por narrativa, para aprobar. [Nacho]
- Fase 1: cuerpo a cuerpo con un golpe fuerte que avisa antes; se esquiva apartándose.
- Fase 2 (vida < 50 %): invoca dos esbirros y su golpe pasa a ser en área.

## 9. Fruta común de fuego

- Tipo elemental, rareza común (en el mar de facción, 100 % común). [GDD]
- El jefe la entrega al completar la mazmorra. [técnico: probabilidad 100 % en esta mazmorra de historia, coherente con "la primera, hacia nivel 10"; revisable en la tabla de números]
- Da **una habilidad**: bola de fuego a distancia con lanzamiento corto; y un **pequeño aumento de daño pasivo**. Nombre propuesto por narrativa. [Nacho]
- **Se come en el momento de conseguirla**, tras un aviso de la debilidad al agua; nunca hay una fruta sin comer en la bolsa que perder. Ocupa el hueco de fruta del nivel 10. [Nacho; GDD]
- **Debilidad al agua** [GDD, Nacho]: sin fruta se nada con normalidad. Con fruta, en agua profunda no se nada: te hundes y, si no sales en unos segundos, mueres ahogado (muerte PvE: se pierde lo que se lleva, se conserva la fruta). En agua poco profunda solo se pierde el poder mientras se está mojado.

## 10. Historia

Arco grande aprobado [Nacho]: llegas a Isla Alquitrán como grumete náufrago → en el puerto un viejo pirata te habla de la cripta del contramaestre del Rey Ahogado → los piratas rivales de la selva también la buscan → les quitas la llave de las ruinas → entras en la cripta y derrotas al contramaestre → junto a la fruta encuentras el primer indicio de la carta.

Diálogos, nombres de personajes, del jefe y de la fruta: los escribe el agente `narrativa` en español e inglés y **Nacho los aprueba antes de implementarlos**.

La estructura de las 4-5 misiones (objetivo de cada una: matar, traer, hablar; orden; cuáles son opcionales) la propone `narrativa` junto con los diálogos, y las recompensas de experiencia y equipo van en la tabla de números de `disenador-sistemas`. Nacho aprueba ambas. [técnico, proceso]

**Inicio y final** [Nacho]: al empezar solo se escribe el nombre del pirata (sin aspecto personalizable todavía); en el menú hay opción de borrar el personaje y empezar de cero. Al derrotar al jefe y comer la fruta sale un breve cierre ("Continuará…", con el primer indicio de la carta) y después se sigue jugando libre en la isla.

## 11. Controles y combate (decisiones del 30/11)

1. Atrás al 50 % (3 m/s). 2. Tab sin candidatos conserva el objetivo. 3. Alcance en 3D, de borde a borde. 4. Saltar interrumpe lanzamientos interrumpibles. 5. Lanzar en movimiento se rechaza con mensaje. 6. Esquema WoW de A/D. 7. Girar no interrumpe. 8. Decimales según idioma. 9. Ventana "El Legado del Rey Ahogado", ejecutable `Legado.exe`. 10. Recarga global 1,5 s. 11. Clic sin límite de distancia.

## 12. Guardado

- Guardado local en el PC: nivel, experiencia, equipo, bolsa, doblones, misiones, fruta, cadáveres con su hora y bloqueo de la mazmorra. Al ocurrir algo importante y al salir. **Un personaje por PC.** [Nacho]
- Formato pensado para pasar a Nakama en el subproyecto 4. [técnico]

## 13. Números

Todos los números (curva de experiencia, vida y daño por nivel, estadísticas de habilidades, enemigos y jefe, botín, regeneración de vida fuera de combate, tiempos de reaparición de enemigos, tiempo de ahogo, avisos del jefe) los propone el agente `disenador-sistemas` en **una sola tabla**, pensada para 30-45 minutos de partida. **Nacho la aprueba antes de programar.** Quedan marcados como provisionales. [Nacho]

## 14. Enfoques considerados

| Enfoque | Qué supone | Decisión |
| --- | --- | --- |
| A. Todo en Unity | Rápido ahora; incumple la regla de reglas compartidas; reescritura en el subproyecto 4; difícil de probar sin Unity | Descartado |
| **B. Reglas y simulación en la librería compartida, contenido en datos, Unity presenta** | Más trabajo inicial; el servidor reutiliza las reglas; casi todo con tests sin Unity | **Elegido por Nacho** |
| C. Servidor ya, jugando solo | Adelanta el subproyecto 4 y triplica el trabajo | Descartado |

## 15. Cómo se construye (decisiones técnicas)

- **Reglas** en `src/Legado.Core` (C# netstandard2.1, C# 9, tiempo inyectado, deterministas): experiencia y niveles, estadísticas, equipo y bolsa, botín, doblones, muerte y cadáveres, reaparición, misiones (máquina de estados), mazmorra (salas, puertas, bloqueo), comportamiento de enemigos y del jefe (decisiones; el movimiento por el terreno lo hace Unity), fruta y agua, recarga global, alcance 3D borde a borde. [técnico]
- **Contenido en datos** (JSON validado por tests): definición de enemigos, objetos, tablas de botín, misiones, habilidades, y la disposición de la isla y la mazmorra (piezas, enemigos, puntos de reaparición, personajes, zonas de agua). Lo genera `datos-contenido` a partir de la tabla aprobada. [técnico]
- **Unity** monta la isla y la mazmorra a partir de los datos; los enemigos se mueven con navegación de Unity (paquete AI Navigation, malla generada por código); HUD de bolsa, equipo, experiencia, misiones y diálogos con uGUI por código, como en el subproyecto 2. [técnico]
- Textos en `es.json`/`en.json` (o ficheros por dominio con la misma validación de paridad). [técnico]
- CI de GameCI ya operativo; cada fase termina con `.exe` descargable. [técnico]

## 16. Fases

1. **Personaje y supervivencia**: Espadachín con sus 5 habilidades, recarga global, experiencia y niveles, equipo, bolsa, doblones, muerte, cadáveres, reaparición, guardado, controles del 30/11; isla de prueba con un tipo de enemigo.
2. **Isla Alquitrán**: zonas, los tres enemigos de la isla, personajes del puerto, misiones y diálogos.
3. **Cripta y fruta**: mazmorra de tres salas, jefe de dos fases, bloqueo semanal, fruta de fuego, debilidad al agua.

Cada fase es jugable al terminar y se fusiona con aprobación de Nacho y CI en verde.

## 17. Lo que queda al equipo

Elegir modelos CC0 concretos, la forma exacta del terreno, la disposición de los elementos dentro de cada zona, la estructura de ficheros y la interfaz, siempre dentro de lo anterior. Cualquier cosa que cambie lo que el jugador vive se pregunta a Nacho.
