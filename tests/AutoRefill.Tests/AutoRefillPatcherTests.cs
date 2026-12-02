using AutoRefill.Patching;
using Bloodborne.Formats;
using Bloodborne.Tests;

namespace AutoRefill.Tests;

/// <summary>Against the user's own dump (skipped without one).</summary>
public class AutoRefillPatcherTests
{
    [Fact]
    public void The_repository_list_patches_every_item_and_only_its_flag()
    {
        var (source, defs, names) = Load();
        var items = RefillItemList.Load(RepositoryFile("config", "auto-refill-items.json")).Items;

        var result = AutoRefillPatcher.Patch(source, defs, items, names);

        Assert.Equal(items.Select(i => i.Id), result.Items.Select(i => i.Id));
        Assert.All(result.Items, item => Assert.False(item.WasAutomatic));
        var goods = GameParamArchive.Read(result.Output).Open(GoodsFields.Table, defs);
        Assert.All(items, item => Assert.True(goods.Find(item.Id)!.GetFlag(GoodsFields.IsAutoReplenish)));
        Assert.Equal(10, goods.Find(1300)!.GetInteger(GoodsFields.MaxNum));
    }

    [Fact]
    public void Patching_twice_changes_nothing_more()
    {
        var (source, defs, names) = Load();
        var items = new[] { new RefillItem(1300, "Fire Paper") };
        var once = AutoRefillPatcher.Patch(source, defs, items, names);

        var twice = AutoRefillPatcher.Patch(once.Output, defs, items, names);

        Assert.True(twice.Items.Single().WasAutomatic);
        Assert.Equal(Dcx.Decompress(once.Output).Body, Dcx.Decompress(twice.Output).Body);
    }

    [Fact]
    public void A_name_that_does_not_match_the_id_is_refused()
    {
        var (source, defs, names) = Load();

        var error = Assert.Throws<ModException>(() => AutoRefillPatcher.Patch(source, defs, [new RefillItem(1300, "Bolt Paper")], names));
        Assert.Contains("Fire Paper", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(4000)]   // Oedon Tomb Key: never goes to storage
    [InlineData(701)]    // Blood of Arianna: carried alone
    [InlineData(999_999)] // no such row
    public void Items_that_cannot_be_refilled_from_storage_are_refused(int id)
    {
        var (source, defs, names) = Load();

        Assert.Throws<ModException>(() => AutoRefillPatcher.Patch(source, defs, [new RefillItem(id, null)], names));
    }

    [Fact]
    public void A_source_without_the_game_refilled_items_is_refused()
    {
        var (source, defs, names) = Load();
        var archive = GameParamArchive.Read(source);
        archive.Open(GoodsFields.Table, defs).Find(1000)!.SetFlag(GoodsFields.IsAutoReplenish, false);
        var unexpected = archive.Write();

        var error = Assert.Throws<ModException>(() => AutoRefillPatcher.Patch(unexpected, defs, [new RefillItem(1300, null)], names));
        Assert.Contains("Garde-fou", error.Message, StringComparison.Ordinal);
    }

    private static (byte[] Source, ParamDefCatalog Defs, IReadOnlyDictionary<int, string> Names) Load()
    {
        var game = TestGame.Require();
        return (File.ReadAllBytes(game.Resolve(GamePaths.GameParam)),
            ParamDefCatalog.Load(game),
            ItemTexts.Load(game, "engus", ItemTextIds.GoodsNames));
    }

    private static string RepositoryFile(params string[] parts)
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "BloodborneAutoRefill.slnx")))
            {
                return Path.Combine([dir.FullName, .. parts]);
            }
        }

        throw new InvalidOperationException("Repository not found.");
    }
}
