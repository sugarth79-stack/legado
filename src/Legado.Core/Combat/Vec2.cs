using System;

namespace Legado.Core.Combat
{
    /// <summary>Vector en el plano horizontal (X, Z). Estructura inmutable con igualdad por valor.</summary>
    public readonly struct Vec2 : IEquatable<Vec2>
    {
        public Vec2(double x, double z)
        {
            X = x;
            Z = z;
        }

        public double X { get; }
        public double Z { get; }

        public bool Equals(Vec2 other) => X.Equals(other.X) && Z.Equals(other.Z);
        public override bool Equals(object? obj) => obj is Vec2 v && Equals(v);
        public override int GetHashCode() => unchecked((X.GetHashCode() * 397) ^ Z.GetHashCode());
        public static bool operator ==(Vec2 a, Vec2 b) => a.Equals(b);
        public static bool operator !=(Vec2 a, Vec2 b) => !a.Equals(b);
        public override string ToString() => "(" + X + ", " + Z + ")";
    }
}
