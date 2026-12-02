using AutoRefill.Patching;
using Bloodborne.Formats;

namespace AutoRefill.Packaging;

/// <param name="Game">The game the mod is made for (PARAMDEFs, texts, and the param file unless <paramref name="BaseParamFile"/>).</param>
/// <param name="BaseParamFile">Another mod's <c>gameparam.parambnd.dcx</c> to build on, to stack both changes.</param>
internal sealed record BuildRequest(GameInstall Game, string? BaseParamFile, RefillItemList Config, string OutputFolder);

internal sealed record BuiltMod(string Root, ModManifest Manifest, PatchResult Patch);

/// <summary>Builds the mod folder (<c>out/AutoRefillFromStorage</c>) from the user's own game files.</summary>
internal static class ModBuilder
{
    public static BuiltMod Build(BuildRequest request)
    {
        var paramSource = request.BaseParamFile ?? request.Game.Resolve(GamePaths.GameParam);
        var defs = ParamDefCatalog.Load(request.Game);
        var names = ItemTexts.Load(request.Game, "engus", ItemTextIds.GoodsNames);
        var patch = AutoRefillPatcher.Patch(ReadSource(paramSource), defs, request.Config.Items, names);
        var paramFile = new ModFile(GamePaths.GameParam, paramSource, patch.SourceSha256, patch.OutputSha256);

        var root = Path.Combine(request.OutputFolder, ModLayout.FolderName);
        var staging = root + ".building";
        if (Directory.Exists(staging))
        {
            Directory.Delete(staging, recursive: true);
        }

        var manifest = new ModManifest(ModLayout.FolderName, DateTimeOffset.UtcNow, [paramFile], [.. patch.Items.Select(i => i.Id)]);
        AtomicFile.WriteAllBytes(ModLayout.DataFile(staging, paramFile.GamePath), patch.Output);
        manifest.Save(ModLayout.Manifest(staging));
        AtomicFile.WriteAllText(Path.Combine(staging, ModLayout.ReadmeFile), Readme(patch));

        if (Directory.Exists(root))
        {
            Directory.Delete(root, recursive: true);
        }

        Directory.Move(staging, root);
        return new BuiltMod(root, manifest, patch);
    }

    private static byte[] ReadSource(string path) =>
        File.Exists(path) ? File.ReadAllBytes(path) : throw new ModException($"Fichier source introuvable : {path}");

    private static string Readme(PatchResult patch) =>
        $"""
        Auto-refill from storage — Bloodborne
        ======================================

        Ces objets sont réapprovisionnés depuis le stockage comme les Fioles de sang et les Balles de vif-argent :
        au repos à une lanterne, à la mort, en arrivant au Rêve du chasseur.

        {string.Join(Environment.NewLine, patch.Items.Select(i => $"  {i.Id,5}  {i.GameName}  (max transporté {i.InventoryMax})"))}

        param/gameparam/gameparam.parambnd.dcx : seul le drapeau isAutoReplenish d'EquipParamGoods change, ligne par ligne.
        Généré depuis les fichiers de ton propre jeu par bb-auto-refill — ne pas redistribuer ces fichiers .dcx.

        bbport  : ce dossier dans <bbport>\mods\ (activé dans « Mods & patches »).
        shadPS4 : le dossier dvdroot_ps4 dans <dossier du jeu>-mods\.
        """;
}
