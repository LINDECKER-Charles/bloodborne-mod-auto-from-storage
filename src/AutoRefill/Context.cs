using AutoRefill.Deployment;
using AutoRefill.Packaging;
using Bloodborne.Formats;

namespace AutoRefill;

/// <summary>Command-line values resolved against the workspace and <c>local.settings.json</c>.</summary>
internal sealed class Context
{
    private readonly Lazy<RefillItemList> _items;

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

    public static Context Create(string? itemsFile)
    {
        var workspace = Workspace.Locate();
        return new Context(workspace, LocalSettings.Load(workspace.LocalSettingsFile), itemsFile);
    }

    public GameInstall Game(string? gameDir) =>
        GameInstall.Open(gameDir ?? Settings.GameDir ?? Launcher.GameDir ?? throw Missing("--game", "gameDir"));

    public string BbportDir(string? dir) => dir ?? Settings.BbportDir ?? throw Missing("--dir", "bbportDir");

    /// <summary>
    /// No fallback to <see cref="LocalSettings.GameDir"/>: bbport also loads <c>&lt;game&gt;-mods</c>, so a shadPS4 install
    /// on bbport's game would be active in bbport too and survive <c>uninstall bbport</c>. The folder must be named.
    /// </summary>
    public string Shadps4GameDir(string? dir) => dir ?? Settings.Shadps4GameDir ?? throw Missing("--dir", "shadps4GameDir");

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

    private ModException Missing(string option, string setting) =>
        new($"Indique {option}, ou \"{setting}\" dans {Workspace.LocalSettingsFile}.");
}
