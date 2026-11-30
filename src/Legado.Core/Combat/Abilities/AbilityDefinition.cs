using System;

namespace Legado.Core.Combat.Abilities
{
    /// <summary>Definición inmutable de una habilidad. Tiempos en segundos.</summary>
    public sealed record AbilityDefinition
    {
        public string Id { get; }
        public double Range { get; }
        public double CastTime { get; }
        public double Cooldown { get; }
        public int Damage { get; }
        public bool InterruptedByMovement { get; }

        // Constructor explícito: los records posicionales de C# 9 no permiten validar los parámetros.
        public AbilityDefinition(string Id, double Range, double CastTime, double Cooldown, int Damage, bool InterruptedByMovement)
        {
            if (string.IsNullOrWhiteSpace(Id)) throw new ArgumentException("El Id no puede estar vacío.", nameof(Id));
            if (!(Range >= 0)) throw new ArgumentOutOfRangeException(nameof(Range));
            if (!(CastTime >= 0)) throw new ArgumentOutOfRangeException(nameof(CastTime));
            if (!(Cooldown >= 0)) throw new ArgumentOutOfRangeException(nameof(Cooldown));
            if (Damage < 0) throw new ArgumentOutOfRangeException(nameof(Damage));
            this.Id = Id;
            this.Range = Range;
            this.CastTime = CastTime;
            this.Cooldown = Cooldown;
            this.Damage = Damage;
            this.InterruptedByMovement = InterruptedByMovement;
        }
    }
}
