# Tabla de números · Subproyecto 3 (primera versión jugable, un jugador)

> **PROPUESTA, pendiente de Nacho.** Todos los valores son **provisionales** y se revisarán tras jugar. No se programa nada hasta que Nacho apruebe esta tabla.

Referencias: diseño aprobado `docs/superpowers/specs/2026-12-01-primera-version-jugable-design.md` (§3-9, 11 y 13), GDD `docs/superpowers/specs/2026-11-26-legado-design.md`, decisiones del 30/11 (`docs/client/README.md` §8) y reglas existentes de `src/Legado.Core` (`AbilityDefinition`, `Health`, `DungeonRules`, `WeeklyLockout`).

Objetivo: **30-45 minutos** del nivel 1 al 10 con un Humano Espadachín de daño en solitario: playa (1-3), selva (4-7), ruinas (8-10) y cripta a nivel 10 (10-15 minutos).

Convenciones: distancias en metros; tiempos en segundos; el **alcance se mide en 3D de borde a borde** (decisión 3 del 30/11), así que cada criatura tiene un radio. Los daños y la vida son enteros: se redondea al entero más cercano (mitades hacia arriba), con un mínimo de 1 de daño.

---

## 0. Fórmulas base (de ellas salen casi todas las tablas)

| Concepto | Fórmula | Nivel 1 | Nivel 5 | Nivel 10 |
| --- | --- | --- | --- | --- |
| Vida base del jugador | 100 + 20 × (nivel − 1) | 100 | 180 | 280 |
| Poder base del jugador | 10 + 2 × (nivel − 1) | 10 | 18 | 28 |
| Daño de una habilidad | coeficiente × Poder × (1 + bonificación de fruta) | | | |
| Vida de enemigo normal de nivel N | 60 + 30 × N | 90 | 210 | 360 |
| Daño por golpe de enemigo normal de nivel N | 5 + 2,5 × N, redondeado hacia abajo | 7 | 17 | 30 |
| Experiencia de un enemigo de nivel N | 40 + 10 × N | 50 | 90 | 140 |
| Doblones de un enemigo de nivel N | aleatorio entre N y 2 × N | 1-2 | 5-10 | 10-20 |

**Poder** = poder base + poder del arma. Es la única estadística de ataque; la armadura solo da vida. Sin críticos, fallos ni esquivas: menos reglas nuevas y combates previsibles.

*Justificación:* un enemigo de su nivel cae en unos **6 golpes (≈ 7,5-9 s)** y le quita al jugador un **20-30 % de la vida**; con esto se puede encadenar 3-4 combates y la regeneración cubre el resto sin pararse.

---

## 1. Curva de experiencia y tiempo de partida

### 1.1 Experiencia por nivel

| Nivel | Para subir al siguiente | Acumulada al llegar | Zona prevista |
| --- | --- | --- | --- |
| 1 | 200 | 0 | Playa |
| 2 | 300 | 200 | Playa |
| 3 | 400 | 500 | Playa |
| 4 | 500 | 900 | Selva |
| 5 | 600 | 1.400 | Selva |
| 6 | 700 | 2.000 | Selva |
| 7 | 800 | 2.700 | Selva |
| 8 | 900 | 3.500 | Ruinas |
| 9 | 1.000 | 4.400 | Ruinas |
| 10 | — (máximo; la experiencia sobrante se descarta) | 5.400 | Cripta |

Fórmula: para subir del nivel L hacen falta 100 × (L + 1). Sin modificador por diferencia de nivel con el enemigo (ver pregunta 6).

*Justificación:* curva lineal y suave; cada nivel cuesta 5-8 enemigos, lo bastante para notar el equipo nuevo sin que la subida se haga larga.

### 1.2 De dónde sale la experiencia

| Fuente | Experiencia | Peso |
| --- | --- | --- |
| Misiones 1-5 (§9) | 1.350 | 25 % |
| Enemigos (≈ 43) | ≈ 4.050 | 75 % |
| **Total** | **5.400** | |

| Zona | Niveles que se suben | Experiencia necesaria | De misiones | De enemigos | Enemigos (nivel y exp.) | Enemigos a matar |
| --- | --- | --- | --- | --- | --- | --- |
| Playa | 1 → 4 | 900 | 300 (M1, M2) | 600 | Bestia 1-3 (50-70) | ≈ 11 |
| Selva | 4 → 8 | 2.600 | 650 (M3, M4) | 1.950 | Piratas 4-7 (80-110) | ≈ 20 |
| Ruinas | 8 → 10 | 1.900 | 400 (M5) | 1.500 | Piratas 8-10 (120-140) | ≈ 12 |
| **Total** | | **5.400** | **1.350** | **4.050** | | **≈ 43** |

### 1.3 Demostración de los 30-45 minutos

Ciclo por enemigo = combate (7,5-9 s) + botín (≈ 3 s) + andar al siguiente, 40-60 m (≈ 8-10 s) + regeneración ocasional (≈ 3 s de media) ≈ **25 s**.

Viajes entre zonas (ruta de referencia, a 6 m/s): puerto → playa → puerto → selva → puerto → ruinas ≈ 300 + 300 + 700 + 700 + 500 ≈ **2.500 m ≈ 7 min**. Cada vuelta extra al puerto desde la selva añade unos 4 minutos, así que **la estructura de misiones de `narrativa` debería pedir como mucho 2 vueltas al puerto** (nota de proceso, no decisión de diseño).

| Concepto | Rápido | Referencia | Lento |
| --- | --- | --- | --- |
| Ciclo por enemigo | 20 s | 25 s | 28 s |
| 43 enemigos | 14,3 min | 17,9 min | 20,1 min |
| Viajes entre zonas | 1.900 m · 5,3 min | 2.500 m · 6,9 min | 2.500 m · 6,9 min |
| Diálogos, misiones, bolsa y equipo | 2 min | 3 min | 4 min |
| Muertes en la isla (reaparecer y recuperar el cadáver) | 0 | 0 | 1 · 2 min |
| **Isla** | **21,6 min** | **27,8 min** | **33 min** |
| Cripta (§1.4) | 10 min | 10,5 min | 12 min |
| **Total** | **≈ 32 min** | **≈ 38 min** | **≈ 45 min** |

### 1.4 Tiempo de la cripta

| Concepto | Tiempo |
| --- | --- |
| 15 enemigos en ≈ 8 grupos × 40 s (combate 12-13 s, regeneración ≈ 13 s, andar y botín ≈ 15 s) | 5,3 min |
| Recorrido ≈ 250 m | 0,7 min |
| Jefe (≈ 75 s) y recuperarse antes de él | 1,5 min |
| Entrada, diálogo, aviso de la fruta, comerla y cierre "Continuará…" | 1,5 min |
| Botín y equipo | 1,5 min |
| **Sin morir** | **≈ 10,5 min** |
| Con una muerte ante el jefe (reaparecer en la entrada, volver, repetir el jefe) | + 3 min ≈ 13,5 min |

---

## 2. Estadísticas del personaje

### 2.1 Por nivel

"Referencia" = con las 4 piezas de equipo de nivel (L − 1) (en el nivel 1, el de náufrago). Es lo que se usa para afinar a los enemigos.

| Nivel | Vida base | Poder base | Vida de referencia | Poder de referencia |
| --- | --- | --- | --- | --- |
| 1 | 100 | 10 | 111 | 12 |
| 2 | 120 | 12 | 135 | 14 |
| 3 | 140 | 14 | 170 | 18 |
| 4 | 160 | 16 | 205 | 22 |
| 5 | 180 | 18 | 240 | 26 |
| 6 | 200 | 20 | 275 | 30 |
| 7 | 220 | 22 | 310 | 34 |
| 8 | 240 | 24 | 345 | 38 |
| 9 | 260 | 26 | 380 | 42 |
| 10 | 280 | 28 | 415 | 46 (50,6 con la fruta) |

Al subir de nivel, la vida actual sube lo mismo que la máxima. Al reaparecer tras morir, con la vida llena.

### 2.2 Regeneración, movimiento y tamaño

| Valor | Propuesta | Nota |
| --- | --- | --- |
| Fuera de combate | 5 s sin recibir ni causar daño | |
| Regeneración fuera de combate | 5 % de la vida máxima por segundo, gradual | Del 60 % al 100 % en 8 s. La regla actual `Health` regenera **de golpe** tras una espera (pensada para el muñeco y vale para los enemigos); el jugador necesita la variante gradual (pregunta 7) |
| Regeneración en combate | 0 | |
| Velocidad adelante | 6 m/s | Fijada |
| Velocidad atrás | 3 m/s | Fijada (decisión 1 del 30/11) |
| Velocidad lateral (Q/E, A/D con botón derecho) | 6 m/s | Como ahora |
| Giro con teclado | 180 °/s | Fijado |
| Nado sin fruta | 4 m/s | |
| Radio del personaje (para el alcance borde a borde) | 0,5 m | |
| Espera antes de poder reaparecer tras morir | 3 s | |

*Justificación:* la regeneración rápida evita parar a esperar (el diseño quiere una partida corta) y la espera de 5 s impide regenerar a mitad de un combate.

---

## 3. Habilidades del Espadachín

**Recarga global 1,5 s** (fijada): la **disparan y la respetan las 6 habilidades** (las 5 del Espadachín y la bola de fuego). Empieza al comenzar la habilidad. La recarga propia empieza cuando el efecto se aplica; si un lanzamiento se interrumpe, no hay recarga propia.

| Nivel | Habilidad | Tipo | Alcance | Lanzamiento | Recarga propia | Daño o efecto | Se interrumpe al moverse |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Ataque básico | Cuerpo a cuerpo, objetivo | 2,5 m | Instantáneo | 0 s (solo la global) | 1,0 × Poder | No |
| 1 | Tajo fuerte | Cuerpo a cuerpo, objetivo | 2,5 m | Instantáneo | 6 s | 2,5 × Poder | No |
| 3 | Carga | Desplazamiento al objetivo | 5-25 m | Instantáneo | 15 s | Te lleva hasta 1 m del borde del objetivo a 30 m/s (≤ 0,8 s); al llegar, 1,0 × Poder | No |
| 6 | Golpe en área | Alrededor del jugador, sin objetivo | Radio 6 m | Instantáneo | 10 s | 1,5 × Poder a cada enemigo, máximo 5 objetivos (los más cercanos) | No |
| 9 | Defensa breve | Sobre uno mismo | — | Instantáneo | 30 s | −50 % de daño recibido durante 6 s | No |

Ejemplo en nivel 10 con fruta (Poder 50,6): básico 51, tajo 127, carga 51, área 76 por enemigo.

*Justificación:* todo el Espadachín es instantáneo, así que nunca choca con la decisión 5 del 30/11 (lanzar en movimiento); la carga resuelve al pirata con pistola, el área llega justo para los grupos de la selva alta y la defensa para la cripta y el jefe.

---

## 4. Equipo

### 4.1 Estadísticas por hueco y nivel de objeto

Nivel mínimo para ponérselo = **nivel del objeto**. Una sola calidad por nivel (sin rarezas de equipo).

| Nivel de objeto | Arma (Poder) | Cabeza (Vida) | Torso (Vida) | Piernas (Vida) |
| --- | --- | --- | --- | --- |
| Fórmula | 2 × N | 4 × N | 6 × N | 5 × N |
| 1 | 2 | 4 | 6 | 5 |
| 2 | 4 | 8 | 12 | 10 |
| 3 | 6 | 12 | 18 | 15 |
| 4 | 8 | 16 | 24 | 20 |
| 5 | 10 | 20 | 30 | 25 |
| 6 | 12 | 24 | 36 | 30 |
| 7 | 14 | 28 | 42 | 35 |
| 8 | 16 | 32 | 48 | 40 |
| 9 | 18 | 36 | 54 | 45 |
| 10 | 20 | 40 | 60 | 50 |

### 4.2 Equipo de náufrago

| Pieza | Hueco | Estadística | Nivel mínimo |
| --- | --- | --- | --- |
| Espada oxidada | Arma | Poder 2 | 1 |
| Ropa de náufrago (parte de arriba) | Torso | Vida 6 | 1 |
| Ropa de náufrago (parte de abajo) | Piernas | Vida 5 | 1 |

Equivale a equipo de nivel 1 (sin cabeza; pregunta 2). Con él en el nivel 10 se tiene un 39 % menos de Poder que con equipo de nivel 9: se puede seguir jugando tras perderlo todo, pero conviene recuperar el cadáver.

*Justificación:* el arma marca el daño y la armadura la vida, de forma que cada pieza nueva se note; el equipo de misión (§9) garantiza un mínimo sin depender de la suerte del botín.

---

## 5. Enemigos

### 5.1 Comportamiento común

| Valor | Propuesta |
| --- | --- |
| Radio de detección (piratas y cripta atacan al verte) | 12 m, con línea de visión |
| Bestia de playa | No detecta: solo ataca si se la ataca |
| Dejan de perseguir | Cuando se alejan **40 m de su punto de origen** (ver pregunta 3) |
| Velocidad persiguiendo | 6 m/s |
| Velocidad al volver | 8 m/s |
| Curación al volver | **100 %** al llegar a su punto de origen (regla `Health` actual) |
| Puerto (zona segura) | Su borde también corta la persecución |
| Reaparición en la isla | 180 s tras morir (ver pregunta 11) |
| Reaparición en la cripta | No reaparecen (ver pregunta 5) |
| Alcance cuerpo a cuerpo | 2,5 m |

### 5.2 Tabla de enemigos

Vida y daño salen de las fórmulas del §0 con el multiplicador indicado.

| Enemigo | Dónde | Niveles | Radio | Vida | Daño por golpe | Ritmo | Alcance | Exp. | Doblones | Equipo (prob.) |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Bestia de playa | Playa | 1-3 | 0,7 m | ×1,0 | ×1,0 | 2,0 s | 2,5 m | 40 + 10N | N-2N | 8 % |
| Pirata rival con espada | Selva (4-7) y ruinas (8-10) | 4-10 | 0,5 m | ×1,0 | ×1,0 | 2,0 s | 2,5 m | 40 + 10N | N-2N | 15 % |
| Pirata rival con pistola | Selva (4-7) y ruinas (8-10) | 4-10 | 0,5 m | ×0,8 | ×1,0 | 2,5 s | 25 m | 40 + 10N | N-2N | 15 % |
| Cripta: guardián (cuerpo a cuerpo) | Cripta | 10 | 0,6 m | ×1,3 | ×1,0 | 2,5 s | 2,5 m | 140 (se descarta) | 10-20 | 20 % |
| Cripta: tirador (a distancia) | Cripta | 10 | 0,5 m | ×0,8 | ×0,8 | 2,5 s | 25 m | 140 (se descarta) | 10-20 | 20 % |
| Esbirro del jefe | Sala del jefe | 10 | 0,5 m | ×0,5 | ×0,5 | 2,0 s | 2,5 m | 0 | 0 | 0 % |

"Guardián" y "tirador" son nombres provisionales de función; los nombres reales los propone `narrativa`.

### 5.3 Valores resueltos por nivel

| Nivel | Vida ×1,0 | Vida ×0,8 | Vida ×1,3 | Daño ×1,0 | Exp. | Doblones |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 90 | — | — | 7 | 50 | 1-2 |
| 2 | 120 | — | — | 10 | 60 | 2-4 |
| 3 | 150 | — | — | 12 | 70 | 3-6 |
| 4 | 180 | 144 | — | 15 | 80 | 4-8 |
| 5 | 210 | 168 | — | 17 | 90 | 5-10 |
| 6 | 240 | 192 | — | 20 | 100 | 6-12 |
| 7 | 270 | 216 | — | 22 | 110 | 7-14 |
| 8 | 300 | 240 | — | 25 | 120 | 8-16 |
| 9 | 330 | 264 | — | 27 | 130 | 9-18 |
| 10 | 360 | 288 | 468 | 30 | 140 | 10-20 |

Tirador de cripta: daño 24. Esbirro: vida 180, daño 15.

### 5.4 Botín de equipo

Si sale equipo: **una pieza del nivel del enemigo**, hueco al azar con la misma probabilidad (25 % arma, 25 % cabeza, 25 % torso, 25 % piernas). Los doblones se recogen solos.

| Enemigo | Prob. de equipo | Por hueco | Piezas esperadas en la partida |
| --- | --- | --- | --- |
| Bestia de playa | 8 % | 2 % cada uno | ≈ 0,9 (11 muertes) |
| Piratas | 15 % | 3,75 % cada uno | ≈ 4,8 (32 muertes) |
| Cripta (guardián y tirador) | 20 % | 5 % cada uno | ≈ 3 (15 muertes) |
| Jefe | 100 % | 25 % cada uno | 1 |

### 5.5 Población por zona

| Zona | Enemigos vivos a la vez | Reparto |
| --- | --- | --- |
| Playa | 10 | 4 de nivel 1, 3 de nivel 2, 3 de nivel 3 |
| Selva | 14 (2 espada por cada pistola) | ≈ 3-4 de cada nivel 4-7 |
| Ruinas | 10 (2 espada por cada pistola) | ≈ 3-4 de cada nivel 8-10 (pregunta 1) |
| Cripta, sala 1 | 4 | 2 guardianes, 2 tiradores |
| Cripta, sala 2 | 5 | 3 guardianes, 2 tiradores |
| Cripta, sala 3 | 6 | 3 guardianes, 3 tiradores |

*Justificación:* con 180 s de reaparición y ≈ 25 s por muerte siempre hay enemigos al alcance sin que la zona se vacíe; en la cripta, grupos de 2 son el máximo que un Espadachín de nivel 10 aguanta sin morir (≈ 55 % de vida sin defensa, ≈ 40 % con ella).

---

## 6. Jefe (antiguo contramaestre; nombre pendiente de `narrativa`)

| Valor | Propuesta |
| --- | --- |
| Nivel | 10 |
| Radio | 1,2 m |
| Vida | 3.600 |
| Golpe normal | 10 de daño cada 2,5 s, alcance 2,5 m |
| Activación | Al entrar el jugador a 15 m |
| Reinicio | Si el jugador muere o se aleja 30 m del centro de la sala: vida completa y fase 1 (regla del diseño) |
| **Fase 1: golpe fuerte** | Cada 12 s. Aviso de **2,0 s** marcado en el suelo. Forma: **cono frontal de 90° y 5 m** (dirección fijada al empezar el aviso). Daño **100** |
| **Fase 2** (vida < 50 %) | Al entrar en ella, invoca **2 esbirros** una sola vez (§5.2) |
| Fase 2: golpe en área | Cada 15 s. Aviso de **2,5 s**. **Círculo de 8 m de radio** alrededor del jefe. Daño **100** |
| Experiencia | 500 (se descarta en nivel 10; queda en los datos para el futuro) |
| Doblones | 50 |
| Botín | **Fruta de fuego común 100 %** + **1 pieza de equipo de nivel 10 garantizada** (hueco al azar) |

Cálculo del combate (jugador nivel 10, vida 415, Poder 50,6): ≈ 64 de daño por segundo a un objetivo → ≈ 56 s puros + ≈ 6 s de esbirros + ≈ 9 s perdidos esquivando ≈ **70-75 s**. Daño recibido sin fallar ninguna esquiva ≈ 220 del jefe + ≈ 50 de los esbirros ≈ **270 (65 %)**. Un golpe fuerte sin esquivar (100) se aguanta; **dos matan**.

*Justificación:* el Espadachín no tiene curación en combate, así que el peligro está en los golpes avisados y no en el daño continuo: se gana jugando bien, no por equipo.

---

## 7. Fruta común de fuego (nombre pendiente de `narrativa`)

| Valor | Propuesta |
| --- | --- |
| Bola de fuego: alcance | 30 m |
| Lanzamiento | 1,0 s (corto) |
| Se interrumpe al moverse o saltar | Sí (decisiones 4 y 5 del 30/11) |
| Recarga propia | 8 s (más la global de 1,5 s) |
| Daño | 3,0 × Poder (≈ 152 en nivel 10 con la bonificación) |
| Aumento pasivo de daño | **+10 %** a todo el daño del portador |
| Probabilidad en la cripta | **100 %** (lo propuesto en el diseño; coherente con el GDD: mar de facción, 100 % común) |
| Mojado | Sin bola de fuego ni +10 % mientras se está en agua (§8) |

*Justificación:* la bola de fuego es la habilidad más fuerte por golpe pero exige quedarse quieto, y el +10 % es "pequeño" sin dejar de notarse.

---

## 8. Agua

| Valor | Propuesta |
| --- | --- |
| Agua poco profunda | Profundidad entre 0,3 m y 1,5 m |
| Agua profunda | Profundidad ≥ 1,5 m (el agua cubre por encima del pecho de un personaje de 1,8 m) |
| Sin fruta, agua profunda | Se nada a 4 m/s, sin límite de tiempo |
| Con fruta, agua profunda | Te hundes; te mueves a 2 m/s; **mueres ahogado a los 8 s** si no sales (con aviso en pantalla) |
| Con fruta, agua poco profunda | Velocidad normal; se pierde el poder mientras se está dentro (0 s de efecto al salir; pregunta 8) |
| Agua de menos de 0,3 m | Sin efecto |
| Cadáver al ahogarse | En la orilla más cercana (regla del diseño) |
| Límite invisible | A 150 m de la costa |

*Justificación:* 8 s a 2 m/s dan 16 m para volver: sobra si entras por error y no si te adentras.

---

## 9. Misiones (contenido y orden: `narrativa`)

| Misión | Nivel aproximado al completarla | Zona prevista | Experiencia | Equipo de recompensa |
| --- | --- | --- | --- | --- |
| Misión 1 | 1-2 | Puerto / playa | 100 | Arma nivel 2 (Poder 4) |
| Misión 2 | 3 | Playa | 200 | Torso nivel 3 (Vida 18) |
| Misión 3 | 4-5 | Selva | 300 | Piernas nivel 5 (Vida 25) |
| Misión 4 | 6-7 | Selva | 350 | Cabeza nivel 6 (Vida 24) |
| Misión 5 | 8-9 | Ruinas | 400 | Arma nivel 8 (Poder 16) |
| **Total** | | | **1.350** | 5 piezas |

Si `narrativa` propone 4 misiones, la experiencia de la que sobre se reparte entre las restantes para mantener 1.350. Si alguna misión acaba después de llegar al nivel 10, su experiencia se descarta y faltaría por otro lado: las 5 deben terminarse **antes de la cripta**. La llave de las ruinas no entra en estas tablas (pregunta 9).

*Justificación:* las recompensas aseguran un arma y armadura de nivel razonable aunque el botín no acompañe; el último arma llega justo antes de la cripta.

---

## 10. Tamaño de Isla Alquitrán y de la cripta

"5 minutos de punta a punta" a 6 m/s ≈ **1.800 m de camino**; con un camino que serpentea, unos **1.600 m en línea recta**.

| Zona | Largo en el eje de la isla | Ancho aproximado | Notas |
| --- | --- | --- | --- |
| Isla entera | 1.600 m | 500-700 m | Puerto en un extremo, ruinas en el otro, en alto |
| Puerto | 150 m | 200 m | Zona segura; reaparición |
| Playa | 400 m | 150 m (franja de costa) | 10 bestias, una cada 40-60 m |
| Selva con campamento | 600 m | 500 m | Reaparición en el centro |
| Ruinas | 450 m | 300 m | Entrada a la cripta; reaparición |
| Cripta | ≈ 250 m de recorrido | 3 salas de ≈ 25 × 25 m + sala del jefe de ≈ 30 × 30 m | Pasillos de ≈ 40 m |

Distancias de referencia por camino: puerto → playa 300 m (50 s); puerto → centro de la selva 700 m (2 min); centro de la selva → ruinas 500 m (1,4 min); puerto → ruinas 1.800 m (5 min).

---

## 11. Antiobjetivos

- **Que el que paga no gane**: en esta versión no hay Perlas ni tienda; ningún número depende de ellas.
- **Jugador sin clan con camino a las frutas**: la fruta sale al 100 % del jefe de una mazmorra de historia hecha en solitario; los números del jefe están pensados para un jugador solo de nivel 10 con equipo de nivel 8-10.
- **No quedarse atascado tras morir**: el equipo de náufrago equivale a nivel 1, no se pierde experiencia y la regeneración es rápida.

---

## Preguntas para Nacho

1. **Enemigos de las ruinas (8-10).** El diseño pone las ruinas como zona de nivel 8-10 pero solo nombra tres enemigos de isla. Propuesta: piratas rivales con espada y con pistola de nivel 8-10. ¿Vale, o la experiencia de 8 a 10 debe salir de otra forma?
2. **Ropa de náufrago.** ¿Qué huecos cubre? Propuesta: torso y piernas, sin cabeza.
3. **"Si te alejas lo suficiente".** Propuesta: dejan de perseguir al alejarse 40 m **de su punto de origen**. ¿Y mientras vuelven a su sitio son inmunes al daño (para que no se les pueda pegar gratis)? Propuesta: sí.
4. **Enemigos que se ayudan.** ¿Al atacar a uno se activan los que están cerca? Propuesta: no en la isla; en la cripta, los grupos de 2 se activan juntos.
5. **Morir en una sala de la cripta a medio limpiar.** ¿Los enemigos ya muertos de esa sala siguen muertos? Propuesta: sí; en la cripta no reaparece nada hasta el reinicio semanal tras derrotar al jefe.
6. **Experiencia por diferencia de nivel.** ¿Se da menos experiencia por enemigos de nivel más bajo? Propuesta: no, siempre la misma.
7. **Regeneración del jugador.** Propuesta: gradual, 5 % por segundo tras 5 s fuera de combate (la regla actual del muñeco regenera de golpe). ¿Vale?
8. **"Mojado".** ¿El poder vuelve nada más salir del agua o el estado mojado dura un tiempo? Propuesta: vuelve al salir (0 s).
9. **Llave de las ruinas.** ¿La da una misión o la suelta un enemigo concreto? Si es un enemigo, hace falta un enemigo con nombre que no está en la lista. Propuesta: recompensa de misión (lo concreta `narrativa`).
10. **Forma del golpe fuerte de la fase 1.** Propuesta: cono frontal de 90° y 5 m (en la fase 2 pasa a círculo de 8 m alrededor del jefe). ¿Encaja con lo que imaginas?
11. **Reaparición encima del jugador.** ¿Se retrasa la reaparición de un enemigo si el jugador está muy cerca? Propuesta: sí, se pospone mientras el jugador esté a menos de 20 m.

## Aprobación (01/12/2026)

**Nacho aprueba esta tabla** como provisional, con estas respuestas a las preguntas:

1. Ruinas (8-10): Sabuesos de la Brea de espada y de pistola de nivel 8-10, guardando la entrada de la cripta. [Nacho]
2. Ropa de náufrago: torso y piernas; cabeza vacía. [Nacho]
3. Dejan de perseguir a 40 m de su punto de origen y son inmunes al daño mientras vuelven. [técnico, propuesta aceptada por el equipo]
4. En la isla cada enemigo lucha solo; en la cripta los grupos se activan juntos. [Nacho]
5. En la cripta los enemigos muertos siguen muertos y no reaparece nada dentro. [técnico, coherente con "las salas limpias siguen limpias"]
6. Experiencia completa siempre, sin reducción por diferencia de nivel. [Nacho]
7. Regeneración del jugador gradual: 5 % de la vida máxima por segundo tras 5 s sin recibir ni causar daño. Requiere ampliar la regla de vida de Legado.Core. [Nacho]
8. "Mojado": el poder vuelve nada más salir del agua. [técnico]
9. Llave de las ruinas: la suelta un Sabueso del campamento mientras la misión 4 está activa. [Nacho]
10. Golpe del jefe: fase 1 cono frontal de 90° y 5 m; fase 2 círculo de 8 m alrededor del jefe. [Nacho]
11. La reaparición de un enemigo se retrasa si el jugador está a menos de 20 m de su punto. [técnico]
12. Los 2 enemigos de la cripta son marineros no-muertos: uno cuerpo a cuerpo y otro que arroja garfios a distancia; los esbirros del jefe son los de cuerpo a cuerpo. [Nacho]
