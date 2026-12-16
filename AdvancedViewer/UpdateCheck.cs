// The update check: asks GitHub once for the viewer's latest release and says whether it's newer
// than the running version, so the main window can show the update notice. ADR 0002 says why it
// reads the latest release, and why tags are plain versions.

using System.Text.RegularExpressions;

namespace AdvancedViewer
{
    internal static class UpdateCheck
    {
        // /latest skips drafts and pre-releases.
        private const string LatestReleaseApiUrl = "https://api.github.com/repos/" + ToolDetails.Repo + "/releases/latest";

        // Where the update notice's link goes.
        public const string LatestReleasePageUrl = ToolDetails.RepoPageUrl + "/releases/latest";

        // The latest release's version when it's newer than the running one, or null when it
        // isn't, or when the expected failures below leave nothing to compare. A player offline
        // or behind a firewall just sees no notice. Anything else throws, so a bug in the check
        // can't pass for being up to date.
        public static async Task<Version?> FindNewerReleaseAsync(Version running)
        {
            try
            {
                using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };

                // GitHub's API refuses requests without one.
                client.DefaultRequestHeaders.UserAgent.ParseAdd("MR1AdvancedViewer");

                string body = await client.GetStringAsync(LatestReleaseApiUrl);

                // One field doesn't need a JSON reader, and a regex can't fail: an answer without
                // a tag just gives no match, and so no newer release. The first match is the
                // release's own tag, since a quote inside a string, such as in the release notes,
                // is escaped and doesn't match.
                Match tagMatch = Regex.Match(body, "\"tag_name\"\\s*:\\s*\"([^\"]+)\"");
                return NewerRelease(tagMatch.Success ? tagMatch.Groups[1].Value : null, running);
            }
            // GitHub can't be reached, or answers with an error status, such as a 404 when there's
            // no release yet, or a 403 when rate limited.
            catch (HttpRequestException)
            {
                return null;
            }
            // The 10-second timeout ran out.
            catch (TaskCanceledException)
            {
                return null;
            }
        }

        // The tag as a three-part version when it's newer than the running one, or null when it
        // isn't, or isn't a version. Nothing is stripped first, so a v1.4.0 tag gives null.
        public static Version? NewerRelease(string? tag, Version running)
        {
            if (!Version.TryParse(tag, out Version? release))
            {
                return null;
            }

            Version newer = ToThreeParts(release);
            return newer > ToThreeParts(running) ? newer : null;
        }

        // Version counts a missing part as lower than 0, so 1.4.0 would be older than 1.4.0.0
        // without this. A two-part version such as 1.4 gets a 0 build.
        private static Version ToThreeParts(Version version)
        {
            return new Version(version.Major, version.Minor, Math.Max(version.Build, 0));
        }
    }
}
