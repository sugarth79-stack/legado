using System;

namespace Legado.Client.Logic.Camera
{
    /// <summary>
    /// Cámara orbital alrededor de un objetivo (matemática pura, sin Unity).
    /// Convención: eje Y arriba, Z adelante. Con yaw 0 la cámara queda detrás del
    /// objetivo, en -Z; yaw positivo la gira hacia -X. Ángulos en grados.
    /// </summary>
    public sealed class OrbitCamera
    {
        public const double MinPitch = -30.0;
        public const double MaxPitch = 75.0;
        public const double MinDistance = 2.0;
        public const double MaxDistance = 20.0;

        /// <summary>Guiñada en grados, siempre en [0, 360).</summary>
        public double Yaw { get; private set; }

        /// <summary>Cabeceo en grados, limitado a [-30, 75].</summary>
        public double Pitch { get; private set; } = 20.0;

        /// <summary>Distancia al objetivo en metros, limitada a [2, 20].</summary>
        public double Distance { get; private set; } = 8.0;

        public void Rotate(double dxDegrees, double dyDegrees)
        {
            var yaw = (Yaw + dxDegrees) % 360.0;
            if (yaw < 0) yaw += 360.0;
            if (yaw >= 360.0) yaw = 0.0; // por redondeo de valores negativos minúsculos
            Yaw = yaw;
            Pitch = Math.Min(MaxPitch, Math.Max(MinPitch, Pitch + dyDegrees));
        }

        public void Zoom(double delta)
        {
            Distance = Math.Min(MaxDistance, Math.Max(MinDistance, Distance + delta));
        }

        /// <summary>Posición de la cámara relativa al objetivo (x, y, z) con la convención de la clase.</summary>
        public (double x, double y, double z) OffsetFromTarget()
        {
            var yaw = Yaw * Math.PI / 180.0;
            var pitch = Pitch * Math.PI / 180.0;
            var horizontal = Math.Cos(pitch) * Distance;
            return (-Math.Sin(yaw) * horizontal, Math.Sin(pitch) * Distance, -Math.Cos(yaw) * horizontal);
        }
    }
}
