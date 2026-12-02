namespace AutoRefill;

/// <summary>
/// The folder the tool works in: the repository, or the unzipped release folder that holds the executable. It holds
/// the item list (optional: built-in defaults without it), its reference, local settings and build output.
/// </summary>
internal sealed class Workspace
{
    private static readonly string Marker = Path.Combine("config", "auto-refill-items.json");

    private Workspace(string root) => Root = root;

    public string Root { get; }

    /// <summary>May not exist: the tool then uses <see cref="RefillItemList.Default"/>.</summary>
    public string ItemsFile => Path.Combine(Root, Marker);

    /// <summary>The keys of the item list and every item the mod accepts (<c>reference</c> command).</summary>
    public string ReferenceFile => Path.Combine(Root, "config", "README.txt");

    public string LocalSettingsFile => Path.Combine(Root, "local.settings.json");

    public string OutputFolder => Path.Combine(Root, "out");

    public static Workspace Locate() => Locate(Environment.CurrentDirectory, AppContext.BaseDirectory);

    /// <summary>
    /// The nearest folder holding the item list above <paramref name="currentDirectory"/>, else above
    /// <paramref name="toolDirectory"/>, else <paramref name="toolDirectory"/> itself (a release folder whose item list
    /// was removed).
    /// </summary>
    internal static Workspace Locate(string currentDirectory, string toolDirectory) =>
        new(FindUpwards(currentDirectory) ?? FindUpwards(toolDirectory) ?? Normalize(toolDirectory));

    private static string? FindUpwards(string start)
    {
        for (var dir = new DirectoryInfo(Normalize(start)); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, Marker)))
            {
                return dir.FullName;
            }
        }

        return null;
    }

    private static string Normalize(string directory) => Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory));
}
