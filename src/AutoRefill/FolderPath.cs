namespace AutoRefill;

/// <summary>Folder paths as Windows compares them: absolute, without a trailing separator, case ignored.</summary>
internal static class FolderPath
{
    public static StringComparer Comparer => StringComparer.OrdinalIgnoreCase;

    public static string Normalize(string path) => Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));

    public static bool Same(string left, string right) => Comparer.Equals(Normalize(left), Normalize(right));
}
