using System;
using System.Globalization;

namespace Legado.Client.Logic.Hud
{
    /// <summary>Formato de textos numéricos del HUD (cultura invariante).</summary>
    public static class HudFormat
    {
        /// <summary>"" si no hay espera; un decimal por debajo de 2 s; si no, segundos enteros hacia arriba.</summary>
        public static string Cooldown(double remainingSeconds)
        {
            if (remainingSeconds <= 0) return "";
            if (remainingSeconds < 2.0)
                return remainingSeconds.ToString("0.0", CultureInfo.InvariantCulture);
            return Math.Ceiling(remainingSeconds).ToString("0", CultureInfo.InvariantCulture);
        }

        public static string Health(int current, int max)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0} / {1}", current, max);
        }
    }
}
