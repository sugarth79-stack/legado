# Subproyecto 3 · Fase 1: textos que faltan (propuesta)

Propuesta del agente `narrativa` para que Nacho la apruebe **antes de implementarla**. Nada de esto entra en `es.json`/`en.json` hasta su aprobación (tarea 10 del plan de la fase 1).

Referencias: narrativa aprobada `docs/superpowers/specs/2026-12-01-narrativa-subproyecto-3.md`, tabla de números `docs/superpowers/specs/2026-12-01-numeros-subproyecto-3.md` (§4) y plan `docs/superpowers/plans/2026-12-01-fase1-personaje-supervivencia.md`.

Criterios:
- Mundo original: ningún nombre ni término de One Piece.
- Estilo de claves como el de `es.json` y la narrativa aprobada. Los nombres de equipo usan `item.<id>.name`, con los ids de `items.json` (`weapon_01` … `legs_10`), como pide el plan.
- No se añaden mecánicas ni cifras nuevas. Los números que aparecen vienen de la tabla aprobada.
- Total: **45 entradas** (40 nombres de equipo, 1 aviso y 4 etiquetas).

---

## 1. Nombres de las 40 piezas de equipo (niveles 1-10)

Patrón: **pieza + "de" + material del nivel**. El material sube de calidad con el nivel y es el mismo para las cuatro piezas de ese nivel.

| Hueco | Pieza es | Pieza en |
| --- | --- | --- |
| Arma | Sable | Cutlass |
| Cabeza | Casco | Helm |
| Torso | Jubón | Jerkin |
| Piernas | Grebas | Greaves |

Las piezas de náufrago (narrativa §1.6) no cambian: "Sable oxidado", "Camisa de náufrago" y "Calzones de náufrago". Por eso las piernas usan "Grebas" y no "Calzones".

### 1.1 Material por nivel

| Nivel | Material es | Material en |
| --- | --- | --- |
| 1 | madera | Wooden |
| 2 | latón | Brass |
| 3 | bronce | Bronze |
| 4 | hierro | Iron |
| 5 | acero | Steel |
| 6 | plata | Silver |
| 7 | coral | Coral |
| 8 | obsidiana | Obsidian |
| 9 | marfil | Ivory |
| 10 | oro | Gold |

En inglés el material va delante ("Brass Cutlass"); en español, detrás con "de" ("Sable de latón").

### 1.2 Lista completa

| Clave | Español | English |
| --- | --- | --- |
| `item.weapon_01.name` | Sable de madera | Wooden Cutlass |
| `item.weapon_02.name` | Sable de latón | Brass Cutlass |
| `item.weapon_03.name` | Sable de bronce | Bronze Cutlass |
| `item.weapon_04.name` | Sable de hierro | Iron Cutlass |
| `item.weapon_05.name` | Sable de acero | Steel Cutlass |
| `item.weapon_06.name` | Sable de plata | Silver Cutlass |
| `item.weapon_07.name` | Sable de coral | Coral Cutlass |
| `item.weapon_08.name` | Sable de obsidiana | Obsidian Cutlass |
| `item.weapon_09.name` | Sable de marfil | Ivory Cutlass |
| `item.weapon_10.name` | Sable de oro | Gold Cutlass |
| `item.head_01.name` | Casco de madera | Wooden Helm |
| `item.head_02.name` | Casco de latón | Brass Helm |
| `item.head_03.name` | Casco de bronce | Bronze Helm |
| `item.head_04.name` | Casco de hierro | Iron Helm |
| `item.head_05.name` | Casco de acero | Steel Helm |
| `item.head_06.name` | Casco de plata | Silver Helm |
| `item.head_07.name` | Casco de coral | Coral Helm |
| `item.head_08.name` | Casco de obsidiana | Obsidian Helm |
| `item.head_09.name` | Casco de marfil | Ivory Helm |
| `item.head_10.name` | Casco de oro | Gold Helm |
| `item.torso_01.name` | Jubón de madera | Wooden Jerkin |
| `item.torso_02.name` | Jubón de latón | Brass Jerkin |
| `item.torso_03.name` | Jubón de bronce | Bronze Jerkin |
| `item.torso_04.name` | Jubón de hierro | Iron Jerkin |
| `item.torso_05.name` | Jubón de acero | Steel Jerkin |
| `item.torso_06.name` | Jubón de plata | Silver Jerkin |
| `item.torso_07.name` | Jubón de coral | Coral Jerkin |
| `item.torso_08.name` | Jubón de obsidiana | Obsidian Jerkin |
| `item.torso_09.name` | Jubón de marfil | Ivory Jerkin |
| `item.torso_10.name` | Jubón de oro | Gold Jerkin |
| `item.legs_01.name` | Grebas de madera | Wooden Greaves |
| `item.legs_02.name` | Grebas de latón | Brass Greaves |
| `item.legs_03.name` | Grebas de bronce | Bronze Greaves |
| `item.legs_04.name` | Grebas de hierro | Iron Greaves |
| `item.legs_05.name` | Grebas de acero | Steel Greaves |
| `item.legs_06.name` | Grebas de plata | Silver Greaves |
| `item.legs_07.name` | Grebas de coral | Coral Greaves |
| `item.legs_08.name` | Grebas de obsidiana | Obsidian Greaves |
| `item.legs_09.name` | Grebas de marfil | Ivory Greaves |
| `item.legs_10.name` | Grebas de oro | Gold Greaves |

---

## 2. Aviso de "demasiado cerca" (Embestida)

Se muestra cuando se lanza la Embestida con el objetivo a menos de 5 m (borde a borde, tabla de números §3). Es la clave que usa `MessageKeys.ForRejection(TooClose)`. Va en paralelo a `error.out_of_range` ("Estás demasiado lejos").

| Clave | Español | English |
| --- | --- | --- |
| `error.too_close` | Estás demasiado cerca | You're too close |

El texto no lleva la cifra de 5 m a propósito: si la tabla de números cambia, el aviso sigue siendo correcto.

---

## 3. Etiquetas

El plan no usa ninguna abreviatura (el marco del jugador y el detalle del objeto escriben la etiqueta entera), así que no se proponen.

| Clave | Español | English |
| --- | --- | --- |
| `label.power` | Poder | Power |
| `label.health` | Vida | Health |
| `label.level` | Nivel | Level |
| `label.experience` | Experiencia | Experience |

---

## 4. Otras claves del plan que no estaban en `es.json` ni en la narrativa

Ninguna. Se han revisado las tareas 10 y 13 del plan: todas las demás claves de texto están ya en `es.json` o en la narrativa aprobada (§1.5, §1.6 y §5).

## 5. Pregunta para Nacho

- **[P1]** `ItemData` tiene también una clave de descripción (`item.<id>.description`), y las 3 piezas de náufrago la tienen. El plan no pide descripción para las 40 piezas de nivel 1-10, así que no las escribo. ¿Quieres descripciones para esas piezas, o basta con el nombre, la estadística y el nivel requerido que muestra el detalle del objeto?

## Aprobación (01/12/2026)

**Nacho aprueba estos 45 textos tal cual.** Sin descripciones de las piezas por ahora.
