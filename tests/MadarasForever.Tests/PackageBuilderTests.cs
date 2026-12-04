using Bloodborne.Formats;
using Bloodborne.Modding;
using Bloodborne.Modding.Merging;
using Bloodborne.Tests;
using MadarasForever.Events;
using MadarasForever.Packaging;

namespace MadarasForever.Tests;

/// <summary>Builds from the user's dumped game; skipped without one (no game file is ever part of the repository).</summary>
public sealed class PackageBuilderTests : IDisposable
{
    private readonly DirectoryInfo _out = Directory.CreateTempSubdirectory("bb-madaras-forever-tests-");

    public void Dispose() => _out.Delete(recursive: true);

    [Fact]
    public void The_package_loads_as_the_merger_reads_it()
    {
        var package = ModPackage.Load(PackageBuilder.Build(TestGame.Require(), _out.FullName));

        Assert.Equal(ModIds.PackageId, package.Id);
        Assert.Equal(PackageBuilder.Version, package.Manifest.Version);
        Assert.Empty(package.Manifest.Reserves.EventFlags);
        Assert.Equal(ModIds.Events, package.Manifest.Reserves.Events);
        Assert.Equal(
            SummonSpot.All.Select(s => (s.EventsPath, PackageBuilder.FragmentPath(s))),
            package.Manifest.Patches.Select(p => Assert.IsType<EmevdPatch>(p)).Select(p => (p.GamePath, p.Fragment)));
    }

    [Fact]
    public void Each_fragment_holds_the_start_line_and_the_mark_event_only()
    {
        var folder = PackageBuilder.Build(TestGame.Require(), _out.FullName);

        foreach (var spot in SummonSpot.All)
        {
            var fragment = Emevd.Read(File.ReadAllBytes(Path.Combine(folder, PackageBuilder.FragmentPath(spot))));

            Assert.Equal([0L, spot.EventId], fragment.Events.Select(e => e.Id));
            var start = Assert.Single(fragment.Find(0)!.Instructions);
            Assert.True(start.SameAs(EventCode.Start(0, spot.EventId, 0)));
            Assert.DoesNotContain((start.Bank, start.Id), EventCode.Ends);
            AssertSameEvent(MarkEvent.Build(spot), fragment.Find(spot.EventId)!);
        }
    }

    [Fact]
    public void The_merge_adds_the_mark_event_to_each_map_and_keeps_the_games()
    {
        var game = TestGame.Require();
        var package = ModPackage.Load(PackageBuilder.Build(game, _out.FullName));

        var merged = Merger.Merge([package], new DumpBases(game));

        Assert.Equal(SummonSpot.All.Select(s => s.EventsPath).Order(), merged.Files.Keys.Order());
        foreach (var spot in SummonSpot.All)
        {
            var original = GameCheck.ReadEvents(game, spot.EventsPath);
            var events = Emevd.Read(Dcx.Decompress(merged.Files[spot.EventsPath]).Body);

            Assert.Equal([.. original.Events.Select(e => e.Id), spot.EventId], events.Events.Select(e => e.Id));
            Assert.True(events.Find(0)!.Instructions[^1].SameAs(EventCode.Start(0, spot.EventId, 0)));
            Assert.Equal(original.Find(0)!.Instructions.Count + 1, events.Find(0)!.Instructions.Count);
            AssertSameEvent(MarkEvent.Build(spot), events.Find(spot.EventId)!);
            Assert.Empty(GameCheck.Problems(spot, events));
        }
    }

    [Fact]
    public void Rebuilding_replaces_the_package_but_never_a_foreign_folder()
    {
        var game = TestGame.Require();
        var folder = PackageBuilder.Build(game, _out.FullName);

        Assert.Equal(folder, PackageBuilder.Build(game, _out.FullName));

        Directory.Delete(folder, recursive: true);
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "notes.txt"), "à l'utilisateur");
        Assert.Throws<ModException>(() => PackageBuilder.Build(game, _out.FullName));
        Assert.True(File.Exists(Path.Combine(folder, "notes.txt")));
    }

    private static void AssertSameEvent(EmevdEvent expected, EmevdEvent actual)
    {
        Assert.Equal(expected.RestBehavior, actual.RestBehavior);
        Assert.Empty(actual.Parameters);
        Assert.Equal(expected.Instructions.Count, actual.Instructions.Count);
        Assert.All(expected.Instructions.Zip(actual.Instructions), pair => Assert.True(pair.First.SameAs(pair.Second), pair.Second.ToString()));
    }

    /// <summary>The dumped game alone as the merge's base, without bbport's layers or other mods.</summary>
    private sealed class DumpBases(GameInstall game) : IBaseFiles
    {
        public BaseFile? Find(string gamePath) =>
            game.Resolve(gamePath) is var path && File.Exists(path) ? new BaseFile(gamePath, "jeu", path) : null;
    }
}
