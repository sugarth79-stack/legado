// PROVISIONAL: no es diseño del juego
using System.Collections.Generic;
using Legado.Core.Combat.Abilities;

namespace Legado.Client.Provisional
{
    /// <summary>
    /// Números provisionales del cliente de prueba (subproyecto 2). Salen de la tabla
    /// "Habilidades de prueba (PROVISIONALES)" del spec del cliente Unity y del plan;
    /// no son diseño del juego y no viven en Legado.Core.
    /// </summary>
    public static class ProvisionalValues
    {
        // --- Habilidades de prueba (tabla del spec) ---

        /// <summary>
        /// Ritmo del ataque básico. La tabla dice "0 s (ritmo 1,5 s)": se aplica como recarga
        /// del propio ataque básico (ruling R2 del plan).
        /// </summary>
        public const double BasicAttackRhythmSeconds = 1.5;

        /// <summary>Ataque básico: cuerpo a cuerpo, 3 m, instantáneo, daño 5, no se interrumpe.</summary>
        public static readonly AbilityDefinition TestBasicAttack =
            new AbilityDefinition("test_basic_attack", 3.0, 0.0, BasicAttackRhythmSeconds, 5, false);

        /// <summary>Golpe fuerte: cuerpo a cuerpo, 3 m, instantáneo, recarga 6 s, daño 20, no se interrumpe.</summary>
        public static readonly AbilityDefinition TestHeavyStrike =
            new AbilityDefinition("test_heavy_strike", 3.0, 0.0, 6.0, 20, false);

        /// <summary>Disparo: distancia, 30 m, lanzamiento 2 s, sin recarga, daño 15, se interrumpe al moverse.</summary>
        public static readonly AbilityDefinition TestShot =
            new AbilityDefinition("test_shot", 30.0, 2.0, 0.0, 15, true);

        /// <summary>Habilidades de las teclas 1, 2 y 3, en ese orden.</summary>
        public static readonly IReadOnlyList<AbilityDefinition> TestAbilities =
            new[] { TestBasicAttack, TestHeavyStrike, TestShot };

        // --- Muñeco de prácticas (spec) ---

        public const int DummyMaxHealth = 500;

        /// <summary>Segundos sin recibir golpes tras los que el muñeco recupera toda la vida.</summary>
        public const double DummyRegenDelaySeconds = 5.0;

        /// <summary>Distancia del muñeco al punto de aparición del personaje (plan, tarea 7).</summary>
        public const float DummyDistanceMeters = 10f;

        /// <summary>Identificador estable del muñeco para la selección de objetivo.</summary>
        public const string DummyId = "training_dummy";

        /// <summary>Clave de localización del nombre del muñeco (es.json/en.json).</summary>
        public const string DummyNameKey = "target.training_dummy";

        // --- Selección de objetivo con Tab (spec) ---

        public const double TargetingMaxRangeMeters = 40.0;
        public const double TargetingConeDegrees = 90.0;

        // --- Movimiento del personaje (plan, tarea 7) ---

        public const float MoveSpeedMetersPerSecond = 6f;
        public const float TurnSpeedDegreesPerSecond = 180f;

        /// <summary>Gravedad del personaje en m/s². Valor técnico, a revisar.</summary>
        public const float GravityMetersPerSecondSquared = -20f;

        /// <summary>Velocidad vertical inicial del salto en m/s. Valor técnico, a revisar.</summary>
        public const float JumpSpeedMetersPerSecond = 7f;
    }
}
