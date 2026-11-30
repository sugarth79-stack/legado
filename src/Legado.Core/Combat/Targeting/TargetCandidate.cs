namespace Legado.Core.Combat.Targeting
{
    /// <summary>Entidad que puede ser objetivo: identificador estable y posición en el plano horizontal.</summary>
    public sealed record TargetCandidate(string Id, Vec2 Position);
}
