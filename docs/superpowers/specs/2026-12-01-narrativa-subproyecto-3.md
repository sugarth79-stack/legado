# Subproyecto 3 · Narrativa: misiones, nombres y textos (propuesta)

Propuesta del agente `narrativa` para que Nacho la apruebe **antes de implementarla**. Nada de esto entra en `es.json`/`en.json` ni en los datos hasta su aprobación.

Referencias: diseño aprobado `docs/superpowers/specs/2026-12-01-primera-version-jugable-design.md` (§7-§10) y GDD `docs/superpowers/specs/2026-11-26-legado-design.md` (§3, arco pirata "La Carta del Rey Ahogado").

Criterios:
- Mundo original: ningún nombre, personaje, lugar, término ni frase de One Piece. "Fruta del diablo" se usa solo como término genérico, como en el GDD.
- No se añaden mecánicas. Lo que la historia necesita y el diseño no dice está en **Preguntas para Nacho** (§6), marcado en el texto con **[P#]**.
- Experiencia y equipo de recompensa: los pone `disenador-sistemas` en la tabla de números; aquí no hay cifras de recompensa.
- Los identificadores (`id`) están en inglés, como en el código. Los textos `{0}`, `{1}` son huecos que rellena el juego.

---

## 1. Nombres propuestos

### 1.1 Personajes del puerto

| id | Español | English | Papel |
| --- | --- | --- | --- |
| `npc.anselm` | Anselmo el Tuerto | Anselm One-Eye | Viejo pirata. Sirvió de joven en un barco que buscaba la cripta. Da el arco principal. |
| `npc.remedios` | Madre Remedios | Ma Remedios | Dueña de la taberna del puerto. Te recoge del agua. Da la misión de inicio y la opcional. |

Solo dos personajes. El Rey Ahogado **no** tiene nombre propio en esta versión: el GDD no se lo da y lo dejo para Nacho **[P1]**.

### 1.2 Banda rival

| id | Español | English |
| --- | --- | --- |
| `faction.tar_hounds` | Los Sabuesos de la Brea | The Tar Hounds |

### 1.3 Enemigos

| id | Zona | Español | English |
| --- | --- | --- | --- |
| `enemy.tar_crab` | Playa 1-3 | Cangrejo de brea | Tar Crab |
| `enemy.hound_cutlass` | Selva 4-7 | Sabueso de sable | Hound Cutthroat |
| `enemy.hound_gunner` | Selva 4-7 | Sabueso de pistola | Hound Gunner |
| `enemy.drowned_deckhand` | Cripta | Marinero ahogado | Drowned Deckhand |
| `enemy.drowned_lantern` | Cripta | Farolero ahogado | Drowned Lanternman |
| `enemy.boatswain_thrall` | Cripta (fase 2 del jefe) | Remero del contramaestre | Boatswain's Oarsman |
| `boss.boatswain` | Cripta, jefe | Varga el Sin Aliento, contramaestre del Rey Ahogado | Varga the Breathless, the Drowned King's Boatswain |

Nombre corto del jefe para la barra de vida: **Varga el Sin Aliento / Varga the Breathless**.

Los dos nombres de la cripta no dicen cómo luchan (cuerpo a cuerpo o a distancia), porque el diseño no lo fija **[P2]**. Si Nacho decide que uno ataca a distancia, propongo cambiar "Farolero" por "Arponero ahogado / Drowned Harpooner".

### 1.4 Fruta de fuego

| id | Español | English |
| --- | --- | --- |
| `fruit.ember` | Fruta Ascua | Ember Fruit |
| `ability.ember_shot` (habilidad, bola de fuego) | Ascua arrojada | Hurled Ember |
| `passive.ember_blood` (aumento de daño pasivo) | Sangre de ascua | Ember Blood |

Descripción (tooltip):
- ES: "Fruta del diablo elemental, común. Arroja una bola de fuego al objetivo. Tus golpes queman un poco más."
- EN: "Common elemental devil fruit. Hurl a fireball at your target. Your strikes burn a little hotter."

### 1.5 Habilidades del Espadachín

Sustituyen a las tres de prueba del subproyecto 2.

| Nivel | id | Español | English | Descripción ES | Descripción EN |
| --- | --- | --- | --- | --- | --- |
| 1 | `ability.slash` | Ataque básico | Basic attack | Un tajo rápido con la espada. | A quick swing of your blade. |
| 1 | `ability.boarding_cleave` | Tajo de abordaje | Boarding Cleave | Un tajo fuerte con todo tu peso. | A heavy cut with all your weight behind it. |
| 3 | `ability.ramming_charge` | Embestida | Ramming Charge | Te lanzas hacia tu objetivo. | You hurl yourself at your target. |
| 6 | `ability.deck_sweep` | Barrido de cubierta | Deck Sweep | Golpeas a todos los enemigos cercanos. | You strike every nearby enemy. |
| 9 | `ability.closed_guard` | Guardia cerrada | Closed Guard | Recibes menos daño durante un rato. | You take less damage for a short while. |

El ataque básico conserva el nombre llano para que se reconozca; si Nacho prefiere un nombre con sabor, propongo "Tajo de cubierta / Deck Cut".

### 1.6 Equipo de náufrago y objeto de misión

| id | Hueco | Español | English | Descripción ES | Descripción EN |
| --- | --- | --- | --- | --- | --- |
| `item.rusty_cutlass` | Arma | Sable oxidado | Rusty Cutlass | Más óxido que filo. Pero corta. | More rust than edge. It still cuts. |
| `item.castaway_shirt` | Torso | Camisa de náufrago | Castaway Shirt | Salada, rota y tuya. | Salt-stiff, torn, and yours. |
| `item.castaway_breeches` | Piernas | Calzones de náufrago | Castaway Breeches | Remendados con hilo de red. | Patched with fishing twine. |
| `item.black_coral_key` | (misión) | Llave de coral negro | Black Coral Key | Abre la cripta de las ruinas. Fría como el fondo del mar. | Opens the crypt in the ruins. Cold as the sea floor. |

"Ropa" del diseño la reparto en torso y piernas, sin nada en la cabeza **[P3]**.

Etiquetas de objeto:
- `item.tag.castaway` — ES: "Náufrago: no se pierde al morir. No se puede vender." / EN: "Castaway: not lost on death. Cannot be sold."
- `item.tag.quest` — ES: "Objeto de misión: no se pierde al morir." / EN: "Quest item: never lost on death."

---

## 2. Misiones

Orden: 1 → 2 → (3 opcional en paralelo) → 4 → 5. Todas en la cadena "La Carta del Rey Ahogado / The Drowned King's Chart".

| # | id | Título ES | Title EN | Da | Tipo de objetivo | Zona | Obligatoria |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | `quest.washed_ashore` | Arrastrado por la marea | Washed Ashore | Madre Remedios | Hablar con Anselmo el Tuerto | Puerto | Sí |
| 2 | `quest.pincers_on_the_shore` | Pinzas en la orilla | Pincers on the Shore | Anselmo | Matar 6 Cangrejos de brea | Playa 1-3 | Sí |
| 3 | `quest.hounds_off_the_leash` | Sabuesos sin correa | Hounds off the Leash | Madre Remedios | Matar 10 Sabuesos de la Brea (de sable o de pistola) | Selva 4-7 | No (opcional) |
| 4 | `quest.black_coral_key` | La llave de coral negro | The Black Coral Key | Anselmo | Traer la Llave de coral negro, que llevan los Sabuesos **[P4]** | Selva con campamento 6-7 | Sí |
| 5 | `quest.boatswains_crypt` | La Cripta del Contramaestre | The Boatswain's Crypt | Anselmo | Entrar en la cripta y derrotar a Varga el Sin Aliento | Ruinas 8-10 → Cripta 10 | Sí |

Notas:
- La 3 se ofrece al entregar la 2 y puede hacerse a la vez que la 4.
- Cantidades (6 y 10): propuesta narrativa; las confirma o cambia `disenador-sistemas` en su tabla.
- La 5 se completa sola al derrotar al jefe; justo después viene el aviso de la fruta (§3) y el cierre (§4). No hay que volver al puerto **[P5]**.
- Entre el nivel 8 y el 10 no hay misión que mande a las ruinas a matar; depende de qué enemigos haya allí **[P6]**.

### Misión 1 · Arrastrado por la marea / Washed Ashore

Objetivo — ES: "Habla con Anselmo el Tuerto en el muelle." / EN: "Speak with Anselm One-Eye on the pier."

| Momento | Quién | Español | English |
| --- | --- | --- | --- |
| Entrada | Remedios | ¡Vaya, el mar escupe vivos hoy! Te sacamos del agua agarrado a un tablón, grumete. Esto es Isla Alquitrán. Huele a brea y a problemas. | Well, the sea's spitting out live ones today! We fished you out clinging to a plank, deckhand. This is Tar Isle. Smells of tar and trouble. |
| Entrada (2) | Remedios | Si quieres comer, trabaja. Y si quieres trabajo, habla con el viejo Anselmo, en el muelle. El del parche. | Want to eat? Work. Want work? Talk to old Anselm on the pier. The one with the patch. |
| En curso | Remedios | El muelle, grumete. Tuerto, barbudo, más viejo que el ron. No tiene pérdida. | The pier, deckhand. One eye, big beard, older than the rum. Can't miss him. |
| Entrega | Anselmo | ¿Náufrago? Bien. Los náufragos no tienen nada que perder. Esos son los que me gustan. | A castaway? Good. Castaways have nothing to lose. That's the kind I like. |

### Misión 2 · Pinzas en la orilla / Pincers on the Shore

Objetivo — ES: "Mata Cangrejos de brea en la playa: {0}/6" / EN: "Kill Tar Crabs on the beach: {0}/6"

| Momento | Quién | Español | English |
| --- | --- | --- | --- |
| Entrada | Anselmo | Antes de contarte nada, quiero ver si sabes sujetar esa espada. Los cangrejos de la playa me destrozan las nasas. Mata seis. | Before I tell you anything, I want to see you hold that blade. The beach crabs keep wrecking my traps. Kill six. |
| Entrada (2) | Anselmo | Ojo: no te buscan pelea. Si no los tocas, no te tocan. | Mind you, they won't start a fight. Leave them be and they'll leave you be. |
| En curso | Anselmo | ¿Seis ya? No me lo parece. La playa sigue llena de pinzas. | Six already? Doesn't look like it. The beach is still crawling with pincers. |
| Entrega | Anselmo | No está mal para alguien que llegó flotando. Siéntate. Te voy a hablar del Rey Ahogado. | Not bad for someone who washed in on a plank. Sit. I'll tell you about the Drowned King. |
| Entrega (2) | Anselmo | Su contramaestre está enterrado en una cripta, en las ruinas de lo alto de la isla. Dicen que se llevó a la tumba algo de su capitán. | His boatswain lies in a crypt, up in the ruins at the top of the island. They say he took something of his captain's to the grave. |
| Entrega (3) | Anselmo | Yo lo busqué de joven. Me costó un ojo. Ahora la buscan los Sabuesos de la Brea, en la selva. Y ellos tienen la llave. | I went looking when I was young. Cost me an eye. Now the Tar Hounds are after it, out in the jungle. And they've got the key. |

### Misión 3 (opcional) · Sabuesos sin correa / Hounds off the Leash

Objetivo — ES: "Mata Sabuesos de la Brea en la selva: {0}/10" / EN: "Kill Tar Hounds in the jungle: {0}/10"

| Momento | Quién | Español | English |
| --- | --- | --- | --- |
| Entrada | Remedios | ¿Vas a la selva? Esos Sabuesos me deben tres barriles y una disculpa. Las disculpas no las quiero. Bájales los humos. | Heading into the jungle? Those Hounds owe me three barrels and an apology. Keep the apology. Knock them down a peg. |
| Entrada (2) | Remedios | Cuidado. Esos no esperan a que les busques. Te ven y te saltan encima. | Careful. Those ones won't wait for you. They see you, they jump you. |
| En curso | Remedios | Todavía oigo a los Sabuesos cantar en la selva. Mal asunto. | I can still hear the Hounds singing in the jungle. Bad sign. |
| Entrega | Remedios | ¡Ja! Esta noche no cantan. Toma, te lo has ganado. | Ha! No singing tonight. Here, you've earned it. |

### Misión 4 · La llave de coral negro / The Black Coral Key

Objetivo — ES: "Quita a los Sabuesos la Llave de coral negro y llévasela a Anselmo." / EN: "Take the Black Coral Key from the Tar Hounds and bring it to Anselm."

| Momento | Quién | Español | English |
| --- | --- | --- | --- |
| Entrada | Anselmo | La cripta solo se abre con una llave de coral negro. Los Sabuesos la sacaron del fondo hace una luna. La guardan en su campamento. | The crypt only opens with a black coral key. The Hounds dragged it up from the deep a moon ago. They keep it in their camp. |
| Entrada (2) | Anselmo | Ve a la selva y quítasela. Con educación o sin ella. | Go into the jungle and take it. Politely or otherwise. |
| En curso | Anselmo | Sin llave no hay cripta, grumete. Y sin cripta, no hay historia. | No key, no crypt, deckhand. And no crypt, no story. |
| Al conseguir la llave (aviso) | — | Tienes la Llave de coral negro. Llévasela a Anselmo. | You have the Black Coral Key. Bring it to Anselm. |
| Entrega | Anselmo | Coral negro... Igual que la recordaba. Quédatela tú. Ya no tengo piernas para esas escaleras. | Black coral... just as I remember it. You keep it. My legs are done with those stairs. |

### Misión 5 · La Cripta del Contramaestre / The Boatswain's Crypt

Objetivos (en orden):
1. ES: "Llega a la entrada de la cripta, en las ruinas." / EN: "Reach the crypt entrance in the ruins."
2. ES: "Entra en La Cripta del Contramaestre (nivel 10)." / EN: "Enter The Boatswain's Crypt (level 10)."
3. ES: "Derrota a Varga el Sin Aliento." / EN: "Defeat Varga the Breathless."

| Momento | Quién | Español | English |
| --- | --- | --- | --- |
| Entrada | Anselmo | Escúchame bien. Allí abajo no hay vivos. El contramaestre sigue de guardia, y no sabe que su capitán se hundió hace siglos. | Listen well. There's nobody alive down there. The boatswain's still on watch, and he doesn't know his captain sank centuries ago. |
| Entrada (2) | Anselmo | Sube a las ruinas cuando estés curtido. No antes. La cripta no perdona a los novatos. | Climb to the ruins once you're seasoned. Not before. The crypt doesn't forgive greenhorns. |
| En curso | Anselmo | ¿Sigues aquí? La cripta no se va a abrir sola. | Still here? The crypt won't open itself. |
| Jefe, al empezar | Varga | ¿Quién pisa la cubierta del Rey? ¡A tu puesto o al agua! | Who walks the King's deck? Take your post or take the plank! |
| Jefe, fase 2 | Varga | ¡Remeros! ¡A los remos! ¡Que nadie abandone el barco! | Oarsmen! To your oars! Nobody leaves this ship! |
| Jefe, derrotado | Varga | El capitán... me dijo... que guardara... | The captain... told me... to keep... |
| Completada (aviso) | — | Has derrotado a Varga el Sin Aliento. | You have defeated Varga the Breathless. |

Avisos de la mecánica del jefe (si el HUD muestra texto del aviso del golpe fuerte):
- ES: "¡Varga levanta el ancla! ¡Apártate!" / EN: "Varga raises his anchor! Get clear!"
- Fase 2: ES: "¡Varga golpea a su alrededor! ¡Aléjate!" / EN: "Varga strikes all around him! Back off!"

Hablar del arma del jefe ("ancla") es una propuesta de aspecto; si el modelo CC0 no la tiene, se cambia a "arma" **[P7]**.

---

## 3. Aviso antes de comer la fruta

Ventana que sale al conseguir la fruta (diseño §9: se come al conseguirla, tras el aviso).

| Elemento | Español | English |
| --- | --- | --- |
| Título | Fruta Ascua | Ember Fruit |
| Texto | Junto al contramaestre hay un cofre. Dentro, una fruta retorcida, caliente al tacto. Una fruta del diablo. | Beside the boatswain lies a chest. Inside, a twisted fruit, warm to the touch. A devil fruit. |
| Aviso | Si te la comes, el mar será tu enemigo: en agua profunda no podrás nadar y te hundirás. Si no sales a tiempo, te ahogarás. Mientras estés mojado, aunque sea en la orilla, perderás su poder. | If you eat it, the sea becomes your enemy: in deep water you can't swim and you'll sink. If you don't get out in time, you'll drown. While you're wet, even in the shallows, you lose its power. |
| Lo que da | Ganas: Ascua arrojada (bola de fuego) y Sangre de ascua (un poco más de daño). | You gain: Hurled Ember (fireball) and Ember Blood (a little more damage). |
| Botón | Comer la fruta | Eat the fruit |

Solo un botón: el diseño dice que se come siempre y que nunca queda en la bolsa **[P8]**.

Tras comerla:
- ES: "Has comido la Fruta Ascua. Nueva habilidad: Ascua arrojada." / EN: "You ate the Ember Fruit. New ability: Hurled Ember."

Avisos del agua con fruta:
- `water.wet` — ES: "Mojado: has perdido el poder de tu fruta" / EN: "Wet: your fruit's power is gone"
- `water.dry` — ES: "Seco: tu fruta vuelve a arder" / EN: "Dry: your fruit burns again"
- `water.sinking` — ES: "¡Te hundes! ¡Sal del agua!" / EN: "You're sinking! Get out of the water!"
- `water.drowned` — ES: "Te has ahogado" / EN: "You drowned"
- `error.wet_no_power` — ES: "Estás mojado: tu fruta no responde" / EN: "You're wet: your fruit won't answer"

---

## 4. Cierre "Continuará…" y primer indicio de la carta

Pantalla breve tras comer la fruta; luego se sigue jugando libre en la isla.

Primer indicio propuesto: en el fondo del cofre, grabado en la madera, hay un trozo de la costa dibujado con una cruz y una frase del Rey Ahogado. Es solo texto: no es un objeto ni un fragmento de la carta del GDD **[P9]**.

| Elemento | Español | English |
| --- | --- | --- |
| Texto 1 | En el fondo del cofre, alguien grabó un trozo de costa que no reconoces. Y una cruz. | At the bottom of the chest, someone carved a stretch of coastline you don't recognise. And a cross. |
| Texto 2 | Debajo, unas palabras a punta de cuchillo: | Beneath it, words scratched with a knife: |
| Cita | "No dibujé mi carta en papel. La repartí entre los que me fueron leales. Que el mar se la cobre al que la junte." | "I never drew my chart on paper. I shared it among those who stayed loyal. Let the sea collect from whoever puts it together." |
| Firma | — El Rey Ahogado | — The Drowned King |
| Texto 3 | Varga fue el primero. No será el último. | Varga was the first. He won't be the last. |
| Título | Continuará… | To be continued… |
| Botón | Seguir explorando | Keep exploring |

---

## 5. Textos de interfaz nuevos

Claves en el estilo de `es.json`/`en.json` actuales. Valores con `{0}` los rellena el juego.

### 5.1 Inicio y personaje

| Clave | Español | English |
| --- | --- | --- |
| `name.title` | ¿Cómo te llamas, grumete? | What's your name, deckhand? |
| `name.placeholder` | Nombre del pirata | Pirate name |
| `name.confirm` | Zarpar | Set sail |
| `name.error.empty` | Escribe un nombre | Enter a name |
| `name.error.invalid` | Ese nombre no vale | That name won't do |
| `menu.continue` | Continuar | Continue |
| `menu.delete_character` | Borrar personaje | Delete character |
| `menu.delete_character.confirm` | ¿Borrar a {0} y empezar de cero? Perderás todo: nivel, equipo, misiones y fruta. No se puede deshacer. | Delete {0} and start over? You'll lose everything: level, gear, quests and fruit. This can't be undone. |
| `menu.delete_character.yes` | Borrar | Delete |
| `common.cancel` | Cancelar | Cancel |
| `common.accept` | Aceptar | Accept |

Reglas del nombre (largo, caracteres permitidos) no están en el diseño **[P10]**.

### 5.2 Muerte, cadáver y reaparición

| Clave | Español | English |
| --- | --- | --- |
| `death.title` | Has muerto | You died |
| `death.body` | Todo lo que llevabas se ha quedado en tu cadáver. Tienes 30 minutos para recuperarlo. | Everything you carried stayed on your corpse. You have 30 minutes to get it back. |
| `death.respawn` | Reaparecer en {0} | Respawn at {0} |
| `respawn.port` | el puerto | the port |
| `respawn.jungle` | el centro de la isla | the island's heart |
| `respawn.ruins` | la entrada de la cripta | the crypt entrance |
| `corpse.marker` | Tu cadáver · {0} m | Your corpse · {0} m |
| `corpse.time_left` | Desaparece en {0} | Vanishes in {0} |
| `corpse.recovered` | Has recuperado tus pertenencias | You recovered your belongings |
| `corpse.partial` | Bolsa llena: parte del botín sigue en tu cadáver | Bag full: some loot is still on your corpse |
| `corpse.expired` | Uno de tus cadáveres se ha perdido para siempre | One of your corpses is gone for good |
| `corpse.washed_ashore` | El mar ha dejado tu cadáver en la orilla | The sea left your corpse on the shore |

Etiquetas de puntos de reaparición: ES "Puerto", "Centro de la isla", "Entrada de la cripta" / EN "Port", "Island heart", "Crypt entrance" (claves `place.port`, `place.island_heart`, `place.crypt_entrance`).

### 5.3 Bolsa, equipo y botín

| Clave | Español | English |
| --- | --- | --- |
| `bag.title` | Bolsa | Bag |
| `equipment.title` | Equipo | Gear |
| `slot.weapon` | Arma | Weapon |
| `slot.head` | Cabeza | Head |
| `slot.torso` | Torso | Torso |
| `slot.legs` | Piernas | Legs |
| `slot.castaway` | Equipo de náufrago | Castaway gear |
| `doubloons` | Doblones | Doubloons |
| `doubloons.gained` | +{0} doblones | +{0} doubloons |
| `loot.title` | Botín | Loot |
| `loot.take` | Coger | Take |
| `loot.take_all` | Cogerlo todo | Take all |
| `error.bag_full` | Tu bolsa está llena | Your bag is full |
| `bag.destroy` | Destruir | Destroy |
| `bag.destroy.confirm` | ¿Destruir {0}? Se perderá para siempre. | Destroy {0}? It will be lost forever. |
| `error.cannot_destroy_quest_item` | No puedes destruir un objeto de misión | You can't destroy a quest item |
| `error.level_too_low_item` | Necesitas nivel {0} para equiparte esto | You need level {0} to equip this |
| `item.required_level` | Nivel requerido: {0} | Requires level {0} |

`error.cannot_destroy_quest_item` supone que la llave no se puede destruir; el diseño no lo dice **[P11]**.

### 5.4 Cripta

| Clave | Español | English |
| --- | --- | --- |
| `crypt.enter` | Entrar en La Cripta del Contramaestre | Enter The Boatswain's Crypt |
| `error.crypt_needs_key` | Necesitas la Llave de coral negro | You need the Black Coral Key |
| `error.crypt_level_too_low` | Necesitas nivel {0} para entrar | You need level {0} to enter |
| `error.crypt_locked_week` | Ya has completado la cripta esta semana. Vuelve a abrirse el {0}. | You've already cleared the crypt this week. It reopens on {0}. |
| `crypt.room_cleared` | Sala despejada: la puerta se abre | Room cleared: the door opens |

### 5.5 Combate, progreso y misiones

| Clave | Español | English |
| --- | --- | --- |
| `error.moving_cast` | No puedes lanzar eso mientras te mueves | You can't cast that while moving |
| `error.global_cooldown` | Aún no puedes actuar | You can't act yet |
| `level.up` | ¡Nivel {0}! | Level {0}! |
| `level.ability_unlocked` | Nueva habilidad: {0} | New ability: {0} |
| `level.max` | Nivel máximo | Max level |
| `xp.gained` | +{0} de experiencia | +{0} experience |
| `quest.log.title` | Misiones | Quests |
| `quest.accept` | Aceptar misión | Accept quest |
| `quest.complete` | Completar misión | Complete quest |
| `quest.accepted` | Misión aceptada: {0} | Quest accepted: {0} |
| `quest.completed` | Misión completada: {0} | Quest completed: {0} |
| `quest.optional` | Opcional | Optional |
| `quest.chain` | La Carta del Rey Ahogado | The Drowned King's Chart |
| `dialogue.continue` | Seguir | Continue |
| `dialogue.goodbye` | Adiós | Farewell |
| `zone.safe` | Zona segura | Safe zone |
| `zone.port` | Puerto de Isla Alquitrán | Tar Isle Port |
| `zone.beach` | La playa | The Beach |
| `zone.jungle` | La selva | The Jungle |
| `zone.ruins` | Las ruinas | The Ruins |
| `zone.crypt` | La Cripta del Contramaestre | The Boatswain's Crypt |

`error.global_cooldown` puede sobrar si la recarga global se muestra solo en los iconos; lo decide quien haga el HUD.

---

## 6. Preguntas para Nacho

- **[P1]** ¿El Rey Ahogado tiene nombre propio? En esta propuesta solo se le llama "el Rey Ahogado".
- **[P2]** ¿Cómo luchan los 2 enemigos de la cripta (cuerpo a cuerpo, a distancia)? Los nombres dependen de eso.
- **[P3]** "Ropa sin valor" del náufrago: ¿la reparto en torso y piernas (2 piezas, cabeza vacía) o es otra cosa?
- **[P4]** ¿Cómo se consigue la llave? El diseño solo tiene tres enemigos en la isla, sin cabecilla ni cofre. Propongo: la suelta un Sabueso del campamento mientras la misión 4 está activa. ¿Vale, o prefieres otra forma (cofre en el campamento, cabecilla)? Cualquiera de las dos últimas es mecánica o enemigo nuevo.
- **[P5]** Al terminar la misión 5, ¿hay que volver a hablar con Anselmo (con un diálogo de despedida tras el "Continuará…") o se completa sola al derrotar al jefe, como propongo?
- **[P6]** ¿Qué enemigos hay en las ruinas (niveles 8-10)? El diseño pone ruinas 8-10 pero solo da enemigos a la playa y la selva. ¿Son Sabuesos de nivel más alto? Si lo son, ¿quieres una misión allí o basta con matar sin misión?
- **[P7]** ¿Varga lleva un ancla como arma? Solo afecta al texto del aviso del golpe fuerte.
- **[P8]** El aviso de la fruta, ¿solo informa (un botón "Comer la fruta") o el jugador puede decir que no? Si dice que no, ¿qué pasa con la fruta?
- **[P9]** El primer indicio de la carta: ¿te vale que sea solo texto (un grabado en el cofre) o quieres que sea un objeto que se guarda? La frase "la repartí entre los que me fueron leales" fija algo de historia para los siguientes arcos (cada mazmorra de historia guarda un trozo de la pista); confirmar que encaja con lo que tienes pensado.
- **[P10]** Reglas del nombre del pirata: largo mínimo y máximo, caracteres permitidos.
- **[P11]** ¿Se puede destruir la llave de las ruinas desde la bolsa? Propongo que no.

## Aprobación (01/12/2026)

**Nacho aprueba esta propuesta** (misiones, diálogos y nombres), con estas respuestas:

- P1. El Rey Ahogado no tiene nombre propio por ahora. [Nacho]
- P2. Enemigos de la cripta: marineros no-muertos de la tripulación del contramaestre, uno cuerpo a cuerpo y otro que arroja garfios a distancia; los esbirros del jefe son los de cuerpo a cuerpo. Narrativa ajusta sus nombres a esto. [Nacho]
- P3. Ropa de náufrago: torso y piernas; cabeza vacía. [Nacho]
- P4. La llave la suelta un Sabueso del campamento mientras la misión 4 está activa. [Nacho]
- P5. La misión 5 se completa sola al derrotar al jefe. [técnico]
- P6. En las ruinas hay Sabuesos de espada y de pistola de nivel 8-10 guardando la cripta; no hace falta misión allí. [Nacho]
- P7. El arma de Varga la decide narrativa al ajustar el texto del aviso. [técnico]
- P8. Un solo botón, "Comer la fruta": la fruta se come al conseguirla (decisión del diseño). [Nacho, diseño §9]
- P9. El primer indicio es un objeto de misión legible desde la bolsa, imperdible, con la frase propuesta ("la carta repartida entre los leales"). [Nacho]
- P10. Nombre del pirata: de 3 a 16 caracteres, letras (con tildes y ñ), espacios y guion. [técnico]
- P11. La llave no se puede destruir (objeto de misión). [Nacho, diseño §5]
