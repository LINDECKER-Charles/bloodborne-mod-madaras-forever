using System.Reflection;
using Bloodborne.Formats;
using Bloodborne.Modding;
using MadarasForever.Events;

namespace MadarasForever.Packaging;

/// <summary>
/// Writes the mod as a bbmod package (<c>bbmod.json</c> and the files it cites): one EMEVD fragment per map that offers
/// Madaras' summon, never a whole game file. The merger adds them to the files the game loads, other mods included.
/// </summary>
internal static class PackageBuilder
{
    public const string Name = "Madaras forever";

    public static string Version { get; } =
        typeof(PackageBuilder).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0]
        ?? throw new InvalidOperationException("Version de l'outil introuvable.");

    /// <summary>The fragment of <paramref name="spot"/>'s map, relative to the package's folder.</summary>
    public static string FragmentPath(SummonSpot spot)
    {
        ArgumentNullException.ThrowIfNull(spot);
        return $"events/{spot.Map}.emevd";
    }

    /// <summary>Builds the package from <paramref name="game"/> into <c>&lt;outRoot&gt;/madaras-forever</c>, replaced if present.</summary>
    /// <returns>The package folder.</returns>
    /// <exception cref="ModException">The game is not the one the mod was made for, or the folder belongs to someone else.</exception>
    public static string Build(GameInstall game, string outRoot)
    {
        ArgumentNullException.ThrowIfNull(game);
        GameCheck.Check(game);

        var manifest = new ModManifest(
            BbmodStandard.Version,
            ModIds.PackageId,
            Name,
            Version,
            0,
            ModIds.Reservations,
            [.. SummonSpot.All.Select(spot => new EmevdPatch(spot.EventsPath, FragmentPath(spot)))]);

        return Write(outRoot, manifest, SummonSpot.All.ToDictionary(FragmentPath, spot => EventsFragment(game, spot)));
    }

    /// <summary>
    /// The EMEVD fragment of <paramref name="spot"/>'s map (standard § 4.2): event 0 starts the mod's mark event, which
    /// follows. The layout comes from the map's own file, whose events are dropped: the merger ignores the fragment's
    /// strings and linked files.
    /// </summary>
    internal static byte[] EventsFragment(GameInstall game, SummonSpot spot)
    {
        var template = GameCheck.ReadEvents(game, spot.EventsPath);
        template.Events.Clear();
        template.Events.Add(new EmevdEvent(0, 0, [EventCode.Start(0, spot.EventId, 0)]));
        template.Events.Add(MarkEvent.Build(spot));
        return template.Write();
    }

    private static string Write(string outRoot, ModManifest manifest, IReadOnlyDictionary<string, byte[]> files)
    {
        var folder = Path.GetFullPath(Path.Combine(outRoot, manifest.Id));
        var staging = folder + ".new";
        if (Directory.Exists(staging))
        {
            Directory.Delete(staging, recursive: true);
        }

        foreach (var (relative, data) in files)
        {
            var path = Path.Combine(staging, relative.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(path, data);
        }

        File.WriteAllText(Path.Combine(staging, BbmodStandard.ManifestFileName), manifest.ToJson());

        // The written package must load as the merger will load it: a manifest it refuses never leaves the staging folder.
        ModPackage.Load(staging);
        if (Directory.Exists(folder))
        {
            // Only a package of this mod is replaced: any other folder of that name is the user's.
            if (!IsOwnPackage(folder))
            {
                Directory.Delete(staging, recursive: true);
                throw new ModException($"{folder} existe et n'est pas un paquet {manifest.Id} : rien n'est remplacé.");
            }

            Directory.Delete(folder, recursive: true);
        }

        Directory.Move(staging, folder);
        return folder;
    }

    private static bool IsOwnPackage(string folder)
    {
        try
        {
            return ModPackage.Load(folder).Id == ModIds.PackageId;
        }
        catch (Exception e) when (e is BbmodException or IOException)
        {
            return false;
        }
    }
}
