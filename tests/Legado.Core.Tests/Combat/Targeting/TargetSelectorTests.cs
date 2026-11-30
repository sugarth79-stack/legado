using System;
using System.Collections.Generic;
using Legado.Core.Combat;
using Legado.Core.Combat.Targeting;

namespace Legado.Core.Tests.Combat.Targeting;

public class TargetSelectorTests
{
    private static readonly Vec2 Origin = new(0, 0);
    private static readonly Vec2 Forward = new(0, 1);

    private static TargetCandidate C(string id, double x, double z) => new(id, new Vec2(x, z));

    private static string? Next(IReadOnlyList<TargetCandidate> list, string? current = null, double range = 40, double cone = 90)
        => TargetSelector.Next(Origin, Forward, list, current, range, cone);

    [Fact]
    public void Candidate_inside_cone_and_range_is_selected()
    {
        Assert.Equal("a", Next(new[] { C("a", 0, 10) }));
    }

    [Fact]
    public void Candidate_outside_cone_is_excluded()
    {
        Assert.Null(Next(new[] { C("side", 10, 0), C("behind", 0, -5) }));
    }

    [Fact]
    public void Cone_edge_is_inclusive()
    {
        // 45 grados exactos respecto a forward con cono de 90.
        Assert.Equal("edge", Next(new[] { C("edge", 10, 10) }));
        Assert.Null(Next(new[] { C("out", 10.5, 10) }));
    }

    [Fact]
    public void Range_is_inclusive_and_excludes_farther()
    {
        Assert.Equal("a", Next(new[] { C("a", 0, 40) }));
        Assert.Null(Next(new[] { C("b", 0, 40.01) }));
    }

    [Fact]
    public void Candidate_at_origin_counts_as_in_front()
    {
        Assert.Equal("here", Next(new[] { C("here", 0, 0) }));
    }

    [Fact]
    public void Forward_need_not_be_normalized()
    {
        var r = TargetSelector.Next(Origin, new Vec2(0, 100), new[] { C("a", 0, 5) }, null, 40, 90);
        Assert.Equal("a", r);
    }

    [Fact]
    public void Orders_by_distance()
    {
        var list = new[] { C("far", 0, 30), C("near", 0, 5), C("mid", 0, 15) };
        Assert.Equal("near", Next(list));
        Assert.Equal("mid", Next(list, "near"));
        Assert.Equal("far", Next(list, "mid"));
    }

    [Fact]
    public void Ties_are_broken_by_ordinal_id()
    {
        var list = new[] { C("b", 0, 10), C("B", 0, 10), C("a", 0, 10) };
        Assert.Equal("B", Next(list));
        Assert.Equal("a", Next(list, "B"));
        Assert.Equal("b", Next(list, "a"));
    }

    [Fact]
    public void Tab_cycles_and_wraps_to_first()
    {
        var list = new[] { C("a", 0, 5), C("b", 0, 10) };
        Assert.Equal("b", Next(list, "a"));
        Assert.Equal("a", Next(list, "b"));
    }

    [Fact]
    public void Single_candidate_equal_to_current_returns_same()
    {
        Assert.Equal("a", Next(new[] { C("a", 0, 5) }, "a"));
    }

    [Fact]
    public void Current_not_in_candidates_returns_first()
    {
        var list = new[] { C("a", 0, 5), C("b", 0, 10) };
        Assert.Equal("a", Next(list, "gone"));
    }

    [Fact]
    public void Current_filtered_out_by_range_returns_first()
    {
        var list = new[] { C("a", 0, 5), C("far", 0, 100) };
        Assert.Equal("a", Next(list, "far"));
    }

    [Fact]
    public void No_candidates_returns_null()
    {
        Assert.Null(Next(new TargetCandidate[0]));
        Assert.Null(Next(new TargetCandidate[0], "x"));
    }

    [Fact]
    public void Zero_forward_throws()
    {
        Assert.Throws<ArgumentException>(() =>
            TargetSelector.Next(Origin, new Vec2(0, 0), new[] { C("a", 0, 5) }, null, 40, 90));
    }

    [Fact]
    public void Nan_position_is_excluded()
    {
        var list = new[] { C("nan", double.NaN, 5), C("ok", 0, 10) };
        Assert.Equal("ok", Next(list));
        Assert.Null(Next(new[] { C("nan", 0, double.NaN) }));
    }

    [Fact]
    public void Null_arguments_throw()
    {
        Assert.Throws<ArgumentNullException>(() => TargetSelector.Next(Origin, Forward, null!, null, 40, 90));
    }
}
