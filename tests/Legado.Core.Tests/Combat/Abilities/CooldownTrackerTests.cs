using Legado.Core.Combat.Abilities;

namespace Legado.Core.Tests.Combat.Abilities;

public class CooldownTrackerTests
{
    [Fact]
    public void Unknown_ability_is_ready_with_zero_remaining()
    {
        var cd = new CooldownTracker();
        Assert.True(cd.IsReady("x", 0));
        Assert.Equal(0.0, cd.Remaining("x", 0));
    }

    [Fact]
    public void Ability_on_cooldown_is_rejected_until_remaining_reaches_zero()
    {
        var a = new AbilityDefinition("a", 5, 0, 6, 10, false);
        var cd = new CooldownTracker();
        cd.Trigger(a, 0);
        Assert.False(cd.IsReady("a", 5.99));
        Assert.True(cd.Remaining("a", 5.99) > 0);
        Assert.True(cd.IsReady("a", 6.0));
        Assert.Equal(0.0, cd.Remaining("a", 6.0));
        Assert.Equal(0.0, cd.Remaining("a", 100));
    }

    [Fact]
    public void Zero_cooldown_is_always_ready()
    {
        var a = new AbilityDefinition("a", 5, 0, 0, 10, false);
        var cd = new CooldownTracker();
        cd.Trigger(a, 3);
        Assert.True(cd.IsReady("a", 3));
    }

    [Fact]
    public void Validation_rejects_invalid_definitions()
    {
        Assert.Throws<ArgumentException>(() => new AbilityDefinition("", 1, 0, 0, 0, false));
        Assert.Throws<ArgumentOutOfRangeException>(() => new AbilityDefinition("a", -1, 0, 0, 0, false));
        Assert.Throws<ArgumentOutOfRangeException>(() => new AbilityDefinition("a", 1, -1, 0, 0, false));
        Assert.Throws<ArgumentOutOfRangeException>(() => new AbilityDefinition("a", 1, 0, -1, 0, false));
        Assert.Throws<ArgumentOutOfRangeException>(() => new AbilityDefinition("a", 1, 0, 0, -1, false));
    }
}
