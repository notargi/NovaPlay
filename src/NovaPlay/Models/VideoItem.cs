namespace NovaPlay.Models;

public sealed class VideoItem
{
    public string Id { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Channel { get; init; } = string.Empty;
    public string DurationText { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;

    public override string ToString()
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(Title))
            parts.Add(Title);
        if (!string.IsNullOrWhiteSpace(Channel))
            parts.Add($"Canale: {Channel}");
        if (!string.IsNullOrWhiteSpace(DurationText))
            parts.Add($"Durata: {DurationText}");

        return string.Join("  —  ", parts);
    }
}

public sealed record DownloadProgressInfo(int Percent, string StatusText);

public sealed record AppUpdateInfo(
    string Version,
    string DownloadUrl,
    string FileName,
    string ReleaseNotes);
