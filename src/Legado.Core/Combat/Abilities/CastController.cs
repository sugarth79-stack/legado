using System;

namespace Legado.Core.Combat.Abilities
{
    /// <summary>Gestiona el lanzamiento de una habilidad: validación, progreso, interrupción y recarga.</summary>
    public sealed class CastController
    {
        private double _start;
        private CooldownTracker? _cooldowns;

        public AbilityDefinition? Current { get; private set; }

        /// <summary>Indica si el último lanzamiento fue interrumpido por movimiento (se reinicia al empezar otro).</summary>
        public bool LastCastInterrupted { get; private set; }

        /// <summary>Progreso del lanzamiento en [0,1]; 0 si no hay lanzamiento.</summary>
        public double Progress(double now)
        {
            if (Current == null || Current.CastTime <= 0) return 0;
            double p = (now - _start) / Current.CastTime;
            return p < 0 ? 0 : p > 1 ? 1 : p;
        }

        public AbilityUseResult TryUse(AbilityDefinition a, bool hasTarget, double distance, double now, CooldownTracker cd)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            if (cd == null) throw new ArgumentNullException(nameof(cd));
            if (Current != null) return AbilityUseResult.AlreadyCasting;
            if (!cd.IsReady(a.Id, now)) return AbilityUseResult.OnCooldown;
            if (!hasTarget) return AbilityUseResult.NoTarget;
            if (!(distance <= a.Range)) return AbilityUseResult.OutOfRange;

            LastCastInterrupted = false;
            if (a.CastTime <= 0)
            {
                cd.Trigger(a, now);
                return AbilityUseResult.Completed;
            }

            Current = a;
            _start = now;
            _cooldowns = cd;
            return AbilityUseResult.Started;
        }

        /// <summary>Cancela el lanzamiento si es interrumpible; no aplica recarga.</summary>
        public void NotifyMoved(double now)
        {
            if (Current == null || !Current.InterruptedByMovement) return;
            // Si el lanzamiento ya terminó, el siguiente Update lo completa: no se interrumpe.
            if (now >= _start + Current.CastTime) return;
            Current = null;
            _cooldowns = null;
            LastCastInterrupted = true;
        }

        /// <summary>Devuelve la habilidad una sola vez al terminar el lanzamiento y aplica su recarga.</summary>
        public AbilityDefinition? Update(double now)
        {
            if (Current == null || now < _start + Current.CastTime) return null;
            var done = Current;
            // La recarga arranca en el fin teórico del lanzamiento, independiente del ritmo de Update.
            _cooldowns?.Trigger(done, _start + done.CastTime);
            Current = null;
            _cooldowns = null;
            return done;
        }
    }
}
