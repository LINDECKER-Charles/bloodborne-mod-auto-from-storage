using AutoRefill.Packaging;
using Bloodborne.Formats;

namespace AutoRefill.Deployment;

/// <summary>
/// shadPS4 looks up every /app0 file in <c>&lt;game&gt;-mods</c> first, then <c>-UPDATE</c> (or <c>-patch</c>), then the
/// game. The overlay is shared with other mods: only a file whose hash matches our manifest is replaced or deleted.
/// </summary>
internal static class Shadps4Deployer
{
    public static DeploymentResult Install(BuiltMod mod, GameInstall game, BbportLauncherSettings launcher, bool force)
    {
        var previous = ModManifest.TryLoad(ModLayout.Manifest(game.ModsRoot));
        foreach (var file in mod.Manifest.Files)
        {
            var target = ModLayout.DataFile(game.ModsRoot, file.GamePath);
            if (File.Exists(target) && !IsOurs(previous, file.GamePath, target) && !force)
            {
                var stack = file.GamePath == GamePaths.GameParam ? $" Pour cumuler : build avec --base \"{target}\", puis install --force." : "";
                throw new ModException($"{target} existe déjà (un autre mod ?).{stack} Pour le remplacer : --force.");
            }
        }

        foreach (var file in mod.Manifest.Files)
        {
            AtomicFile.Copy(ModLayout.DataFile(mod.Root, file.GamePath), ModLayout.DataFile(game.ModsRoot, file.GamePath));
        }

        // A file the previous install placed and this one no longer has (an option turned off).
        foreach (var stale in previous?.Files.Where(f => mod.Manifest.FileFor(f.GamePath) is null) ?? [])
        {
            var path = ModLayout.DataFile(game.ModsRoot, stale.GamePath);
            if (IsOurs(previous, stale.GamePath, path))
            {
                Delete(path, game.ModsRoot);
            }
        }

        mod.Manifest.Save(ModLayout.Manifest(game.ModsRoot));
        return new DeploymentResult(game.ModsRoot, Warnings(game, launcher));
    }

    public static DeploymentResult Uninstall(GameInstall game)
    {
        var manifest = ModManifest.TryLoad(ModLayout.Manifest(game.ModsRoot));
        var installed = manifest?.Files
            .Select(f => (f.GamePath, Path: ModLayout.DataFile(game.ModsRoot, f.GamePath)))
            .Where(f => File.Exists(f.Path))
            .ToList() ?? [];
        if (installed.Count == 0)
        {
            throw new ModException($"Le mod n'est pas installé dans {game.ModsRoot}.");
        }

        var foreign = installed.Where(f => !IsOurs(manifest, f.GamePath, f.Path)).Select(f => f.Path).ToList();
        if (foreign.Count > 0)
        {
            throw new ModException(
                $"{string.Join(", ", foreign)} ne correspond pas au manifeste de cet outil (remplacé par un autre mod ?) : rien n'est supprimé.");
        }

        foreach (var (_, path) in installed)
        {
            Delete(path, game.ModsRoot);
        }

        File.Delete(ModLayout.Manifest(game.ModsRoot));
        RemoveEmptyFolders(game.ModsRoot, game.ModsRoot);
        return new DeploymentResult(game.ModsRoot, []);
    }

    /// <summary>bbport loads <c>&lt;game&gt;-mods</c> too: on the game its launcher plays, the mod is active in bbport as well.</summary>
    private static List<string> Warnings(GameInstall game, BbportLauncherSettings launcher) =>
        launcher.GameDir is { } played && FolderPath.Same(played, game.Root)
            ? [$"bbport joue aussi ce jeu et charge {game.ModsRoot} : le mod y est actif aussi, et seul « uninstall shadps4 » le retire."]
            : [];

    private static bool IsOurs(ModManifest? manifest, string gamePath, string path) =>
        manifest?.FileFor(gamePath) is { } file && File.Exists(path)
        && string.Equals(file.OutputSha256, Patching.AutoRefillPatcher.Sha256(File.ReadAllBytes(path)), StringComparison.Ordinal);

    private static void Delete(string path, string root)
    {
        File.Delete(path);
        RemoveEmptyFolders(Path.GetDirectoryName(path)!, root);
    }

    /// <summary>Empty folders from <paramref name="folder"/> up to and including <paramref name="root"/>.</summary>
    private static void RemoveEmptyFolders(string folder, string root)
    {
        for (var dir = new DirectoryInfo(folder); dir is not null && dir.FullName.Length >= root.Length; dir = dir.Parent)
        {
            if (dir.EnumerateFileSystemInfos().Any())
            {
                return;
            }

            dir.Delete();
        }
    }
}
