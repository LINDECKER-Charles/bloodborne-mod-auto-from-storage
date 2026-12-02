using Bloodborne.Formats;

namespace AutoRefill.Packaging;

/// <summary>
/// The mod as files under a mod root: <c>dvdroot_ps4/param/gameparam/gameparam.parambnd.dcx</c>. The same tree is a
/// bbport mod (<c>&lt;bbport&gt;/mods/AutoRefillFromStorage</c>) and a shadPS4 overlay (<c>&lt;game&gt;-mods</c>).
/// </summary>
internal static class ModLayout
{
    public const string FolderName = "AutoRefillFromStorage";
    public const string ManifestFile = "auto-refill-from-storage.manifest.json";
    public const string ReadmeFile = "LISEZMOI.txt";

    /// <summary>Where a game file (<see cref="GamePaths"/>) goes under a mod root.</summary>
    public static string DataFile(string modRoot, string gamePath) =>
        Path.Combine([modRoot, GamePaths.DataFolder, .. gamePath.Split('/')]);

    public static string Manifest(string modRoot) => Path.Combine(modRoot, ManifestFile);
}
