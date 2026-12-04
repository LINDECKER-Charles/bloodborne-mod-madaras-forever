using Bloodborne.Formats;
using MadarasForever.Events;

namespace MadarasForever.Tests;

/// <summary>What the mod's mark event may and may not do, read from its instructions (no game needed).</summary>
public sealed class MarkEventTests
{
    public static TheoryData<string> Spots => [.. SummonSpot.All.Select(s => s.Map)];

    [Fact]
    public void Each_spot_has_its_own_event_in_the_mods_ten_of_its_map()
    {
        Assert.Equal(SummonSpot.All.Count, SummonSpot.All.Select(s => s.Map).Distinct().Count());
        foreach (var spot in SummonSpot.All)
        {
            var range = Assert.Single(ModIds.Events, r => r.Contains(spot.EventId));
            Assert.Equal(spot.EventId, range.First);
            // A map event is numbered after its map: 12709990 for m27_00, 13409990 for m34_00.
            Assert.StartsWith($"1{spot.Map[1..3]}{spot.Map[4]}", spot.EventId.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        Assert.Empty(ModIds.Reservations.EventFlags);
        Assert.Empty(ModIds.Reservations.Texts);
    }

    [Theory]
    [MemberData(nameof(Spots))]
    public void It_writes_only_the_games_mark_of_its_spot(string map)
    {
        var spot = Spot(map);
        var allowed = new[]
        {
            EventCode.SetFlag(spot.MarkFlag, true), EventCode.SetFlag(spot.MarkFlag, false),
            EventCode.ShowMapSfx(spot.MarkSfx), EventCode.HideMapSfx(spot.MarkSfx),
        };

        var writes = MarkEvent.Build(spot).Instructions.Where(i => i.Bank >= 2000).ToList();

        Assert.Equal(4, writes.Count);
        Assert.All(writes, w => Assert.Contains(allowed, a => a.SameAs(w)));
    }

    [Theory]
    [MemberData(nameof(Spots))]
    public void It_writes_nothing_before_the_League_master_is_seen(string map)
    {
        // The game's own mark event owns the mark while the player is not the League's master: the mod's must stay out.
        var spot = Spot(map);
        var instructions = MarkEvent.Build(spot).Instructions;

        var firstWrite = instructions.FindIndex(i => i.Bank >= 2000);
        var wait = instructions.FindIndex(i => i.SameAs(EventCode.IfGroup(EventCode.Main, true, MarkEvent.Show)));

        Assert.InRange(wait, 0, firstWrite - 1);
        Assert.Contains(instructions.Take(wait), i => i.SameAs(EventCode.IfFlag(MarkEvent.Show, true, GameIds.LeagueMasterFlag)));
        Assert.DoesNotContain(instructions.Take(wait), i => i.Bank == 0 && i.Id == 0 || i.Bank is 1000 or 1003);
    }

    [Theory]
    [MemberData(nameof(Spots))]
    public void The_mark_stays_on_the_conditions_that_showed_it_while_its_flag_holds(string map)
    {
        var spot = Spot(map);
        var instructions = MarkEvent.Build(spot).Instructions;

        var shown = Registered(instructions, MarkEvent.Show).Where(i => !i.Is(3, 6)).Select(Ungrouped).ToList();
        var held = Registered(instructions, MarkEvent.Held).Select(Ungrouped).ToList();

        Assert.Equal([.. shown, Ungrouped(EventCode.IfFlag(MarkEvent.Held, true, spot.MarkFlag))], held, Same);
    }

    [Theory]
    [MemberData(nameof(Spots))]
    public void It_keeps_the_games_conditions_and_asks_for_the_League_master_and_Madaras_alive(string map)
    {
        var spot = Spot(map);

        var offered = MarkEvent.Offered(MarkEvent.Show, spot).ToList();

        Assert.Equal(
            [
                .. MarkEvent.GameConditions(MarkEvent.Show, spot),
                EventCode.IfFlag(MarkEvent.Show, true, GameIds.LeagueMasterFlag),
                EventCode.IfFlag(MarkEvent.Show, false, GameIds.MadarasSlainFlag),
                EventCode.IfFlag(MarkEvent.Show, false, spot.ExclusiveFlag),
            ],
            offered,
            Same);
        Assert.Contains(offered, i => i.SameAs(EventCode.IfOwnsGoods(MarkEvent.Show, GameIds.OldHunterBell)));
        Assert.Contains(offered, i => i.SameAs(EventCode.IfPlayerHasEffect(MarkEvent.Show, GameIds.LeagueRuneEffect)));
        Assert.Contains(offered, i => i.SameAs(EventCode.IfFlag(MarkEvent.Show, false, spot.BossDefeatedFlag)));
    }

    [Theory]
    [MemberData(nameof(Spots))]
    public void It_only_ever_starts_over_and_does_so_on_rest(string map)
    {
        var built = MarkEvent.Build(Spot(map));

        Assert.Equal(MarkEvent.RestartOnRest, built.RestBehavior);
        Assert.Empty(built.Parameters);
        var ends = built.Instructions.Where(i => EventCode.Ends.Contains((i.Bank, i.Id))).ToList();
        Assert.True(Assert.Single(ends).SameAs(EventCode.Restart()));
        Assert.True(built.Instructions[^1].SameAs(EventCode.Restart()));
        Assert.True(built.Instructions[0].SameAs(EventCode.WaitFrames(MarkEvent.SettleFrames)));
    }

    private static SummonSpot Spot(string map) => SummonSpot.All.Single(s => s.Map == map);

    /// <summary>The conditions an event registers in <paramref name="group"/>: the group is their first argument byte.</summary>
    private static IEnumerable<EmevdInstruction> Registered(IEnumerable<EmevdInstruction> instructions, sbyte group) =>
        instructions.Where(i => i.Bank is >= 0 and < 1000 && i.Arguments.Length > 0 && unchecked((sbyte)i.Arguments.Span[0]) == group);

    private static EmevdInstruction Ungrouped(EmevdInstruction instruction)
    {
        var arguments = instruction.Arguments.ToArray();
        arguments[0] = 0;
        return instruction with { Arguments = arguments };
    }

    private static readonly IEqualityComparer<EmevdInstruction> Same =
        EqualityComparer<EmevdInstruction>.Create((a, b) => a is not null && b is not null && a.SameAs(b), i => HashCode.Combine(i.Bank, i.Id));
}
