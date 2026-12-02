using System.Text.Json;
using AutoRefill.Deployment;
using AutoRefill.Packaging;
using Bloodborne.Formats;

namespace AutoRefill.Tests;

public sealed class DetectionTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("bb-auto-refill-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void Bbport_is_found_above_the_game_its_launcher_plays()
    {
        var bbport = Bbport("BloodborneEmul");

        var found = BbportLocator.Find(Launcher(Folder("BloodborneEmul", "rom")), Tool());

        Assert.Equal([bbport], Paths(found));
    }

    [Fact]
    public void Bbport_is_found_beside_the_game_its_launcher_plays()
    {
        var bbport = Bbport("bbport");

        var found = BbportLocator.Find(Launcher(Folder("CUSA03173")), Tool());

        Assert.Equal([bbport], Paths(found));
    }

    [Fact]
    public void Bbport_is_found_above_the_tool_unpacked_inside_it()
    {
        var bbport = Bbport("bbport");

        var found = BbportLocator.Find(BbportLauncherSettings.Defaults, Folder("bbport", "bb-auto-refill-1.0.0-win-x64"));

        Assert.Equal([bbport], Paths(found));
    }

    [Fact]
    public void A_folder_without_bbports_mod_loader_is_not_bbport()
    {
        File.WriteAllText(Path.Combine(Folder("bbport"), "Bloodborne.exe"), string.Empty);

        Assert.Empty(BbportLocator.Find(Launcher(Folder("CUSA03173")), Tool()));
    }

    [Fact]
    public void Nothing_found_stops_the_tool_and_says_where_it_looked()
    {
        var launcher = Launcher(Folder("CUSA03173"));

        var error = Assert.Throws<ModException>(() =>
            Detection.Single(BbportLocator.Find(launcher, Tool()), "bbport", BbportLocator.Searched(launcher), "Indique --dir."));

        Assert.Contains("introuvable", error.Message, StringComparison.Ordinal);
        Assert.Contains("CUSA03173", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Two_candidates_stop_the_tool_instead_of_picking_one()
    {
        var bbport = Bbport("bbport");
        var older = Bbport("bbport-old");
        var found = BbportLocator.Find(Launcher(Folder("CUSA03173")), Tool());

        var error = Assert.Throws<ModException>(() => Detection.Single(found, "bbport", "-", "Indique --dir."));

        Assert.Contains(bbport, error.Message, StringComparison.Ordinal);
        Assert.Contains(older, error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_folder_found_twice_is_one_candidate()
    {
        var bbport = Bbport("bbport");

        var found = BbportLocator.Find(Launcher(Folder("bbport", "rom")), Folder("bbport", "tools"));

        Assert.Equal([bbport], Paths(found));
    }

    [Fact]
    public void Shadps4s_bloodborne_is_found_the_way_its_launcher_scans_its_game_folders()
    {
        var nested = Game(bloodborne: true, "Games", "PS4", "CUSA03173");
        var deepest = Game(bloodborne: true, "Games", "a", "b", "c", "d", "CUSA00900");
        Game(bloodborne: true, "Games", "PS4", "CUSA03173-UPDATE");
        Game(bloodborne: true, "Games", "a", "b", "c", "d", "e", "CUSA00207");
        Game(bloodborne: false, "Games", "CUSA01234");
        Game(bloodborne: true, "Disabled", "CUSA03023");
        var settings = Shadps4Settings.Load(Shadps4Config((Folder("Games"), true), (Folder("Disabled"), false)));

        var found = Shadps4Locator.Find(settings);

        Assert.Equal(new[] { nested, deepest }.Order(), Paths(found).Order());
    }

    [Fact]
    public void Shadps4_settings_without_a_readable_config_list_no_game_folder()
    {
        var invalid = Path.Combine(_root, "config.json");
        File.WriteAllText(invalid, "{ not json");

        Assert.Empty(Shadps4Settings.Load(Path.Combine(_root, "missing.json")).InstallDirs);
        Assert.Empty(Shadps4Settings.Load(invalid).InstallDirs);
    }

    private string Folder(params string[] parts)
    {
        var path = Path.Combine([_root, .. parts]);
        Directory.CreateDirectory(path);
        return FolderPath.Normalize(path);
    }

    private string Bbport(string name)
    {
        var root = Folder(name);
        Directory.CreateDirectory(Path.Combine(root, "scripts"));
        File.WriteAllText(Path.Combine(root, "Bloodborne.exe"), string.Empty);
        File.WriteAllText(Path.Combine(root, "scripts", "mods.py"), string.Empty);
        return root;
    }

    /// <summary>A game as shadPS4 recognizes one; Bloodborne holds the file the mod patches.</summary>
    private string Game(bool bloodborne, params string[] parts)
    {
        var root = Folder(parts);
        Directory.CreateDirectory(Path.Combine(root, "sce_sys"));
        File.WriteAllText(Path.Combine(root, "sce_sys", "param.sfo"), string.Empty);
        File.WriteAllText(Path.Combine(root, "eboot.bin"), string.Empty);
        if (bloodborne)
        {
            var param = ModLayout.DataFile(root, GamePaths.GameParam);
            Directory.CreateDirectory(Path.GetDirectoryName(param)!);
            File.WriteAllBytes(param, [1]);
        }

        return root;
    }

    /// <summary>A folder holding no bbport, as the tool's folder.</summary>
    private string Tool() => Folder("Downloads", "bb-auto-refill-1.0.0-win-x64");

    private BbportLauncherSettings Launcher(string gameDir)
    {
        var settings = Path.Combine(_root, "launcher-settings.json");
        File.WriteAllText(settings, JsonSerializer.Serialize(new Dictionary<string, object> { ["game_dir"] = gameDir, ["mods_dir"] = "" }));
        return BbportLauncherSettings.Load(settings);
    }

    private string Shadps4Config(params (string Path, bool Enabled)[] installDirs)
    {
        var config = Path.Combine(_root, "shadPS4-config.json");
        var entries = installDirs.Select(dir => new Dictionary<string, object> { ["path"] = dir.Path, ["enabled"] = dir.Enabled });
        File.WriteAllText(config, JsonSerializer.Serialize(new { General = new { install_dirs = entries, home_dir = "" } }));
        return config;
    }

    private static IEnumerable<string> Paths(IReadOnlyList<DetectedFolder> found) => found.Select(folder => folder.Path);
}
