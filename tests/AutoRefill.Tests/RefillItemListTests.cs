namespace AutoRefill.Tests;

public sealed class RefillItemListTests : IDisposable
{
    private readonly string _file = Path.Combine(Path.GetTempPath(), $"bb-items-{Guid.NewGuid():N}.json");

    public void Dispose() => File.Delete(_file);

    [Fact]
    public void Reads_ids_and_names_with_comments()
    {
        File.WriteAllText(_file, """
            {
              // comment
              "items": [ { "id": 1300, "name": "Fire Paper" }, { "id": 1320 }, ],
            }
            """);

        var list = RefillItemList.Load(_file);

        Assert.Equal([new RefillItem(1300, "Fire Paper"), new RefillItem(1320, null)], list.Items);
        Assert.Equal(_file, list.SourceFile);
    }

    [Fact]
    public void The_built_in_defaults_are_the_shipped_file()
    {
        var shipped = RefillItemList.Load(Repository.PathOf("config", "auto-refill-items.json"));

        Assert.NotEmpty(RefillItemList.Default.Items);
        Assert.Equal(shipped.Items, RefillItemList.Default.Items);
        Assert.Null(RefillItemList.Default.SourceFile);
    }

    [Fact]
    public void Without_the_file_the_defaults_apply()
    {
        Assert.Same(RefillItemList.Default, RefillItemList.LoadOrDefault(_file));
    }

    [Fact]
    public void A_file_named_on_the_command_line_must_exist()
    {
        Assert.Throws<ModException>(() => RefillItemList.Load(_file));
    }

    [Fact]
    public void Without_the_items_key_the_default_list_applies()
    {
        File.WriteAllText(_file, "{ // nothing chosen yet\n}");

        Assert.Equal(RefillItemList.Default.Items, RefillItemList.Load(_file).Items);
    }

    [Theory]
    [InlineData("""{ "item": [ { "id": 1300 } ] }""", "\"item\"")]
    [InlineData("""{ "items": [ { "id": 1300, "nom": "Fire Paper" } ] }""", "\"nom\"")]
    [InlineData("""{ "refillLeavingDream": false }""", "\"refillLeavingDream\"")]
    public void An_unknown_key_is_refused_rather_than_ignored(string json, string key)
    {
        File.WriteAllText(_file, json);

        var error = Assert.Throws<ModException>(() => RefillItemList.Load(_file));

        Assert.Contains(key, error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("""{ "items": [] }""")]
    [InlineData("""{ "items": [ { "id": 1300 }, { "id": 1300 } ] }""")]
    [InlineData("""{ "items": """)]
    [InlineData("""{ "items": [ { "id": "Fire Paper" } ] }""")]
    [InlineData("""{ "items": null }""")]
    [InlineData("""{ "items": [ null ] }""")]
    [InlineData("""{ "items": [ { "name": "Fire Paper" } ] }""")]
    [InlineData("""{ "items": { "id": 1300 } }""")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("")]
    public void Refuses_empty_duplicate_or_broken_lists(string json)
    {
        File.WriteAllText(_file, json);

        Assert.Throws<ModException>(() => RefillItemList.Load(_file));
    }
}
