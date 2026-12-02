using System.Globalization;
using System.Text;
using Bloodborne.Formats;

namespace Bloodborne.Dump;

/// <summary>
/// Reference data for modding, read from the user's own dump: every PARAMDEF with its computed byte layout, the param
/// tables index, the goods with their names and storage flags, item name texts, and optionally every table as CSV.
/// </summary>
internal sealed class KnowledgeDump(GameInstall game, string output)
{
    private static readonly string[] Languages = ["engus", "frafr"];
    private static readonly int[] NameTexts = [10, 11, 12, 13, 14, 18, 19];
    private static readonly string[] GoodsColumns =
        ["goodsType", "maxNum", "maxRepositoryNum", "isDeposit", "isConsume", "isAutoReplenish", "useHpCureMaxNum", "useBulletMaxNum", "sortId"];

    public void Run(bool csv)
    {
        var defs = ParamDefCatalog.Load(game);
        var archive = GameParamArchive.Read(File.ReadAllBytes(game.Resolve(GamePaths.GameParam)));
        var tables = archive.Archive.Entries
            .Select(entry => (Entry: entry, Table: archive.Open(entry.Name, defs)))
            .OrderBy(t => t.Entry.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        WriteIndex(tables);
        foreach (var def in defs.All.OrderBy(d => d.ParamType, StringComparer.Ordinal))
        {
            var files = tables.Where(t => t.Table.Layout.ParamType == def.ParamType).Select(t => t.Entry.Name).ToList();
            WriteParamDef(def, defs.Layout(def.ParamType), files);
        }

        WriteGoods(tables.Single(t => t.Entry.Name.Equals("EquipParamGoods.param", StringComparison.OrdinalIgnoreCase)).Table);
        WriteTexts();
        if (csv)
        {
            foreach (var (entry, table) in tables)
            {
                WriteCsv(Path.GetFileNameWithoutExtension(entry.Name), table);
            }
        }
    }

    private void WriteIndex(List<(Bnd4Entry Entry, ParamTable Table)> tables)
    {
        var text = new StringBuilder()
            .AppendLine("# Params du jeu (gameparam.parambnd.dcx)")
            .AppendLine()
            .AppendLine(CultureInfo.InvariantCulture, $"Généré par `bb-dump` depuis `{game.Resolve(GamePaths.GameParam)}`.")
            .AppendLine()
            .AppendLine("| Fichier | ID BND | Type (PARAMDEF) | Lignes | Taille de ligne |")
            .AppendLine("|---|---:|---|---:|---:|");
        foreach (var (entry, table) in tables)
        {
            text.AppendLine(CultureInfo.InvariantCulture,
                $"| {entry.Name} | {entry.Id} | [{table.Layout.ParamType}](paramdefs/{table.Layout.ParamType}.md) | {table.Rows.Count} | {table.Layout.RowSize} |");
        }

        Write("params.md", text.ToString());
    }

    private void WriteParamDef(ParamDef def, ParamLayout layout, List<string> files)
    {
        var text = new StringBuilder()
            .AppendLine(CultureInfo.InvariantCulture, $"# {def.ParamType}")
            .AppendLine()
            .AppendLine(CultureInfo.InvariantCulture, $"Taille de ligne : {layout.RowSize} octets. Version de données : {def.DataVersion}. " +
                                                      $"Tables : {(files.Count == 0 ? "aucune dans gameparam" : string.Join(", ", files))}.")
            .AppendLine()
            .AppendLine("Position : `0xOFFSET` ou `0xOFFSET.bit` (bit 0 = poids faible de l'unité).")
            .AppendLine()
            .AppendLine("| Position | Champ | Stockage | Type éditeur | Bits/taille | Défaut | Min | Max | Libellé | Description |")
            .AppendLine("|---|---|---|---|---|---:|---:|---:|---|---|");
        foreach (var field in layout.Fields)
        {
            var f = field.Field;
            var position = field.IsBitField ? $"0x{field.Offset:X2}.{field.BitOffset}" : $"0x{field.Offset:X2}";
            var size = f.BitSize is { } bits ? $"{bits} bit(s)" : f.ArrayLength is { } n ? $"[{n}] {field.Size} o" : $"{field.Size} o";
            text.AppendLine(CultureInfo.InvariantCulture,
                $"| {position} | {f.Name} | {f.StorageType} | {f.EnumType} | {size} | {f.Default:G} | {f.Minimum:G} | {f.Maximum:G} | {Cell(f.DisplayName)} | {Cell(f.Description)} |");
        }

        Write(Path.Combine("paramdefs", def.ParamType + ".md"), text.ToString());
    }

    private void WriteGoods(ParamTable goods)
    {
        var english = ItemTexts.Load(game, "engus", ItemTextIds.GoodsNames);
        var french = ItemTexts.Load(game, "frafr", ItemTextIds.GoodsNames);
        var text = new StringBuilder()
            .AppendLine("# EquipParamGoods — objets")
            .AppendLine()
            .AppendLine("Noms : FMG 10 de `msg/<langue>/item.msgbnd.dcx`. Détail des champs : [EQUIP_PARAM_GOODS_ST](paramdefs/EQUIP_PARAM_GOODS_ST.md).")
            .AppendLine()
            .AppendLine($"| ID | Nom FR | Nom EN | {string.Join(" | ", GoodsColumns)} |")
            .AppendLine($"|---:|---|---|{string.Concat(GoodsColumns.Select(_ => "---:|"))}");
        foreach (var row in goods.Rows)
        {
            var values = GoodsColumns.Select(c => row.GetInteger(c).ToString(CultureInfo.InvariantCulture));
            text.AppendLine(CultureInfo.InvariantCulture,
                $"| {row.Id} | {Cell(french.GetValueOrDefault(row.Id))} | {Cell(english.GetValueOrDefault(row.Id))} | {string.Join(" | ", values)} |");
        }

        Write("goods.md", text.ToString());
    }

    private void WriteTexts()
    {
        var index = new StringBuilder()
            .AppendLine("# Textes d'objets (item.msgbnd.dcx)")
            .AppendLine()
            .AppendLine("| ID FMG | Fichier dans l'archive |")
            .AppendLine("|---:|---|");
        var archive = Bnd4Archive.Read(Dcx.Decompress(File.ReadAllBytes(game.Resolve(GamePaths.ItemTexts("engus")))).Body);
        foreach (var entry in archive.Entries)
        {
            index.AppendLine(CultureInfo.InvariantCulture, $"| {entry.Id} | {entry.Name} |");
        }

        Write(Path.Combine("texts", "README.md"), index.ToString());
        foreach (var language in Languages)
        {
            foreach (var id in NameTexts)
            {
                var lines = ItemTexts.Load(game, language, id)
                    .OrderBy(t => t.Key)
                    .Select(t => $"{t.Key}\t{t.Value.Replace("\r", string.Empty, StringComparison.Ordinal).Replace("\n", "\\n", StringComparison.Ordinal)}");
                Write(Path.Combine("texts", language, $"item-{id}.tsv"), string.Join('\n', lines) + "\n");
            }
        }
    }

    private void WriteCsv(string name, ParamTable table)
    {
        var text = new StringBuilder()
            .AppendLine("id," + string.Join(',', table.Layout.Fields.Select(f => f.Field.Name)));
        foreach (var row in table.Rows)
        {
            text.Append(row.Id.ToString(CultureInfo.InvariantCulture));
            foreach (var field in table.Layout.Fields)
            {
                text.Append(',').Append(Value(row, field));
            }

            text.AppendLine();
        }

        Write(Path.Combine("csv", name + ".csv"), text.ToString());
    }

    private static string Value(ParamRow row, FieldLayout field) => field.Field.StorageType switch
    {
        _ when field.IsBitField => row.GetInteger(field).ToString(CultureInfo.InvariantCulture),
        "f32" => row.GetSingle(field).ToString("R", CultureInfo.InvariantCulture),
        "s8" or "u8" or "s16" or "u16" or "s32" or "u32" => row.GetInteger(field).ToString(CultureInfo.InvariantCulture),
        _ => Convert.ToHexString(row.Data.Slice(field.Offset, field.Size)),
    };

    private static string Cell(string? text) =>
        (text ?? string.Empty).Replace("|", "\\|", StringComparison.Ordinal).Replace("\r", string.Empty, StringComparison.Ordinal)
            .Replace("\n", " ", StringComparison.Ordinal);

    private void Write(string relativePath, string content)
    {
        var path = Path.Combine(output, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content.ReplaceLineEndings("\n"), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }
}
