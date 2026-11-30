using Legado.Core.Combat.Abilities;

namespace Legado.Core.Tests.Combat.Abilities;

public class CastControllerTests
{
    private static AbilityDefinition Instant() => new("slash", 5, 0, 6, 10, false);
    private static AbilityDefinition Cast(bool interruptible = true) => new("bolt", 20, 2, 8, 30, interruptible);

    [Fact]
    public void Instant_ability_completes_and_starts_cooldown()
    {
        var c = new CastController();
        var cd = new CooldownTracker();
        Assert.Equal(AbilityUseResult.Completed, c.TryUse(Instant(), true, 3, 0, cd));
        Assert.Null(c.Current);
        Assert.False(cd.IsReady("slash", 5.99));
        Assert.True(cd.IsReady("slash", 6.0));
    }

    [Fact]
    public void Ability_on_cooldown_is_rejected()
    {
        var c = new CastController();
        var cd = new CooldownTracker();
        c.TryUse(Instant(), true, 3, 0, cd);
        Assert.Equal(AbilityUseResult.OnCooldown, c.TryUse(Instant(), true, 3, 5.99, cd));
        Assert.Equal(AbilityUseResult.Completed, c.TryUse(Instant(), true, 3, 6.0, cd));
    }

    [Fact]
    public void No_target_and_out_of_range_are_rejected_without_side_effects()
    {
        var c = new CastController();
        var cd = new CooldownTracker();
        Assert.Equal(AbilityUseResult.NoTarget, c.TryUse(Cast(), false, 1, 0, cd));
        Assert.Equal(AbilityUseResult.OutOfRange, c.TryUse(Cast(), true, 20.01, 0, cd));
        Assert.Null(c.Current);
        Assert.True(cd.IsReady("bolt", 0));
        Assert.Equal(AbilityUseResult.Started, c.TryUse(Cast(), true, 20, 0, cd));
    }

    [Fact]
    public void Cast_completes_after_cast_time_and_then_applies_cooldown()
    {
        var c = new CastController();
        var cd = new CooldownTracker();
        var a = Cast();
        Assert.Equal(AbilityUseResult.Started, c.TryUse(a, true, 5, 10, cd));
        Assert.Same(a, c.Current);
        Assert.Null(c.Update(11.99));
        Assert.True(cd.IsReady("bolt", 11.99));
        Assert.Same(a, c.Update(12.0));
        Assert.Null(c.Current);
        Assert.Null(c.Update(12.5));
        Assert.False(cd.IsReady("bolt", 19.99));
        Assert.True(cd.IsReady("bolt", 20.0));
    }

    [Fact]
    public void Moving_interrupts_cast_without_cooldown_or_completion()
    {
        var c = new CastController();
        var cd = new CooldownTracker();
        c.TryUse(Cast(), true, 5, 0, cd);
        c.NotifyMoved(1.99);
        Assert.Null(c.Current);
        Assert.True(c.LastCastInterrupted);
        Assert.Null(c.Update(2.0));
        Assert.True(cd.IsReady("bolt", 2.0));
    }

    [Fact]
    public void Movement_does_not_interrupt_non_interruptible()
    {
        var c = new CastController();
        var cd = new CooldownTracker();
        var a = Cast(false);
        c.TryUse(a, true, 5, 0, cd);
        c.NotifyMoved(1);
        Assert.Same(a, c.Current);
        Assert.False(c.LastCastInterrupted);
        Assert.Same(a, c.Update(2.0));
    }

    [Fact]
    public void Cannot_start_while_casting()
    {
        var c = new CastController();
        var cd = new CooldownTracker();
        c.TryUse(Cast(), true, 5, 0, cd);
        Assert.Equal(AbilityUseResult.AlreadyCasting, c.TryUse(Instant(), true, 1, 1, cd));
    }

    [Fact]
    public void Interrupted_flag_resets_when_new_cast_starts()
    {
        var c = new CastController();
        var cd = new CooldownTracker();
        c.TryUse(Cast(), true, 5, 0, cd);
        c.NotifyMoved(1);
        Assert.True(c.LastCastInterrupted);
        c.TryUse(Cast(), true, 5, 2, cd);
        Assert.False(c.LastCastInterrupted);
    }

    [Fact]
    public void Progress_goes_from_0_to_1()
    {
        var c = new CastController();
        var cd = new CooldownTracker();
        Assert.Equal(0.0, c.Progress(5));
        c.TryUse(Cast(), true, 5, 10, cd);
        Assert.Equal(0.0, c.Progress(10));
        Assert.Equal(0.5, c.Progress(11));
        Assert.Equal(1.0, c.Progress(50));
        Assert.Equal(0.0, c.Progress(9));
        c.Update(12);
        Assert.Equal(0.0, c.Progress(12));
    }

    [Fact]
    public void Cooldown_starts_at_theoretical_cast_end_not_at_update_time()
    {
        var c = new CastController();
        var cd = new CooldownTracker();
        var a = Cast();
        c.TryUse(a, true, 5, 10, cd);
        Assert.Same(a, c.Update(12.4));
        Assert.False(cd.IsReady("bolt", 19.99));
        Assert.True(cd.IsReady("bolt", 20.0));
    }

    [Fact]
    public void Moving_at_or_after_cast_end_does_not_interrupt()
    {
        var c = new CastController();
        var cd = new CooldownTracker();
        var a = Cast();
        c.TryUse(a, true, 5, 0, cd);
        c.NotifyMoved(2.0);
        Assert.False(c.LastCastInterrupted);
        Assert.Same(a, c.Update(2.0));
    }

    [Fact]
    public void Nan_distance_is_out_of_range()
    {
        var c = new CastController();
        var cd = new CooldownTracker();
        Assert.Equal(AbilityUseResult.OutOfRange, c.TryUse(Cast(), true, double.NaN, 0, cd));
        Assert.Null(c.Current);
    }

    [Fact]
    public void On_cooldown_cast_ability_does_not_start()
    {
        var c = new CastController();
        var cd = new CooldownTracker();
        cd.Trigger(Cast(), 0);
        Assert.Equal(AbilityUseResult.OnCooldown, c.TryUse(Cast(), true, 5, 1, cd));
        Assert.Null(c.Current);
    }
}
