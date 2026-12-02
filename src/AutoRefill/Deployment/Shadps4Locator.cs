using AutoRefill.Packaging;
using Bloodborne.Formats;

namespace AutoRefill.Deployment;

/// <summary>
/// Bloodborne among the games shadPS4 lists, scanned as its launcher does (shadps4-qtlauncher, game_info.cpp): under each
/// game folder of <see cref="Shadps4Settings"/>, a folder holding <c>sce_sys/param.sfo</c> and <c>eboot.bin</c> is a game
/// and any other is searched in turn, five levels at most; <c>-UPDATE</c> and <c>-patch</c> are skipped, and <c>-mods</c>,
/// where mods go. A game is Bloodborne when its <c>dvdroot_ps4</c> holds the file this mod patches.
/// </summary>
internal static class Shadps4Locator
{
    private const int MaxDepth = 5;
    private static readonly string[] OverlaySuffixes = ["-UPDATE", "-patch", "-mods"];
    private static readonly EnumerationOptions Listing = new() { IgnoreInaccessible = true };

    public static IReadOnlyList<DetectedFolder> Find(Shadps4Settings settings) =>
        Detection.Keep(
            settings.InstallDirs.SelectMany(dir => Games(dir, depth: 0)).Select(game => new DetectedFolder(game, "dans les dossiers de jeux de shadPS4")),
            IsBloodborne);

    /// <summary>Where <see cref="Find"/> looked, said when it found nothing.</summary>
    public static string Searched(Shadps4Settings settings) =>
        settings.InstallDirs.Count > 0
            ? $"cherché dans {string.Join(" ; ", settings.InstallDirs)}, les dossiers de jeux de {Shadps4Settings.DefaultPath}"
            : $"aucun dossier de jeux dans {Shadps4Settings.DefaultPath}";

    private static IEnumerable<string> Games(string dir, int depth)
    {
        if (depth >= MaxDepth || !Directory.Exists(dir))
        {
            yield break;
        }

        foreach (var entry in Directory.EnumerateDirectories(dir, "*", Listing))
        {
            if (OverlaySuffixes.Any(suffix => entry.EndsWith(suffix, StringComparison.Ordinal)))
            {
                continue;
            }

            if (IsGame(entry))
            {
                yield return entry;
                continue;
            }

            foreach (var game in Games(entry, depth + 1))
            {
                yield return game;
            }
        }
    }

    private static bool IsGame(string dir) =>
        File.Exists(Path.Combine(dir, "sce_sys", "param.sfo")) && File.Exists(Path.Combine(dir, "eboot.bin"));

    private static bool IsBloodborne(string game) => File.Exists(ModLayout.DataFile(game, GamePaths.GameParam));
}
