using Bloodborne.Modding;

namespace MadarasForever;

/// <summary>
/// The identifiers this mod owns, as registered for <c>madaras-forever</c> in the bbmod registry
/// (<c>lib/bloodborne-formats/docs/bbmod/REGISTRE.md</c>): a ten of events in each map file it adds to, each free in the
/// game. The mod owns no event flag: it writes only the game's own mark flags, as the game's mark events do.
/// </summary>
internal static class ModIds
{
    public const string PackageId = "madaras-forever";

    /// <summary>Events added to <c>event/m27_00_00_00.emevd.dcx</c>.</summary>
    public static readonly IdRange ForbiddenWoodsEvents = new(12709990, 12709999);

    /// <summary>Events added to <c>event/m32_00_00_00.emevd.dcx</c>.</summary>
    public static readonly IdRange ByrgenwerthEvents = new(13209990, 13209999);

    /// <summary>Events added to <c>event/m34_00_00_00.emevd.dcx</c>.</summary>
    public static readonly IdRange HuntersNightmareEvents = new(13409990, 13409999);

    public static IReadOnlyList<IdRange> Events { get; } = [ForbiddenWoodsEvents, ByrgenwerthEvents, HuntersNightmareEvents];

    public static Reservations Reservations { get; } = new([], Events, []);
}
