// Changelog tests: CHANGELOG.md's newest entry is for the version the viewer is built as. Bumping
// the csproj's Version for a release without adding its changelog entry, or the other way around,
// fails here instead of shipping. The test project copies CHANGELOG.md beside the tests.

namespace AdvancedViewer.Tests
{
    [TestClass]
    public sealed class ChangelogTests
    {
        // Entries are "## 1.3.0" headings, newest first. Three parts, since the assembly version's
        // fourth is always 0 and release tags leave it off.
        [TestMethod]
        public void The_newest_entry_is_the_viewers_version()
        {
            string expected = "## " + ToolDetails.Version.ToString(3);

            string newestEntry = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "CHANGELOG.md"))
                .First(line => line.StartsWith("## "));

            Assert.AreEqual(expected, newestEntry.Trim());
        }
    }
}
