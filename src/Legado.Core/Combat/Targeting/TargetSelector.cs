using System;
using System.Collections.Generic;

namespace Legado.Core.Combat.Targeting
{
    /// <summary>Selección de objetivo con Tab: candidatos dentro de rango y cono, ordenados por distancia.</summary>
    public static class TargetSelector
    {
        // Tolerancia para que el borde del cono sea inclusivo pese al error de coma flotante.
        private const double AngleEpsilon = 1e-9;

        /// <summary>
        /// Devuelve el siguiente objetivo (cíclico) tras <paramref name="currentId"/>, o el primero si
        /// <paramref name="currentId"/> es null o ya no es candidato; null si no hay candidatos válidos.
        /// </summary>
        public static string? Next(Vec2 origin, Vec2 forward, IReadOnlyList<TargetCandidate> candidates,
            string? currentId, double maxRange, double coneDegrees)
        {
            if (candidates == null) throw new ArgumentNullException(nameof(candidates));
            double fLen = Math.Sqrt(forward.X * forward.X + forward.Z * forward.Z);
            if (!(fLen > 0) || double.IsInfinity(fLen))
                throw new ArgumentException("forward debe tener longitud distinta de cero.", nameof(forward));

            double halfRad = coneDegrees / 2.0 * Math.PI / 180.0;
            var valid = new List<(string Id, double Dist)>();
            foreach (var c in candidates)
            {
                double dx = c.Position.X - origin.X;
                double dz = c.Position.Z - origin.Z;
                double dist = Math.Sqrt(dx * dx + dz * dz);
                if (double.IsNaN(dist) || !(dist <= maxRange)) continue;
                if (dist > 0)
                {
                    double dot = forward.X * dx + forward.Z * dz;
                    double cross = forward.X * dz - forward.Z * dx;
                    double angle = Math.Atan2(Math.Abs(cross), dot);
                    if (!(angle <= halfRad + AngleEpsilon)) continue;
                }
                valid.Add((c.Id, dist));
            }

            if (valid.Count == 0) return null;
            valid.Sort((a, b) =>
            {
                int byDist = a.Dist.CompareTo(b.Dist);
                return byDist != 0 ? byDist : string.CompareOrdinal(a.Id, b.Id);
            });

            if (currentId != null)
            {
                for (int i = 0; i < valid.Count; i++)
                    if (string.Equals(valid[i].Id, currentId, StringComparison.Ordinal))
                        return valid[(i + 1) % valid.Count].Id;
            }
            return valid[0].Id;
        }
    }
}
