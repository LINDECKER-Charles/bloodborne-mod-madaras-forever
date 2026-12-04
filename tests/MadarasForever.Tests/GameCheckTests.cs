using Bloodborne.Formats;
using Bloodborne.Tests;
using MadarasForever.Events;

namespace MadarasForever.Tests;

/// <summary>The game check against the user's dumped game (skipped without one), and against copies of it altered in memory.</summary>
public sealed class GameCheckTests
{
    public static TheoryData<string> Spots => [.. SummonSpot.All.Select(s => s.Map)];

    [Fact]
    public void The_dumped_game_is_the_one_the_mod_was_made_for()
    {
        GameCheck.Check(TestGame.Require());
    }

    [Theory]
    [MemberData(nameof(Spots))]
    public void The_games_mark_refuses_the_League_master_and_drives_the_summon(string map)
    {
        var spot = SummonSpot.All.Single(s => s.Map == map);
        var events = GameCheck.ReadEvents(TestGame.Require(), spot.EventsPath);

        Assert.Empty(GameCheck.Problems(spot, events));
        Assert.Contains(GameCheck.GameMarkEvent(spot), i => i.SameAs(EventCode.IfFlag(MarkEvent.Show, false, GameIds.LeagueMasterFlag)));
        Assert.Contains(GameCheck.GameMarkEvent(spot), i => i.SameAs(EventCode.SetFlag(spot.MarkFlag, true)));
    }

    [Fact]
    public void A_mark_event_that_no_longer_refuses_the_League_master_is_refused()
    {
        var spot = SummonSpot.ForbiddenWoods;
        var events = GameCheck.ReadEvents(TestGame.Require(), spot.EventsPath);
        var mark = events.Find(spot.MarkEvent)!;
        var refusal = mark.Instructions.FindIndex(i => i.SameAs(EventCode.IfFlag(MarkEvent.Show, false, GameIds.LeagueMasterFlag)));
        Assert.True(refusal >= 0);

        mark.Instructions[refusal] = EventCode.IfFlag(MarkEvent.Show, true, GameIds.LeagueMasterFlag);

        Assert.Contains(GameCheck.Problems(spot, events), p => p.Contains($"{spot.MarkEvent} a changé", StringComparison.Ordinal));
    }

    [Fact]
    public void A_map_that_no_longer_starts_Madaras_summon_is_refused()
    {
        var spot = SummonSpot.HuntersNightmare;
        var events = GameCheck.ReadEvents(TestGame.Require(), spot.EventsPath);

        events.Find(0)!.Instructions.RemoveAll(i => i.Is(2000, 0) && BitConverter.ToInt32(i.Arguments.Span[4..]) == spot.SummonEvent && i.Arguments.Span[0] == spot.SummonSlot);

        Assert.Contains(GameCheck.Problems(spot, events), p => p.Contains("invocation de Madaras", StringComparison.Ordinal));
    }

    [Fact]
    public void Madaras_death_is_recorded_where_the_mod_reads_it()
    {
        var events = GameCheck.ReadEvents(TestGame.Require(), SummonSpot.ForbiddenWoods.EventsPath);

        Assert.Empty(GameCheck.MadarasDeathProblems(events));

        events.Events.RemoveAll(e => e.Id == GameIds.MadarasSlainEvent);
        Assert.NotEmpty(GameCheck.MadarasDeathProblems(events));
    }

    [Fact]
    public void Parameters_are_copied_into_the_started_instructions()
    {
        var started = new EmevdEvent(1, 0, [EventCode.SetFlag(0, true)], [new EmevdParameter(0, 0, 4, 4, 0)]);

        var instructions = GameCheck.Started(started, [0, 0, 0, 0, 0x9d, 0x1a, 0, 0]);

        Assert.True(Assert.Single(instructions!).SameAs(EventCode.SetFlag(6813, true)));
    }

    [Theory]
    [InlineData(1, 0, 0, 4)]
    [InlineData(0, 0, 6, 4)]
    [InlineData(0, 6, 0, 4)]
    public void Parameters_reaching_outside_their_arguments_are_refused(long instruction, long target, long source, int count)
    {
        var started = new EmevdEvent(1, 0, [EventCode.SetFlag(0, true)], [new EmevdParameter(instruction, target, source, count, 0)]);

        Assert.Null(GameCheck.Started(started, new byte[8]));
    }
}
