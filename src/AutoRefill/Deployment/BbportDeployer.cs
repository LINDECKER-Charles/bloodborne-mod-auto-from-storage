using AutoRefill.Packaging;
using Bloodborne.Formats;

namespace AutoRefill.Deployment;

/// <summary>
/// bbport loads every folder of its mods folder (<c>&lt;bbport&gt;/mods</c> unless its launcher names another) holding a
/// <c>dvdroot_ps4</c> into a linked view of the game at each start (scripts/mods.py); new folders are enabled
/// automatically. Only our own folder is ever written.
/// </summary>
internal static class BbportDeployer
{
    public static DeploymentResult Install(BuiltMod mod, string bbportDir, BbportLauncherSettings launcher, GameInstall? game, bool force)
    {
        var target = Target(bbportDir, launcher);
        if (Directory.Exists(target) && ModManifest.TryLoad(ModLayout.Manifest(target)) is null && !force)
        {
            throw new ModException($"{target} existe et n'a pas été créé par cet outil. Renomme-le, ou relance avec --force.");
        }

        var staging = target + ".installing";
        if (Directory.Exists(staging))
        {
            Directory.Delete(staging, recursive: true);
        }

        CopyTree(mod.Root, staging);
        if (Directory.Exists(target))
        {
            Directory.Delete(target, recursive: true);
        }

        Directory.Move(staging, target);
        return new DeploymentResult(target, Warnings(mod.Manifest, bbportDir, launcher, target, game));
    }

    public static DeploymentResult Uninstall(string bbportDir, BbportLauncherSettings launcher)
    {
        var target = Target(bbportDir, launcher);
        if (!Directory.Exists(target))
        {
            throw new ModException($"Le mod n'est pas installé dans {Path.GetDirectoryName(target)}.");
        }

        if (ModManifest.TryLoad(ModLayout.Manifest(target)) is null)
        {
            throw new ModException($"{target} n'a pas été créé par cet outil : rien n'est supprimé.");
        }

        Directory.Delete(target, recursive: true);
        return new DeploymentResult(target, []);
    }

    private static string Target(string bbportDir, BbportLauncherSettings launcher)
    {
        if (!File.Exists(Path.Combine(bbportDir, "Bloodborne.exe")) || !File.Exists(Path.Combine(bbportDir, "scripts", "mods.py")))
        {
            throw new ModException($"{bbportDir} n'est pas un dossier bbport (Bloodborne.exe et scripts\\mods.py attendus).");
        }

        return Path.Combine(launcher.ModsFolder(bbportDir), ModLayout.FolderName);
    }

    /// <summary>What would override or undo the mod at the next start.</summary>
    private static List<string> Warnings(ModManifest manifest, string bbportDir, BbportLauncherSettings launcher, string target, GameInstall? game)
    {
        var warnings = new List<string>();
        if (!launcher.ModsEnabled)
        {
            warnings.Add("Les mods sont désactivés dans le launcher bbport (« Mods & patches ») : active-les.");
        }

        var mods = launcher.ModsFolder(bbportDir);
        foreach (var file in manifest.Files)
        {
            var relative = Path.Combine([GamePaths.DataFolder, .. file.GamePath.Split('/')]);
            foreach (var other in Directory.EnumerateDirectories(mods)
                         .Where(dir => !string.Equals(dir, target, StringComparison.OrdinalIgnoreCase))
                         .Select(dir => Path.Combine(dir, relative))
                         .Where(File.Exists))
            {
                var stack = file.GamePath == GamePaths.GameParam ? " ; pour cumuler les deux, reconstruis avec --base sur son fichier" : "";
                warnings.Add($"Un autre mod remplace aussi {file.GamePath} : {other}. Le dernier dans l'ordre de « Mods & patches » gagne{stack}.");
            }

            if (game is not null && File.Exists(ModLayout.DataFile(game.ModsRoot, file.GamePath)))
            {
                warnings.Add($"{game.ModsRoot} contient aussi {file.GamePath} : bbport le charge sous les mods de mods\\, celui-ci gagne " +
                             "(sauf en co-op seamless, où il passe au-dessus).");
            }
        }

        var fov = ReadIniValue(Path.Combine(bbportDir, "bbport.ini"), "fov");
        if (fov is { Length: > 0 } && fov != "43")
        {
            warnings.Add($"bbport.ini fov={fov} : le champ de vision de bbport passe par les mêmes params et sera ignoré tant que ce mod est actif.");
        }

        return warnings;
    }

    private static string? ReadIniValue(string path, string key)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        return File.ReadLines(path)
            .Select(line => line.Split('=', 2))
            .Where(parts => parts.Length == 2 && parts[0].Trim() == key)
            .Select(parts => parts[1].Trim())
            .LastOrDefault();
    }

    private static void CopyTree(string source, string destination)
    {
        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            AtomicFile.Copy(file, Path.Combine(destination, Path.GetRelativePath(source, file)));
        }
    }
}
