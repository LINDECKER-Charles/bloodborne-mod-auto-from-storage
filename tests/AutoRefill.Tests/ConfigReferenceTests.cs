using System.Text.RegularExpressions;
using AutoRefill.Listing;
using Bloodborne.Tests;

namespace AutoRefill.Tests;

public sealed partial class ConfigReferenceTests
{
    private const string Regenerate = "config/README.txt est périmé : dotnet run --project src/AutoRefill -- reference";

    [Fact]
    public void Lists_every_accepted_named_item_and_marks_the_defaults_and_the_games_own()
    {
        GoodsLine[] goods =
        [
            Line(1300, "Fire Paper", automatic: false, refillable: true),
            Line(900, "Quicksilver Bullets", automatic: true, refillable: true),
            Line(704, "Blood Dreg", automatic: false, refillable: true),
            Line(910, null, automatic: false, refillable: true),
            Line(2000, "Hunter's Dream Key", automatic: false, refillable: false),
        ];
        var defaults = new RefillItemList([new RefillItem(1300, "Fire Paper")], SourceFile: null);

        var text = ConfigReference.Render(goods, defaults);

        Assert.Equal([(704, "-"), (900, "game"), (1300, "yes")], Rows(text));
        Assert.Contains("Default: the 1 items", text, StringComparison.Ordinal);
        Assert.DoesNotContain("\n", text.Replace("\r\n", string.Empty, StringComparison.Ordinal), StringComparison.Ordinal);
    }

    [Fact]
    public void The_shipped_reference_marks_exactly_the_built_in_defaults()
    {
        var rows = Rows(File.ReadAllText(Repository.PathOf("config", "README.txt")));

        Assert.Equal(
            RefillItemList.Default.Items.Select(i => i.Id).Order(),
            rows.Where(r => r.Origin == "yes").Select(r => r.Id));
    }

    /// <summary>Against the user's own dump (skipped without one).</summary>
    [Fact]
    public void The_shipped_reference_matches_the_game()
    {
        var game = TestGame.Require();

        var expected = ConfigReference.Render(GoodsListing.Build(game, RefillItemList.Default, all: false), RefillItemList.Default);

        var shipped = File.ReadAllText(Repository.PathOf("config", "README.txt")).ReplaceLineEndings("\r\n");
        Assert.True(expected == shipped, Regenerate);
    }

    private static GoodsLine Line(int id, string? english, bool automatic, bool refillable) =>
        new(id, english is null ? null : $"fr {english}", english, 10, 99, automatic, refillable, Selected: false);

    private static List<(int Id, string Origin)> Rows(string text) =>
        [.. TableRow().Matches(text).Select(m => (int.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture), m.Groups[2].Value))];

    [GeneratedRegex(@"^ *(\d+)  (yes|game|-) ", RegexOptions.Multiline)]
    private static partial Regex TableRow();
}
