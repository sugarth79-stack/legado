using System;

namespace Legado.Client.Logic.Input
{
    /// <summary>
    /// Intención de movimiento; Forward, Strafe y Turn en [-1, 1].
    /// Struct de solo lectura escrito a mano: los record struct exigen C# 10 y la librería usa C# 9.
    /// </summary>
    public readonly struct MovementIntent : IEquatable<MovementIntent>
    {
        public MovementIntent(double forward, double strafe, double turn, bool jump)
        {
            Forward = forward;
            Strafe = strafe;
            Turn = turn;
            Jump = jump;
        }

        public double Forward { get; }
        public double Strafe { get; }
        public double Turn { get; }
        public bool Jump { get; }

        public void Deconstruct(out double forward, out double strafe, out double turn, out bool jump)
        {
            forward = Forward;
            strafe = Strafe;
            turn = Turn;
            jump = Jump;
        }

        public bool Equals(MovementIntent other) =>
            Forward == other.Forward && Strafe == other.Strafe && Turn == other.Turn && Jump == other.Jump;

        public override bool Equals(object? obj) => obj is MovementIntent other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Forward, Strafe, Turn, Jump);

        public static bool operator ==(MovementIntent a, MovementIntent b) => a.Equals(b);

        public static bool operator !=(MovementIntent a, MovementIntent b) => !a.Equals(b);

        public override string ToString() =>
            "MovementIntent { Forward = " + Forward + ", Strafe = " + Strafe + ", Turn = " + Turn + ", Jump = " + Jump + " }";
    }
}
