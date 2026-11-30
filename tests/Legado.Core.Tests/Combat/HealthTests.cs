using System;
using Legado.Core.Combat;

namespace Legado.Core.Tests.Combat;

public class HealthTests
{
    [Fact]
    public void Starts_at_max()
    {
        var h = new Health(100, 5);
        Assert.Equal(100, h.Current);
        Assert.Equal(100, h.Max);
    }

    [Fact]
    public void Damage_reduces_current()
    {
        var h = new Health(100, 5);
        h.ApplyDamage(30, 0);
        Assert.Equal(70, h.Current);
    }

    [Fact]
    public void Current_never_below_zero()
    {
        var h = new Health(100, 5);
        h.ApplyDamage(500, 0);
        Assert.Equal(0, h.Current);
    }

    [Fact]
    public void Regenerates_fully_after_delay_and_not_before()
    {
        var h = new Health(100, 5);
        h.ApplyDamage(40, 0);
        h.Update(4.99);
        Assert.Equal(60, h.Current);
        h.Update(5.0);
        Assert.Equal(100, h.Current);
    }

    [Fact]
    public void New_hit_delays_regeneration()
    {
        var h = new Health(100, 5);
        h.ApplyDamage(40, 0);
        h.ApplyDamage(10, 3);
        h.Update(7.99);
        Assert.Equal(50, h.Current);
        h.Update(8.0);
        Assert.Equal(100, h.Current);
    }

    [Fact]
    public void Regeneration_is_independent_of_update_frequency()
    {
        var a = new Health(100, 5);
        var b = new Health(100, 5);
        a.ApplyDamage(40, 0);
        b.ApplyDamage(40, 0);
        for (double t = 0; t < 4.9; t += 0.1) a.Update(t);
        b.Update(4.9);
        Assert.Equal(b.Current, a.Current);
        // Golpes intercalados: a actualiza a menudo, b nunca entre golpes.
        a.ApplyDamage(10, 4.9);
        b.ApplyDamage(10, 4.9);
        for (double t = 5; t < 9.8; t += 0.1) a.Update(t);
        Assert.Equal(b.Current, a.Current);
        a.ApplyDamage(20, 12);
        b.ApplyDamage(20, 12);
        Assert.Equal(80, a.Current);
        Assert.Equal(80, b.Current);
        a.Update(100);
        b.Update(100);
        Assert.Equal(100, a.Current);
        Assert.Equal(100, b.Current);
    }

    [Fact]
    public void Due_regeneration_is_resolved_before_damage_without_update()
    {
        var a = new Health(100, 5);
        a.ApplyDamage(40, 0);
        a.ApplyDamage(10, 10);
        Assert.Equal(90, a.Current);

        var b = new Health(100, 5);
        b.ApplyDamage(40, 0);
        b.Update(5);
        b.ApplyDamage(10, 10);
        Assert.Equal(90, b.Current);
    }

    [Fact]
    public void Out_of_order_timestamps_keep_last_hit_monotonic()
    {
        var h = new Health(100, 5);
        h.ApplyDamage(10, 10);
        h.ApplyDamage(10, 3);
        h.Update(14.99);
        Assert.Equal(80, h.Current);
        h.Update(15);
        Assert.Equal(100, h.Current);
    }

    [Fact]
    public void Hits_at_zero_health_never_go_negative_and_delay_regeneration()
    {
        var h = new Health(100, 5);
        h.ApplyDamage(100, 0);
        h.ApplyDamage(30, 2);
        h.ApplyDamage(30, 4);
        Assert.Equal(0, h.Current);
        h.Update(8.99);
        Assert.Equal(0, h.Current);
        h.Update(9);
        Assert.Equal(100, h.Current);
    }

    [Fact]
    public void Zero_damage_is_allowed_and_counts_as_a_hit()
    {
        var h = new Health(100, 5);
        h.ApplyDamage(40, 0);
        h.ApplyDamage(0, 3);
        Assert.Equal(60, h.Current);
        h.Update(5.0);
        Assert.Equal(60, h.Current);
        h.Update(8.0);
        Assert.Equal(100, h.Current);
    }

    [Fact]
    public void Update_without_damage_changes_nothing()
    {
        var h = new Health(100, 5);
        h.Update(1000);
        Assert.Equal(100, h.Current);
    }

    [Fact]
    public void Zero_delay_regenerates_on_next_update()
    {
        var h = new Health(100, 0);
        h.ApplyDamage(10, 2);
        h.Update(2);
        Assert.Equal(100, h.Current);
    }

    [Fact]
    public void Negative_damage_throws()
    {
        var h = new Health(100, 5);
        Assert.Throws<ArgumentOutOfRangeException>(() => h.ApplyDamage(-1, 0));
    }

    [Fact]
    public void Invalid_constructor_arguments_throw()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Health(0, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Health(-10, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Health(100, -1));
    }
}
