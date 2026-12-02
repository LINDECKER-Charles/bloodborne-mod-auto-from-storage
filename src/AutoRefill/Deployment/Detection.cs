namespace AutoRefill.Deployment;

/// <param name="Path">The folder, normalized.</param>
/// <param name="Origin">Where it was found, shown before the tool uses it.</param>
internal sealed record DetectedFolder(string Path, string Origin);

/// <summary>A folder nobody named, found on this PC: exactly one candidate, or the tool stops. It never picks between two.</summary>
internal static class Detection
{
    /// <summary>The candidates that pass <paramref name="accept"/>, each folder once (its first origin kept).</summary>
    public static IReadOnlyList<DetectedFolder> Keep(IEnumerable<DetectedFolder> candidates, Func<string, bool> accept) =>
        candidates
            .Select(candidate => candidate with { Path = FolderPath.Normalize(candidate.Path) })
            .DistinctBy(candidate => candidate.Path, FolderPath.Comparer)
            .Where(candidate => accept(candidate.Path))
            .ToList();

    /// <param name="subject">What was looked for (« bbport », « Jeu de shadPS4 »).</param>
    /// <param name="searched">Where it was looked for, said when nothing was found.</param>
    /// <param name="instead">How to name the folder instead.</param>
    public static DetectedFolder Single(IReadOnlyList<DetectedFolder> found, string subject, string searched, string instead) =>
        found.Count switch
        {
            1 => found[0],
            0 => throw new ModException($"{subject} introuvable ({searched}). {instead}"),
            _ => throw new ModException($"{subject} : plusieurs trouvés, {string.Join(" ; ", found.Select(folder => folder.Path))}. {instead}"),
        };
}
