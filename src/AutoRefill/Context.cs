using AutoRefill.Deployment;
using AutoRefill.Packaging;
using Bloodborne.Formats;

namespace AutoRefill;

/// <summary>Command-line values resolved against the workspace and <c>local.settings.json</c>.</summary>
internal sealed class Context
{
    private readonly Lazy<RefillItemList> _items;
    private readonly Lazy<Shadps4Settings> _shadps4 = new(() => Shadps4Settings.Load(Shadps4Settings.DefaultPath));

    /// <param name="itemsFile">An item list named on the command line: it must exist. Null: the workspace's, or the defaults.</param>
    private Context(Workspace workspace, LocalSettings settings, string? itemsFile)
    {
        Workspace = workspace;
        Settings = settings;
        _items = new Lazy<RefillItemList>(() =>
            itemsFile is not null ? RefillItemList.Load(itemsFile) : RefillItemList.LoadOrDefault(workspace.ItemsFile));
    }

    public Workspace Workspace { get; }

    public LocalSettings Settings { get; }

    public RefillItemList Items => _items.Value;

    /// <summary>Where <see cref="Items"/> comes from, for the console.</summary>
    public string ItemsOrigin => Items.SourceFile ?? $"liste par défaut ({Workspace.ItemsFile} absent)";

    public BbportLauncherSettings Launcher { get; } = BbportLauncherSettings.Load(BbportLauncherSettings.DefaultPath);

    /// <summary>Read only when detection needs it: a named folder never depends on shadPS4's settings.</summary>
    public Shadps4Settings Shadps4 => _shadps4.Value;

    public static Context Create(string? itemsFile)
    {
        var workspace = Workspace.Locate();
        return new Context(workspace, LocalSettings.Load(workspace.LocalSettingsFile), itemsFile);
    }

    /// <summary>The dump to read: named, else the game bbport's launcher plays, else the one shadPS4 lists.</summary>
    public GameInstall Game(string? gameDir) =>
        GameInstall.Open(gameDir ?? Settings.GameDir ?? Launcher.GameDir
            ?? Detect("Jeu", Shadps4Locator.Find(Shadps4), $"pas de jeu dans le launcher bbport, {Shadps4Locator.Searched(Shadps4)}", "--game", "gameDir"));

    public string BbportDir(string? dir) =>
        dir ?? Settings.BbportDir
        ?? Detect("bbport", BbportLocator.Find(Launcher, AppContext.BaseDirectory), BbportLocator.Searched(Launcher), "--dir", "bbportDir");

    /// <summary>
    /// Detected among shadPS4's own game folders only, never taken from <see cref="LocalSettings.GameDir"/> or bbport's
    /// launcher: bbport also loads <c>&lt;game&gt;-mods</c>, so a shadPS4 install on bbport's game would be active in bbport
    /// too and survive <c>uninstall bbport</c>.
    /// </summary>
    public string Shadps4GameDir(string? dir) =>
        dir ?? Settings.Shadps4GameDir
        ?? Detect("Jeu de shadPS4", Shadps4Locator.Find(Shadps4), Shadps4Locator.Searched(Shadps4), "--dir", "shadps4GameDir");

    public BuiltMod Build(GameInstall game, string? baseFile, string? outputFolder)
    {
        var mod = ModBuilder.Build(new BuildRequest(game, baseFile, Items, outputFolder ?? Workspace.OutputFolder));
        Console.WriteLine($"Objets : {ItemsOrigin}");
        Console.WriteLine($"Source : {mod.Manifest.FileFor(GamePaths.GameParam)!.Source}");
        foreach (var item in mod.Patch.Items)
        {
            var state = item.WasAutomatic ? "déjà automatique" : "recharge activée";
            Console.WriteLine($"  {item.Id,5}  {item.GameName,-26} max {item.InventoryMax,3} / stockage {item.StorageMax,3}  {state}");
        }

        Console.WriteLine($"Vérifié : seul le drapeau isAutoReplenish de ces {mod.Patch.Items.Count} objets diffère de la source.");
        return mod;
    }

    /// <summary>A folder found on this PC, said before it is used.</summary>
    private string Detect(string subject, IReadOnlyList<DetectedFolder> found, string searched, string option, string setting)
    {
        var folder = Detection.Single(found, subject, searched,
            $"Glisse le dossier sur le fichier .cmd, ou indique {option}, ou \"{setting}\" dans {Workspace.LocalSettingsFile}.");
        Console.WriteLine($"{subject} : {folder.Path} (détecté {folder.Origin})");
        return folder.Path;
    }
}
