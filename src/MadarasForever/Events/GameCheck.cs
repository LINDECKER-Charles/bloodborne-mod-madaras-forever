using Bloodborne.Formats;

namespace MadarasForever.Events;

/// <summary>
/// Verifies, before anything is written, that the game is the one the mark event was made for: each spot's mark and
/// summon events started as <see cref="SummonSpot"/> says, the game's mark event as the mod mirrors it (refusing the
/// League's master), and the death of Madaras recorded where <see cref="GameIds.MadarasSlainFlag"/> reads it. Another
/// version of the game, or a mod that changed these events, is refused rather than guessed at.
/// </summary>
internal static class GameCheck
{
    /// <summary>Bytes of <c>2000:0</c> before the started event's own arguments: the slot and the event's ID.</summary>
    private const int StartHeaderSize = 8;

    /// <exception cref="ModException">Something differs; every difference is listed.</exception>
    public static void Check(GameInstall game)
    {
        ArgumentNullException.ThrowIfNull(game);
        var problems = new List<string>();
        foreach (var spot in SummonSpot.All)
        {
            var events = ReadEvents(game, spot.EventsPath);
            problems.AddRange(Problems(spot, events));
            if (spot == SummonSpot.ForbiddenWoods)
            {
                problems.AddRange(MadarasDeathProblems(events));
            }
        }

        if (problems.Count > 0)
        {
            throw new ModException(
                $"Le jeu ne correspond pas à celui pour lequel le mod est fait (Bloodborne 1.09), rien n'est écrit :{Environment.NewLine}  " +
                string.Join($"{Environment.NewLine}  ", problems));
        }
    }

    internal static Emevd ReadEvents(GameInstall game, string gamePath) =>
        Emevd.Read(Dcx.Decompress(File.ReadAllBytes(game.Resolve(gamePath))).Body);

    /// <summary>What differs, in a map's events, from what the mod expects of <paramref name="spot"/>.</summary>
    internal static IReadOnlyList<string> Problems(SummonSpot spot, Emevd events)
    {
        ArgumentNullException.ThrowIfNull(spot);
        ArgumentNullException.ThrowIfNull(events);
        var where = $"{spot.Place} ({spot.EventsPath})";
        if (events.Find(0) is not { } constructor)
        {
            return [$"{where} : pas d'événement 0."];
        }

        var problems = new List<string>();
        var summonStart = EventCode.Start(spot.SummonSlot, spot.SummonEvent, GameIds.MadarasSummonType, spot.Madaras, spot.SummonPoint,
            spot.SummonedFlag, spot.DismissedFlag, spot.MarkFlag, spot.BossDefeatedFlag, spot.ActionButton);
        if (!constructor.Instructions.Any(summonStart.SameAs))
        {
            problems.Add($"{where} : l'événement 0 ne lance plus l'invocation de Madaras ({summonStart}).");
        }

        var markStart = EventCode.Start(spot.MarkSlot, spot.MarkEvent, spot.MarkFlag, spot.MarkSfx, spot.SummonedFlag, spot.DismissedFlag,
            spot.BossDefeatedFlag, spot.ExclusiveFlag);
        if (!constructor.Instructions.Any(markStart.SameAs))
        {
            problems.Add($"{where} : l'événement 0 ne lance plus la marque de Madaras ({markStart}).");
        }
        else if (events.Find(spot.MarkEvent) is not { } mark)
        {
            problems.Add($"{where} : l'événement {spot.MarkEvent} (marque de Madaras) n'existe plus.");
        }
        else if (mark.RestBehavior != MarkEvent.RestartOnRest)
        {
            problems.Add($"{where} : l'événement {spot.MarkEvent} ne repart plus au repos.");
        }
        else if (Started(mark, markStart.Arguments.Span[StartHeaderSize..]) is not { } instructions)
        {
            problems.Add($"{where} : les paramètres de l'événement {spot.MarkEvent} ne correspondent plus à ses instructions.");
        }
        else if (FirstDifference(instructions, GameMarkEvent(spot)) is { } difference)
        {
            problems.Add($"{where} : l'événement {spot.MarkEvent} a changé ({difference}).");
        }

        return problems;
    }

    /// <summary>What differs from the death of Madaras as <see cref="GameIds.MadarasSlainEvent"/> records it.</summary>
    internal static IReadOnlyList<string> MadarasDeathProblems(Emevd forbiddenWoods)
    {
        ArgumentNullException.ThrowIfNull(forbiddenWoods);
        var where = $"{SummonSpot.ForbiddenWoods.Place} ({SummonSpot.ForbiddenWoods.EventsPath})";
        if (forbiddenWoods.Find(GameIds.MadarasSlainEvent) is not { } slain)
        {
            return [$"{where} : l'événement {GameIds.MadarasSlainEvent} (mort de Madaras) n'existe plus."];
        }

        var problems = new List<string>();
        if (forbiddenWoods.Find(0)?.Instructions.Any(EventCode.Start(0, GameIds.MadarasSlainEvent, 0).SameAs) != true)
        {
            problems.Add($"{where} : l'événement 0 ne lance plus l'événement {GameIds.MadarasSlainEvent} (mort de Madaras).");
        }

        // Its own flag tells Madaras is dead only if the event never restarts and keeps him dead once it ran to its end.
        if (slain.RestBehavior != 0 || slain.Instructions.Count == 0 || !slain.Instructions[0].SameAs(EventCode.GotoIfDone(0)))
        {
            problems.Add($"{where} : l'événement {GameIds.MadarasSlainEvent} ne garde plus Madaras mort une fois fini.");
        }

        foreach (var expected in new[] { EventCode.IfCharacterDead(1, GameIds.HostileMadaras), EventCode.AwardLot(GameIds.MadarasWhistleLot) })
        {
            if (!slain.Instructions.Any(expected.SameAs))
            {
                problems.Add($"{where} : l'événement {GameIds.MadarasSlainEvent} n'a plus {expected}.");
            }
        }

        return problems;
    }

    /// <summary>
    /// The game's mark event, as it runs once started for <paramref name="spot"/>: it shows the mark on the game's
    /// conditions, the League's master refused, and takes it away when they no longer hold.
    /// </summary>
    internal static IReadOnlyList<EmevdInstruction> GameMarkEvent(SummonSpot spot) =>
    [
        EventCode.GotoIfFlag(0, true, spot.MarkFlag),
        EventCode.SetFlag(spot.MarkFlag, false),
        EventCode.HideMapSfx(spot.MarkSfx),
        .. GameOffered(MarkEvent.Show, -1, spot),
        EventCode.IfMultiplayerState(MarkEvent.Show, GameIds.MarkMultiplayerState),
        EventCode.IfGroup(EventCode.Main, true, MarkEvent.Show),
        EventCode.Label(0),
        EventCode.SetFlag(spot.MarkFlag, true),
        EventCode.ShowMapSfx(spot.MarkSfx),
        .. GameOffered(MarkEvent.Held, -3, spot),
        EventCode.IfMultiplayerState(MarkEvent.Withdrawn, GameIds.MarkMultiplayerState),
        EventCode.IfGroup(MarkEvent.Withdrawn, false, MarkEvent.Held),
        EventCode.IfGroup(EventCode.Main, true, MarkEvent.Withdrawn),
        EventCode.SetFlag(spot.MarkFlag, false),
        EventCode.HideMapSfx(spot.MarkSfx),
        EventCode.Restart(),
    ];

    /// <summary>
    /// The instructions of <paramref name="started"/> once its parameters copied <paramref name="arguments"/> into them;
    /// <see langword="null"/> when a parameter reaches outside of them.
    /// </summary>
    internal static IReadOnlyList<EmevdInstruction>? Started(EmevdEvent started, ReadOnlySpan<byte> arguments)
    {
        var bodies = started.Instructions.Select(i => i.Arguments.ToArray()).ToList();
        foreach (var parameter in started.Parameters)
        {
            if (parameter.InstructionIndex < 0 || parameter.InstructionIndex >= bodies.Count || parameter.ByteCount < 0 ||
                parameter.SourceStartByte < 0 || parameter.SourceStartByte + parameter.ByteCount > arguments.Length)
            {
                return null;
            }

            var body = bodies[(int)parameter.InstructionIndex];
            if (parameter.TargetStartByte < 0 || parameter.TargetStartByte + parameter.ByteCount > body.Length)
            {
                return null;
            }

            arguments.Slice((int)parameter.SourceStartByte, parameter.ByteCount).CopyTo(body.AsSpan((int)parameter.TargetStartByte));
        }

        return [.. started.Instructions.Select((instruction, index) => instruction with { Arguments = bodies[index] })];
    }

    /// <summary>
    /// The game's mark event registers in a group <paramref name="group"/> the conditions the mod keeps, the League's
    /// master refused, and in an OR group of its own the summon that takes Madaras' place.
    /// </summary>
    private static IEnumerable<EmevdInstruction> GameOffered(sbyte group, sbyte orGroup, SummonSpot spot) =>
    [
        .. MarkEvent.GameConditions(group, spot),
        EventCode.IfFlag(group, false, GameIds.LeagueMasterFlag),
        EventCode.IfFlag(orGroup, false, spot.ExclusiveFlag),
        EventCode.IfGroup(group, true, orGroup),
    ];

    private static string? FirstDifference(IReadOnlyList<EmevdInstruction> actual, IReadOnlyList<EmevdInstruction> expected)
    {
        for (var index = 0; index < Math.Max(actual.Count, expected.Count); index++)
        {
            var found = index < actual.Count ? actual[index] : null;
            var wanted = index < expected.Count ? expected[index] : null;
            if (found is null || wanted is null || !found.SameAs(wanted))
            {
                return $"ligne {index} : {found?.ToString() ?? "absente"} au lieu de {wanted?.ToString() ?? "rien"}";
            }
        }

        return null;
    }
}
