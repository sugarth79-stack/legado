using System;

namespace Legado.Client.Logic.Input
{
    /// <summary>Traduce teclas y botones del ratón a movimiento, con el esquema tipo WoW.</summary>
    public static class MovementMapper
    {
        public static MovementIntent Map(bool w, bool s, bool a, bool d, bool q, bool e, bool space,
            bool leftMouse, bool rightMouse)
        {
            double forward = ((w || (leftMouse && rightMouse)) ? 1.0 : 0.0) - (s ? 1.0 : 0.0);

            double turn = 0.0;
            double strafe = (q ? -1.0 : 0.0) + (e ? 1.0 : 0.0);
            double sideInput = (d ? 1.0 : 0.0) - (a ? 1.0 : 0.0);
            if (rightMouse) strafe += sideInput; // con botón derecho A/D son laterales
            else turn = sideInput;

            strafe = Math.Max(-1.0, Math.Min(1.0, strafe));
            return new MovementIntent(forward, strafe, turn, space);
        }
    }
}
