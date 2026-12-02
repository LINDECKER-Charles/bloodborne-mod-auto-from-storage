using System.Globalization;
using System.Text;

namespace AutoRefill.Listing;

/// <summary>
/// <c>config/README.txt</c>, shipped next to the item list: its format, its default, and every item the mod accepts,
/// read from the game. Deterministic (no date, no path), so the shipped copy can be checked against the game.
/// </summary>
internal static class ConfigReference
{
    public static string Render(IReadOnlyList<GoodsLine> goods, RefillItemList defaults)
    {
        var inDefaults = defaults.Items.Select(i => i.Id).ToHashSet();
        var rows = goods.Where(g => g.Refillable && !string.IsNullOrEmpty(g.English)).OrderBy(g => g.Id).ToList();
        var count = defaults.Items.Count;

        var text = new StringBuilder($$"""
            Bloodborne - Auto-refill from storage : configuration
            =====================================================

            === ENGLISH ===

            auto-refill-items.json, in this folder, chooses what the mod does. The tool reads it when it builds the mod:
            after editing it, run the install again (the game never reads it). Without the file, the tool uses its
            built-in default list, identical to the file shipped with it.

              {
                "items": [
                  { "id": 1300, "name": "Fire Paper" },
                  { "id": 1110 }
                ]
              }

            "items"               The items refilled from storage. Replaces the default list.
                                  "id"   : an ID from the table below; any other ID is refused.
                                  "name" : optional, the English name; checked against your game to catch a wrong ID.
                                  Default: the {{count}} items marked "yes" in the table.

            They refill like Blood Vials: when you rest at a lamp, die, or travel to the Hunter's Dream.

            Comments (//) and trailing commas are allowed. Broken JSON, an unknown key, an empty list or a duplicated ID
            stop the install with an error: the defaults never silently replace a file you wrote.

            === FRANÇAIS ===

            auto-refill-items.json, dans ce dossier, règle le mod. L'outil le lit quand il génère le mod : après une
            modification, relance l'installation (le jeu ne le lit jamais). Sans ce fichier, l'outil prend ses valeurs
            par défaut, identiques au fichier livré.

            "items"               Les objets rechargés depuis le stockage. Remplace la liste par défaut.
                                  "id"   : un ID du tableau ci-dessous ; tout autre ID est refusé.
                                  "name" : facultatif, le nom anglais ; comparé à ton jeu pour attraper un ID erroné.
                                  Défaut : les {{count}} objets marqués « yes » dans le tableau.

            Ils se rechargent comme les Fioles de sang : au repos à une lanterne, à la mort et en voyageant vers le Rêve
            du chasseur.

            Les commentaires (//) et les virgules finales sont acceptés. Un JSON cassé, une clé inconnue, une liste vide
            ou un ID en double arrêtent l'installation avec une erreur : les valeurs par défaut ne remplacent jamais en
            silence un fichier que tu as écrit.

            === ITEMS / OBJETS ===

            Every item the mod accepts: it goes to storage and is carried in more than one copy. Read from the game's
            files; list.cmd (bb-auto-refill list) reads yours. Rows without a name, unused by the game, are left out.
            Tous les objets acceptés : ils se rangent au stockage et se portent en plusieurs exemplaires. Lu dans les
            fichiers du jeu ; list.cmd (bb-auto-refill list) lit les tiens. Les lignes sans nom, inutilisées par le jeu,
            sont omises.

            Default : yes  = default list / liste par défaut
                      game = already refilled by the game / déjà rechargé par le jeu
            Carry   : most carried / maximum porté
            Storage : most in storage / maximum au stockage


            """);

        var englishWidth = rows.Select(r => r.English!.Length).Append("English".Length).Max();
        text.AppendLine(Row("ID", "Default", "Carry", "Storage", "English", "Français", englishWidth));
        foreach (var row in rows)
        {
            var origin = inDefaults.Contains(row.Id) ? "yes" : row.Automatic ? "game" : "-";
            text.AppendLine(Row(
                Number(row.Id), origin, Number(row.InventoryMax), Number(row.StorageMax), row.English!, row.French ?? string.Empty, englishWidth));
        }

        return text.ToString().ReplaceLineEndings("\r\n");
    }

    private static string Row(string id, string origin, string carry, string storage, string english, string french, int englishWidth) =>
        $"{id,6}  {origin,-7}  {carry,5}  {storage,7}  {english.PadRight(englishWidth)}  {french}".TrimEnd();

    private static string Number(long value) => value.ToString(CultureInfo.InvariantCulture);
}
