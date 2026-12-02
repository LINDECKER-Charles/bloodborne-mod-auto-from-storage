using AutoRefill.Patching;
using Bloodborne.Formats;

namespace AutoRefill.Listing;

/// <param name="Automatic">The flag is already set in the game's file (Blood Vial, Quicksilver Bullets).</param>
/// <param name="Refillable">The mod accepts it (<see cref="GoodsFields.CanRefill"/>).</param>
/// <param name="Selected">In the allowlist.</param>
internal sealed record GoodsLine(
    int Id, string? French, string? English, long InventoryMax, long StorageMax, bool Automatic, bool Refillable, bool Selected);

/// <summary>Goods that could be refilled (storable, carried in several copies), to choose the allowlist.</summary>
internal static class GoodsListing
{
    public static IReadOnlyList<GoodsLine> Build(GameInstall game, RefillItemList items, bool all)
    {
        var defs = ParamDefCatalog.Load(game);
        var goods = GameParamArchive.Read(File.ReadAllBytes(game.Resolve(GamePaths.GameParam))).Open(GoodsFields.Table, defs);
        var english = ItemTexts.Load(game, "engus", ItemTextIds.GoodsNames);
        var french = ItemTexts.Load(game, "frafr", ItemTextIds.GoodsNames);
        var selected = items.Items.Select(i => i.Id).ToHashSet();

        return goods.Rows
            .Select(row => new GoodsLine(
                row.Id,
                french.GetValueOrDefault(row.Id),
                english.GetValueOrDefault(row.Id),
                row.GetInteger(GoodsFields.MaxNum),
                row.GetInteger(GoodsFields.MaxRepositoryNum),
                row.GetFlag(GoodsFields.IsAutoReplenish),
                GoodsFields.CanRefill(row),
                selected.Contains(row.Id)))
            .Where(line => all || line.Selected || line.Automatic || line.Refillable)
            .ToList();
    }

    public static void Print(IReadOnlyList<GoodsLine> lines, TextWriter output)
    {
        output.WriteLine($"{"ID",6}  {"Nom",-36} {"English",-30} {"Inv.",5} {"Stock.",6}  Auto  Liste");
        foreach (var line in lines)
        {
            output.WriteLine(
                $"{line.Id,6}  {Clip(line.French, 36),-36} {Clip(line.English, 30),-30} {line.InventoryMax,5} {line.StorageMax,6}  " +
                $"{(line.Automatic ? "oui" : "-"),-4}  {(line.Selected ? "oui" : "-")}");
        }
    }

    private static string Clip(string? text, int width) =>
        text is null ? string.Empty : text.Length <= width ? text : string.Concat(text.AsSpan(0, width - 1), "…");
}
