namespace AutoRefill.Tests;

public sealed class WorkspaceTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("bb-auto-refill-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void A_release_folder_is_found_from_the_tools_own_folder_when_started_elsewhere()
    {
        var release = Folder("bb-auto-refill", withItemList: true);
        var elsewhere = Folder("elsewhere", withItemList: false);

        var workspace = Workspace.Locate(elsewhere, release);

        Assert.Equal(release, workspace.Root);
        Assert.Equal(Path.Combine(release, "config", "auto-refill-items.json"), workspace.ItemsFile);
        Assert.Equal(Path.Combine(release, "local.settings.json"), workspace.LocalSettingsFile);
        Assert.Equal(Path.Combine(release, "out"), workspace.OutputFolder);
    }

    [Fact]
    public void The_folder_above_the_current_one_wins_over_the_tools_folder()
    {
        var repository = Folder("repository", withItemList: true);
        var nested = Directory.CreateDirectory(Path.Combine(repository, "src", "AutoRefill")).FullName;
        var release = Folder("bb-auto-refill", withItemList: true);

        Assert.Equal(repository, Workspace.Locate(nested, release).Root);
    }

    [Fact]
    public void Without_an_item_list_the_tools_own_folder_is_the_workspace()
    {
        var release = Folder("bb-auto-refill", withItemList: false);
        var elsewhere = Folder("elsewhere", withItemList: false);

        var workspace = Workspace.Locate(elsewhere, release + Path.DirectorySeparatorChar);

        Assert.Equal(release, workspace.Root);
        Assert.Equal(Path.Combine(release, "local.settings.json"), workspace.LocalSettingsFile);
        Assert.False(File.Exists(workspace.ItemsFile));
    }

    private string Folder(string name, bool withItemList)
    {
        var folder = Directory.CreateDirectory(Path.Combine(_root, name)).FullName;
        if (withItemList)
        {
            Directory.CreateDirectory(Path.Combine(folder, "config"));
            File.WriteAllText(Path.Combine(folder, "config", "auto-refill-items.json"), "{}");
        }

        return folder;
    }
}
