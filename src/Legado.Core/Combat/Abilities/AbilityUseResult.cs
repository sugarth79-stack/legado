namespace Legado.Core.Combat.Abilities
{
    /// <summary>Resultado de intentar usar una habilidad.</summary>
    public enum AbilityUseResult
    {
        Started,
        Completed,
        OnCooldown,
        NoTarget,
        OutOfRange,
        AlreadyCasting
    }
}
