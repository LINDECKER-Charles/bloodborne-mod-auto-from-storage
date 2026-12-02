using System.Security.Cryptography;
using Bloodborne.Formats;

namespace AutoRefill.Patching;

/// <summary>An item the patch covers.</summary>
/// <param name="WasAutomatic">The flag was already set in the source (nothing changed for this item).</param>
internal sealed record PatchedItem(int Id, string? GameName, long InventoryMax, long StorageMax, bool WasAutomatic);

/// <param name="Output">The patched <c>gameparam.parambnd.dcx</c>.</param>
internal sealed record PatchResult(byte[] Output, IReadOnlyList<PatchedItem> Items, string SourceSha256, string OutputSha256);

/// <summary>
/// Sets <c>isAutoReplenish</c> on goods so the game refills them from storage the way it refills Blood Vials and
/// Quicksilver Bullets. Edits one bit per item in place: no size changes, no other byte of the archive moves,
/// and the result is decompressed again and compared bit for bit with the source before it is returned.
/// </summary>
internal static class AutoRefillPatcher
{
    /// <param name="source">The <c>gameparam.parambnd.dcx</c> to patch (the game's, or another mod's).</param>
    /// <param name="defs">The game's PARAMDEFs.</param>
    /// <param name="items">The allowlist.</param>
    /// <param name="gameNames">Goods names (English) to check the allowlist against; empty to skip.</param>
    public static PatchResult Patch(
        byte[] source,
        ParamDefCatalog defs,
        IReadOnlyList<RefillItem> items,
        IReadOnlyDictionary<int, string> gameNames)
    {
        var archive = GameParamArchive.Read(source);
        var original = archive.Archive.Data.ToArray();
        var goods = archive.Open(GoodsFields.Table, defs);
        CheckGameRefilledItems(goods);

        var patched = new List<PatchedItem>(items.Count);
        foreach (var item in items)
        {
            var row = goods.Find(item.Id) ?? throw new ModException($"Objet {item.Id} absent d'EquipParamGoods.");
            var gameName = gameNames.GetValueOrDefault(item.Id);
            if (item.Name is not null && gameName is not null && !string.Equals(item.Name, gameName, StringComparison.Ordinal))
            {
                throw new ModException($"Objet {item.Id} : la liste dit \"{item.Name}\", le jeu dit \"{gameName}\". Vérifie l'ID.");
            }

            var inventoryMax = row.GetInteger(GoodsFields.MaxNum);
            var storageMax = row.GetInteger(GoodsFields.MaxRepositoryNum);
            if (!GoodsFields.CanRefill(row))
            {
                throw new ModException(
                    $"Objet {item.Id} ({gameName ?? item.Name}) : ne se range pas au stockage ou ne se porte qu'en un exemplaire " +
                    $"(isDeposit={row.GetFlag(GoodsFields.IsDeposit)}, maxNum={inventoryMax}, maxRepositoryNum={storageMax}).");
            }

            var wasAutomatic = row.GetFlag(GoodsFields.IsAutoReplenish);
            row.SetFlag(GoodsFields.IsAutoReplenish, true);
            patched.Add(new PatchedItem(item.Id, gameName ?? item.Name, inventoryMax, storageMax, wasAutomatic));
        }

        var output = archive.Write();
        Verify(original, output, defs, archive.Archive.Find(GoodsFields.Table).Offset, goods, patched);
        return new PatchResult(output, patched, Sha256(source), Sha256(output));
    }

    /// <summary>
    /// The game's own refilled goods must read as set: proves the PARAMDEF, the bit layout and the table before
    /// anything is written. A source where they are not set is not Bloodborne's EquipParamGoods as this mod knows it.
    /// </summary>
    private static void CheckGameRefilledItems(ParamTable goods)
    {
        foreach (var (id, name) in GoodsFields.GameRefilledItems)
        {
            var row = goods.Find(id);
            if (row is null || !row.GetFlag(GoodsFields.IsAutoReplenish))
            {
                throw new ModException(
                    $"Garde-fou : {name} ({id}) devrait avoir {GoodsFields.IsAutoReplenish}=1 dans le fichier source. " +
                    "Fichier source inattendu (autre version du jeu, ou mod incompatible) : rien n'est écrit.");
            }
        }
    }

    /// <summary>Only the flag bit of each newly covered item differs between source and output.</summary>
    private static void Verify(
        byte[] original,
        byte[] output,
        ParamDefCatalog defs,
        int tableOffset,
        ParamTable goods,
        IReadOnlyList<PatchedItem> items)
    {
        var flag = goods.Layout[GoodsFields.IsAutoReplenish];
        var expected = new Dictionary<int, byte>();
        foreach (var item in items.Where(i => !i.WasAutomatic))
        {
            expected[tableOffset + goods.Find(item.Id)!.Offset + flag.Offset] = (byte)(1 << flag.BitOffset);
        }

        var written = Dcx.Decompress(output).Body;
        if (written.Length != original.Length)
        {
            throw new ModException($"Vérification : taille décompressée {written.Length} au lieu de {original.Length}.");
        }

        var changed = 0;
        for (var i = 0; i < original.Length; i++)
        {
            if (written[i] == original[i])
            {
                continue;
            }

            if (!expected.TryGetValue(i, out var bit) || (written[i] ^ original[i]) != bit)
            {
                throw new ModException($"Vérification : octet 0x{i:X} modifié hors du drapeau attendu ({original[i]:X2} -> {written[i]:X2}).");
            }

            changed++;
        }

        if (changed != expected.Count)
        {
            throw new ModException($"Vérification : {changed} drapeaux posés sur {expected.Count} attendus.");
        }

        var reread = GameParamArchive.Read(output).Open(GoodsFields.Table, defs);
        var missing = items.Concat(GoodsFields.GameRefilledItems.Keys.Select(id => new PatchedItem(id, null, 0, 0, true)))
            .Where(i => reread.Find(i.Id)?.GetFlag(GoodsFields.IsAutoReplenish) != true)
            .Select(i => i.Id)
            .ToList();
        if (missing.Count > 0)
        {
            throw new ModException($"Vérification : drapeau absent après relecture pour {string.Join(", ", missing)}.");
        }
    }

    public static string Sha256(ReadOnlySpan<byte> data) => Convert.ToHexStringLower(SHA256.HashData(data));
}
