namespace MadarasForever.Events;

/// <summary>
/// A place where the game lets the player ring the Old Hunter Bell to summon the Younger Madaras Twin, as its map's
/// event 0 sets it up with two of the map's events: the <b>mark</b> event shows the mark and raises
/// <see cref="MarkFlag"/>, and the <b>summon</b> event brings Madaras in when the player rings the bell while that flag is
/// on. The mod adds <see cref="EventId"/> beside them.
/// </summary>
/// <param name="Map">The map, as its files are named (<c>m27_00_00_00</c>).</param>
/// <param name="Place">The map's name, for messages.</param>
/// <param name="MarkEvent">The game's mark event, started with slot <see cref="MarkSlot"/>.</param>
/// <param name="MarkSlot">The slot the game's event 0 starts <see cref="MarkEvent"/> in.</param>
/// <param name="MarkFlag">On while the summon is offered: the summon event waits for it.</param>
/// <param name="MarkSfx">The map's effect entity that draws the mark.</param>
/// <param name="SummonedFlag">On while Madaras is summoned.</param>
/// <param name="DismissedFlag">On once Madaras was dismissed or died as a summon.</param>
/// <param name="BossDefeatedFlag">On once the boss he helps against is dead.</param>
/// <param name="ExclusiveFlag">A summon that takes Madaras' place while on (6001: a flag the game keeps off).</param>
/// <param name="SummonEvent">The game's summon event, started with slot <see cref="SummonSlot"/>.</param>
/// <param name="SummonSlot">The slot the game's event 0 starts <see cref="SummonEvent"/> in.</param>
/// <param name="Madaras">Madaras' entity in the map.</param>
/// <param name="SummonPoint">Where Madaras appears.</param>
/// <param name="ActionButton">ActionButtonParam of the bell's prompt.</param>
/// <param name="EventId">The mod's event in the map's file, in the mod's reservations.</param>
internal sealed record SummonSpot(
    string Map,
    string Place,
    int MarkEvent,
    int MarkSlot,
    int MarkFlag,
    int MarkSfx,
    int SummonedFlag,
    int DismissedFlag,
    int BossDefeatedFlag,
    int ExclusiveFlag,
    int SummonEvent,
    int SummonSlot,
    int Madaras,
    int SummonPoint,
    int ActionButton,
    long EventId)
{
    /// <summary>The Forbidden Woods (m27): also where Valtr's quest ends and where Madaras can turn hostile.</summary>
    public static SummonSpot ForbiddenWoods { get; } = new(
        "m27_00_00_00", "Forbidden Woods", 12704401, 0, 12704441, 2703911, 12704421, 12704431, 12701800, 6001,
        12704410, 1, 2700921, 2702913, 10565, ModIds.ForbiddenWoodsEvents.First);

    /// <summary>Byrgenwerth (m32). Madaras is not offered while Mensis Scholar Damian is summoned (13204420).</summary>
    public static SummonSpot Byrgenwerth { get; } = new(
        "m32_00_00_00", "Byrgenwerth", 13204401, 0, 13204441, 3203911, 13204421, 13204431, 13201800, 13204420,
        13204410, 1, 3200911, 3202913, 10565, ModIds.ByrgenwerthEvents.First);

    /// <summary>The Hunter's Nightmare (m34, The Old Hunters). Madaras is not offered while Henriett is summoned (13404421).</summary>
    public static SummonSpot HuntersNightmare { get; } = new(
        "m34_00_00_00", "Hunter's Nightmare", 13404404, 0, 13404444, 3403914, 13404424, 13404434, 13401800, 13404421,
        13404410, 4, 3400924, 3402924, 10565, ModIds.HuntersNightmareEvents.First);

    /// <summary>Every place the game offers Madaras' summon, read from all the event files of the game.</summary>
    public static IReadOnlyList<SummonSpot> All { get; } = [ForbiddenWoods, Byrgenwerth, HuntersNightmare];

    /// <summary>The map's event file, under <c>dvdroot_ps4</c>.</summary>
    public string EventsPath => $"event/{Map}.emevd.dcx";
}
