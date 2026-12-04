using Bloodborne.Formats;

namespace MadarasForever.Events;

/// <summary>
/// The event the mod adds beside the game's mark event of a <see cref="SummonSpot"/>. The game's event refuses the mark
/// to the League's master (<see cref="GameIds.LeagueMasterFlag"/>), a flag no New Game+ clears: once Valtr's quest is
/// over, Madaras can never be summoned again. This event offers the mark to the League's master instead, on the game's
/// other conditions, as long as Madaras is alive.
/// <para>
/// It drives the game's own mark (its flag and its effect), so the game's summon event brings Madaras in unchanged. The
/// two mark events never compete: the mod's waits while the game's can show the mark (the League's master is off), and
/// the game's, for the League's master, only switches the mark off once when it starts. The mod's lets it settle first,
/// and starts over whenever the mark is switched off under it.
/// </para>
/// </summary>
internal static class MarkEvent
{
    /// <summary>What resting at a lamp does to the event: it starts over, as the game's mark events do.</summary>
    public const uint RestartOnRest = 1;

    /// <summary>Frames left to the game's mark event, when a map loads or the player rests, to switch the mark off.</summary>
    public const int SettleFrames = 10;

    /// <summary>The condition group that shows the mark.</summary>
    public const sbyte Show = 1;

    /// <summary>The condition group that holds while the mark stays.</summary>
    public const sbyte Held = 2;

    /// <summary>The condition group that takes the mark away.</summary>
    public const sbyte Withdrawn = 3;

    public static EmevdEvent Build(SummonSpot spot)
    {
        ArgumentNullException.ThrowIfNull(spot);
        return new EmevdEvent(spot.EventId, RestartOnRest,
        [
            EventCode.WaitFrames(SettleFrames),
            .. Offered(Show, spot),
            EventCode.IfMultiplayerState(Show, GameIds.MarkMultiplayerState),
            EventCode.IfGroup(EventCode.Main, true, Show),
            EventCode.SetFlag(spot.MarkFlag, true),
            EventCode.ShowMapSfx(spot.MarkSfx),
            .. Offered(Held, spot),
            EventCode.IfFlag(Held, true, spot.MarkFlag),
            EventCode.IfMultiplayerState(Withdrawn, GameIds.MarkMultiplayerState),
            EventCode.IfGroup(Withdrawn, false, Held),
            EventCode.IfGroup(EventCode.Main, true, Withdrawn),
            EventCode.SetFlag(spot.MarkFlag, false),
            EventCode.HideMapSfx(spot.MarkSfx),
            EventCode.Restart(),
        ]);
    }

    /// <summary>
    /// Registers in <paramref name="group"/> the conditions of the mark: the game's own (<see cref="GameConditions"/>), then
    /// the League's master required where the game refuses it, Madaras alive, and no summon in his place.
    /// </summary>
    internal static IEnumerable<EmevdInstruction> Offered(sbyte group, SummonSpot spot) =>
    [
        .. GameConditions(group, spot),
        EventCode.IfFlag(group, true, GameIds.LeagueMasterFlag),
        EventCode.IfFlag(group, false, GameIds.MadarasSlainFlag),
        EventCode.IfFlag(group, false, spot.ExclusiveFlag),
    ];

    /// <summary>
    /// The conditions the mod keeps as the game's mark event registers them, in its order: the bell owned, Madaras
    /// neither summoned nor dismissed, the boss alive, room for a summon, and the League's rune worn.
    /// </summary>
    internal static IEnumerable<EmevdInstruction> GameConditions(sbyte group, SummonSpot spot) =>
    [
        EventCode.IfOwnsGoods(group, GameIds.OldHunterBell),
        EventCode.IfFlag(group, false, spot.SummonedFlag),
        EventCode.IfFlag(group, false, spot.DismissedFlag),
        EventCode.IfFlag(group, false, spot.BossDefeatedFlag),
        EventCode.IfClientCount(group, GameIds.SummonClientType, Comparison.Less, GameIds.SummonClientLimit),
        EventCode.IfPlayerHasEffect(group, GameIds.LeagueRuneEffect),
    ];
}
