using AutoRefill.Deployment;
using AutoRefill.Packaging;
using AutoRefill.Patching;
using Bloodborne.Formats;

namespace AutoRefill.Tests;

public sealed class DeploymentTests : IDisposable
{
    /// <summary>A second game file, for installs of several files: earlier builds also placed this one.</summary>
    private const string ExtraFile = GamePaths.CommonEvents;

    private readonly string _root = Directory.CreateTempSubdirectory("bb-auto-refill-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void Shadps4_install_puts_the_mod_files_in_the_mods_overlay_and_uninstall_removes_them()
    {
        var game = Game();

        var installed = Shadps4Deployer.Install(Mod([1, 2, 3], extra: [8]), game, BbportLauncherSettings.Defaults, force: false);

        Assert.Equal(game.ModsRoot, installed.Location);
        Assert.Equal([1, 2, 3], File.ReadAllBytes(ModLayout.DataFile(game.ModsRoot, GamePaths.GameParam)));
        Assert.Equal([8], File.ReadAllBytes(ModLayout.DataFile(game.ModsRoot, ExtraFile)));
        Shadps4Deployer.Install(Mod([4, 5], extra: [9]), game, BbportLauncherSettings.Defaults, force: false); // ours: replaced without --force
        Assert.Equal([4, 5], File.ReadAllBytes(ModLayout.DataFile(game.ModsRoot, GamePaths.GameParam)));
        Assert.Equal([9], File.ReadAllBytes(ModLayout.DataFile(game.ModsRoot, ExtraFile)));

        Shadps4Deployer.Uninstall(game);

        Assert.False(Directory.Exists(game.ModsRoot));
    }

    [Fact]
    public void Shadps4_install_removes_a_file_the_previous_install_placed_and_this_one_lacks()
    {
        var game = Game();
        Shadps4Deployer.Install(Mod([1], extra: [8]), game, BbportLauncherSettings.Defaults, force: false);

        Shadps4Deployer.Install(Mod([2]), game, BbportLauncherSettings.Defaults, force: false);

        Assert.False(File.Exists(ModLayout.DataFile(game.ModsRoot, ExtraFile)));
        Assert.False(Directory.Exists(Path.Combine(game.ModsRoot, GamePaths.DataFolder, "event")));
        Assert.Equal([2], File.ReadAllBytes(ModLayout.DataFile(game.ModsRoot, GamePaths.GameParam)));
    }

    [Theory]
    [InlineData(GamePaths.GameParam)]
    [InlineData(ExtraFile)]
    public void Shadps4_install_keeps_another_mods_file_unless_forced(string gamePath)
    {
        var game = Game();
        var foreign = ModLayout.DataFile(game.ModsRoot, gamePath);
        Directory.CreateDirectory(Path.GetDirectoryName(foreign)!);
        File.WriteAllBytes(foreign, [9, 9]);

        Assert.Throws<ModException>(() => Shadps4Deployer.Install(Mod([1], extra: [2]), game, BbportLauncherSettings.Defaults, force: false));
        Assert.Throws<ModException>(() => Shadps4Deployer.Uninstall(game));
        Assert.Equal([9, 9], File.ReadAllBytes(foreign));

        Shadps4Deployer.Install(Mod([1], extra: [2]), game, BbportLauncherSettings.Defaults, force: true);
        Assert.NotEqual([9, 9], File.ReadAllBytes(foreign));
    }

    [Fact]
    public void Shadps4_uninstall_leaves_everything_when_one_of_its_files_was_replaced()
    {
        var game = Game();
        Shadps4Deployer.Install(Mod([1], extra: [2]), game, BbportLauncherSettings.Defaults, force: false);
        var extra = ModLayout.DataFile(game.ModsRoot, ExtraFile);
        File.WriteAllBytes(extra, [7]);

        Assert.Throws<ModException>(() => Shadps4Deployer.Uninstall(game));

        Assert.Equal([7], File.ReadAllBytes(extra));
        Assert.True(File.Exists(ModLayout.DataFile(game.ModsRoot, GamePaths.GameParam)));
    }

    [Fact]
    public void Shadps4_install_on_the_game_bbport_plays_warns_that_bbport_loads_it_too()
    {
        var game = Game();
        var launcher = BbportLauncherSettings.Defaults with { GameDir = game.Root + Path.DirectorySeparatorChar };

        var installed = Shadps4Deployer.Install(Mod([1]), game, launcher, force: false);

        Assert.Contains(installed.Warnings, w => w.Contains("bbport", StringComparison.Ordinal));
        Assert.Empty(Shadps4Deployer.Install(Mod([2]), game, BbportLauncherSettings.Defaults, force: false).Warnings);
    }

    [Fact]
    public void Bbport_install_adds_its_own_mod_folder_and_reports_what_overrides_it()
    {
        var bbport = Bbport("fov=60");
        var otherParams = OtherMod(bbport, "OtherParams", GamePaths.GameParam);
        OtherMod(bbport, "OtherExtra", ExtraFile);

        var installed = BbportDeployer.Install(Mod([1, 2], extra: [3]), bbport, BbportLauncherSettings.Defaults, game: null, force: false);

        Assert.Equal(Path.Combine(bbport, "mods", ModLayout.FolderName), installed.Location);
        Assert.Equal([1, 2], File.ReadAllBytes(ModLayout.DataFile(installed.Location, GamePaths.GameParam)));
        Assert.Equal([3], File.ReadAllBytes(ModLayout.DataFile(installed.Location, ExtraFile)));
        Assert.Contains(installed.Warnings, w => w.Contains("OtherParams", StringComparison.Ordinal) && w.Contains("--base", StringComparison.Ordinal));
        Assert.Contains(installed.Warnings, w => w.Contains("OtherExtra", StringComparison.Ordinal));
        Assert.Contains(installed.Warnings, w => w.Contains("fov=60", StringComparison.Ordinal));

        BbportDeployer.Uninstall(bbport, BbportLauncherSettings.Defaults);

        Assert.False(Directory.Exists(installed.Location));
        Assert.True(File.Exists(otherParams));
    }

    [Fact]
    public void Bbport_install_replaces_a_copy_made_before_the_manifest_listed_its_files()
    {
        var bbport = Bbport("fov=43");
        var previous = Path.Combine(bbport, "mods", ModLayout.FolderName);
        Directory.CreateDirectory(previous);
        File.WriteAllText(
            ModLayout.Manifest(previous),
            """{ "Mod": "AutoRefillFromStorage", "BuiltAt": "2026-12-02T12:32:00+00:00", "Source": "x", "SourceSha256": "a", "OutputSha256": "b", "Items": [1300] }""");

        var installed = BbportDeployer.Install(Mod([1], extra: [2]), bbport, BbportLauncherSettings.Defaults, game: null, force: false);

        Assert.Equal([2], File.ReadAllBytes(ModLayout.DataFile(installed.Location, ExtraFile)));
    }

    [Fact]
    public void A_manifest_with_properties_of_an_older_version_is_still_ours()
    {
        var bbport = Bbport("fov=43");
        var previous = Path.Combine(bbport, "mods", ModLayout.FolderName);
        Directory.CreateDirectory(previous);
        File.WriteAllText(
            ModLayout.Manifest(previous),
            """{ "Mod": "AutoRefillFromStorage", "BuiltAt": "2026-12-02T12:48:00+00:00", "Files": [], "Items": [1300], "RefillLeavingDream": true }""");

        Assert.NotNull(ModManifest.TryLoad(ModLayout.Manifest(previous)));
        BbportDeployer.Install(Mod([1]), bbport, BbportLauncherSettings.Defaults, game: null, force: false);
        BbportDeployer.Uninstall(bbport, BbportLauncherSettings.Defaults);
        Assert.False(Directory.Exists(previous));
    }

    [Fact]
    public void Bbport_install_refuses_a_folder_it_did_not_create()
    {
        var bbport = Bbport("fov=43");
        var foreign = Path.Combine(bbport, "mods", ModLayout.FolderName);
        Directory.CreateDirectory(foreign);

        Assert.Throws<ModException>(() => BbportDeployer.Install(Mod([1]), bbport, BbportLauncherSettings.Defaults, game: null, force: false));
        Assert.Throws<ModException>(() => BbportDeployer.Uninstall(bbport, BbportLauncherSettings.Defaults));
        Assert.True(Directory.Exists(foreign));
    }

    [Fact]
    public void Bbport_install_follows_the_launchers_mods_folder()
    {
        var bbport = Bbport("fov=43");
        var custom = Path.Combine(_root, "my-mods");
        var settings = Path.Combine(_root, "settings.json");
        File.WriteAllText(settings, $$"""{ "mods_dir": {{System.Text.Json.JsonSerializer.Serialize(custom)}}, "mods_enabled": false }""");
        var launcher = BbportLauncherSettings.Load(settings);

        var installed = BbportDeployer.Install(Mod([1]), bbport, launcher, game: null, force: false);

        Assert.Equal(Path.Combine(custom, ModLayout.FolderName), installed.Location);
        Assert.Contains(installed.Warnings, w => w.Contains("désactivés", StringComparison.Ordinal));
    }

    [Fact]
    public void Bbport_install_needs_a_bbport_folder()
    {
        Assert.Throws<ModException>(() => BbportDeployer.Install(Mod([1]), _root, BbportLauncherSettings.Defaults, game: null, force: false));
    }

    private GameInstall Game()
    {
        var root = Path.Combine(_root, "CUSA03173");
        Directory.CreateDirectory(Path.Combine(root, GamePaths.DataFolder));
        return GameInstall.Open(root);
    }

    private string Bbport(string ini)
    {
        var root = Path.Combine(_root, "bbport");
        Directory.CreateDirectory(Path.Combine(root, "scripts"));
        Directory.CreateDirectory(Path.Combine(root, "mods"));
        File.WriteAllText(Path.Combine(root, "Bloodborne.exe"), string.Empty);
        File.WriteAllText(Path.Combine(root, "scripts", "mods.py"), string.Empty);
        File.WriteAllText(Path.Combine(root, "bbport.ini"), ini);
        return root;
    }

    private static string OtherMod(string bbport, string name, string gamePath)
    {
        var file = ModLayout.DataFile(Path.Combine(bbport, "mods", name), gamePath);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllBytes(file, [7]);
        return file;
    }

    /// <summary>A built mod whose files hold <paramref name="param"/> and <paramref name="extra"/>: deployment never parses them.</summary>
    private BuiltMod Mod(byte[] param, byte[]? extra = null)
    {
        var root = Path.Combine(_root, "out", Guid.NewGuid().ToString("N"), ModLayout.FolderName);
        var files = new List<(string GamePath, byte[] Content)> { (GamePaths.GameParam, param) };
        if (extra is not null)
        {
            files.Add((ExtraFile, extra));
        }

        var manifest = new ModManifest(
            ModLayout.FolderName,
            DateTimeOffset.UtcNow,
            [.. files.Select(f => new ModFile(f.GamePath, "test", "source", AutoRefillPatcher.Sha256(f.Content)))],
            [1300]);
        foreach (var (gamePath, content) in files)
        {
            AtomicFile.WriteAllBytes(ModLayout.DataFile(root, gamePath), content);
        }

        manifest.Save(ModLayout.Manifest(root));
        var paramHash = AutoRefillPatcher.Sha256(param);
        return new BuiltMod(root, manifest, new PatchResult(param, [], paramHash, paramHash));
    }
}
