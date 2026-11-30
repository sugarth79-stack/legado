// PROVISIONAL: no es diseño del juego
using System.Collections.Generic;
using Legado.Core.Combat.Abilities;

namespace Legado.Client.Provisional
{
    /// <summary>
    /// Habilidades de prueba de la barra de acciones (tabla "Habilidades de prueba (PROVISIONALES)"
    /// del spec). No define valores: reexpone las mismas instancias de ProvisionalValues, donde viven
    /// los números (incluido el ritmo de 1,5 s del ataque básico aplicado como su recarga, ruling R2).
    /// </summary>
    public static class TestAbilities
    {
        /// <summary>Huecos de la barra de acciones (teclas 1-6, spec).</summary>
        public const int ActionBarSlotCount = 6;

        public static AbilityDefinition BasicAttack => ProvisionalValues.TestBasicAttack;

        public static AbilityDefinition HeavyStrike => ProvisionalValues.TestHeavyStrike;

        public static AbilityDefinition Shot => ProvisionalValues.TestShot;

        /// <summary>Habilidades de las teclas 1, 2 y 3, en ese orden.</summary>
        public static IReadOnlyList<AbilityDefinition> All => ProvisionalValues.TestAbilities;

        /// <summary>Habilidad del hueco (0 = tecla 1) o null si el hueco está vacío (teclas 4-6) o no existe.</summary>
        public static AbilityDefinition ForSlot(int slot)
        {
            if (slot < 0 || slot >= ActionBarSlotCount || slot >= All.Count)
                return null;
            return All[slot];
        }

        /// <summary>Clave de localización del nombre visible de una habilidad ("ability.&lt;id&gt;.name").</summary>
        public static string NameKey(AbilityDefinition ability)
        {
            return "ability." + ability.Id + ".name";
        }
    }
}
