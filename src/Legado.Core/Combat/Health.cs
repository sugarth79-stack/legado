using System;

namespace Legado.Core.Combat
{
    /// <summary>Vida con regeneración completa tras un tiempo sin recibir golpes. Independiente de la frecuencia de Update.</summary>
    public sealed class Health
    {
        private readonly double _regenDelay;
        private bool _hasHit;
        private double _lastHit;

        public Health(int max, double regenDelay)
        {
            if (max <= 0) throw new ArgumentOutOfRangeException(nameof(max));
            if (!(regenDelay >= 0)) throw new ArgumentOutOfRangeException(nameof(regenDelay));
            Max = max;
            Current = max;
            _regenDelay = regenDelay;
        }

        public int Current { get; private set; }
        public int Max { get; }

        /// <summary>Aplica daño (0 permitido: cuenta como golpe y reinicia la regeneración). La vida no baja de 0.</summary>
        public void ApplyDamage(int amount, double now)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            // Primero se resuelve la regeneración ya debida, para no depender de si hubo Update entre medias.
            Update(now);
            Current = amount >= Current ? 0 : Current - amount;
            // Marcas de tiempo desordenadas: el último golpe es monótono (nunca retrocede).
            _lastHit = _hasHit ? Math.Max(_lastHit, now) : now;
            _hasHit = true;
        }

        /// <summary>Si han pasado al menos regenDelay segundos desde el último golpe, restaura la vida a Max.</summary>
        public void Update(double now)
        {
            if (!_hasHit || now < _lastHit + _regenDelay) return;
            Current = Max;
            _hasHit = false;
        }
    }
}
