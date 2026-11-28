using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;

namespace ChaCursor;

/// <summary>Checks the project's latest GitHub release against this build's version.</summary>
public static class UpdateChecker
{
    public const string AppName = "CHA Cursor";
    public const string ProjectUrl = "https://github.com/Yucheng0208/CHA-Cursor";
    public const string IssuesUrl = ProjectUrl + "/issues";
    public const string MaintainerUrl = "https://github.com/Yucheng0208";
    /// <summary>The original AniOnMac by lx3211 that CHA Cursor is built on.</summary>
    public const string OriginalUrl = "https://github.com/lx3211/AniOnMac";
    public const string ReleasesUrl = ProjectUrl + "/releases";
    const string ReleasesApi = "https://api.github.com/repos/Yucheng0208/CHA-Cursor/releases?per_page=30";

    public static string AppVersion
    {
        get
        {
            var info = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
            var v = info ?? Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "0";
            int plus = v.IndexOf('+');
            return plus >= 0 ? v[..plus] : v;
        }
    }

    public enum Outcome { UpdateAvailable, UpToDate, NoRelease }

    /// <summary>
    /// The repository ships the Mac and Windows editions side by side, each with its own version,
    /// so the Windows release is the newest one that has a Windows ZIP.
    /// </summary>
    public static async Task<(Outcome Outcome, string? Tag, string? Url)> CheckAsync()
    {
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("CHA-Cursor-update-check");
        http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        using var response = await http.GetAsync(ReleasesApi);
        if (response.StatusCode == HttpStatusCode.NotFound) return (Outcome.NoRelease, null, null);
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var release = ChaCursor.Core.Versions.FindWindowsRelease(doc.RootElement);
        if (release is not { } r) return (Outcome.NoRelease, null, null);
        var tag = r.TryGetProperty("tag_name", out var t) ? t.GetString() : null;
        var url = r.TryGetProperty("html_url", out var u) ? u.GetString() : null;
        if (tag is null) return (Outcome.NoRelease, null, null);
        return (ChaCursor.Core.Versions.IsNewer(tag, AppVersion) ? Outcome.UpdateAvailable : Outcome.UpToDate, tag, url);
    }

    public static void Open(string url) => Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
}
