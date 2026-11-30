using System;
using System.Collections.Generic;

namespace Legado.Core.Combat.Abilities
{
    /// <summary>Recargas por habilidad. Lista cuando now >= instante de disparo + Cooldown.</summary>
    public sealed class CooldownTracker
    {
        private readonly Dictionary<string, double> _readyAt = new Dictionary<string, double>();

        public bool IsReady(string id, double now) => Remaining(id, now) <= 0;

        public double Remaining(string id, double now)
        {
            if (!_readyAt.TryGetValue(id, out var readyAt)) return 0;
            return Math.Max(0, readyAt - now);
        }

        public void Trigger(AbilityDefinition a, double now)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            _readyAt[a.Id] = now + a.Cooldown;
        }
    }
}
