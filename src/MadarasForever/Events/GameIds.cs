namespace MadarasForever.Events;

/// <summary>
/// Identifiers of the game (1.09) the mark relies on, read in its event files and params. <see cref="GameCheck"/>
/// verifies, before anything is written, that the game still uses them this way.
/// </summary>
internal static class GameIds
{
    /// <summary>Old Hunter Bell (goods 4312): the game offers an NPC summon only to a player who owns it.</summary>
    public const int OldHunterBell = 4312;

    /// <summary>
    /// Special effect the player has while the Impurity rune, the League's oath, is worn (GemeffectParam 2127001). Common
    /// event 6815 and every League summon test it.
    /// </summary>
    public const int LeagueRuneEffect = 6142;

    /// <summary>
    /// On once the player became the League's master: the Forbidden Woods' event 12700902 sets it when the Master's Iron
    /// Helm is taken from where Valtr stood. No event of the game sets it off, and the player saw it outlive New Game+.
    /// The game's own mark events of Madaras require it off.
    /// </summary>
    public const int LeagueMasterFlag = 6813;

    /// <summary>
    /// The Forbidden Woods' event that awards the Madaras Whistle when <see cref="HostileMadaras"/> dies. It starts by
    /// jumping over its body once it is over (1003:101 type 1) and does not restart: its own flag is then on from his
    /// death on. Read from its structure, not yet seen in game.
    /// </summary>
    public const int MadarasSlainEvent = 12700909;

    /// <summary>The flag that tells Madaras is dead: the one of <see cref="MadarasSlainEvent"/>.</summary>
    public const int MadarasSlainFlag = MadarasSlainEvent;

    /// <summary>
    /// The Madaras who turns on the player in the Forbidden Woods once Valtr's quest is over (event 12700910 enables
    /// him when the Master's Iron Helm is taken or Valtr is dead).
    /// </summary>
    public const int HostileMadaras = 2700930;

    /// <summary>Item lot <see cref="MadarasSlainEvent"/> awards: the Madaras Whistle (goods 2140).</summary>
    public const int MadarasWhistleLot = 43840;

    /// <summary>Client type the game counts before it offers a summon (3:29 of the game's mark events).</summary>
    public const byte SummonClientType = 0;

    /// <summary>The game offers a summon while fewer clients than this of <see cref="SummonClientType"/> are present.</summary>
    public const byte SummonClientLimit = 2;

    /// <summary>Multiplayer state in which the game's mark events show the mark and take it away.</summary>
    public const byte MarkMultiplayerState = 0;

    /// <summary>Summon type the game's summon events use for Madaras (2003:51).</summary>
    public const int MadarasSummonType = 5;
}
