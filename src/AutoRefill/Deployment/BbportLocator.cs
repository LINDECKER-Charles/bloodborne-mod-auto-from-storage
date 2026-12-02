namespace AutoRefill.Deployment;

/// <summary>
/// bbport is an archive unpacked anywhere and records no location of its own. Its launcher records the game it plays,
/// which usually lies inside or beside it: the game folder's ancestors and siblings are looked at (one folder listed,
/// never a drive), then the folders above this tool, for a release unpacked inside bbport.
/// </summary>
internal static class BbportLocator
{
    private static readonly EnumerationOptions Listing = new() { IgnoreInaccessible = true };

    /// <summary>A bbport folder: its launcher and the script that loads its mods.</summary>
    public static bool IsBbport(string dir) =>
        File.Exists(Path.Combine(dir, "Bloodborne.exe")) && File.Exists(Path.Combine(dir, "scripts", "mods.py"));

    public static IReadOnlyList<DetectedFolder> Find(BbportLauncherSettings launcher, string toolDirectory)
    {
        var nearGame = launcher.GameDir is { } game
            ? Ancestors(game).Concat(Siblings(game)).Select(dir => new DetectedFolder(dir, $"près de {game}, le jeu de son launcher"))
            : [];
        var aboveTool = Ancestors(toolDirectory).Select(dir => new DetectedFolder(dir, "au-dessus de l'outil"));
        return Detection.Keep(nearGame.Concat(aboveTool), IsBbport);
    }

    /// <summary>Where <see cref="Find"/> looked, said when it found nothing.</summary>
    public static string Searched(BbportLauncherSettings launcher) =>
        launcher.GameDir is { } game
            ? $"cherché près de {game}, le jeu de son launcher, et au-dessus de l'outil"
            : $"son launcher n'a pas encore de jeu dans {BbportLauncherSettings.DefaultPath}, et l'outil n'est pas dans un dossier bbport";

    private static IEnumerable<string> Ancestors(string dir)
    {
        for (var folder = new DirectoryInfo(FolderPath.Normalize(dir)); folder is not null; folder = folder.Parent)
        {
            yield return folder.FullName;
        }
    }

    private static IEnumerable<string> Siblings(string dir) =>
        Path.GetDirectoryName(FolderPath.Normalize(dir)) is { } parent && Directory.Exists(parent)
            ? Directory.EnumerateDirectories(parent, "*", Listing)
            : [];
}
