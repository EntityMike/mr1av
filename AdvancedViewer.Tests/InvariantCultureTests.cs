// Invariant culture tests: the viewer and these tests format numbers the same way on every
// machine, whatever the player's Windows region settings. Without that, a Swedish region would
// write a negative number with "−" (U+2212) rather than "-", and a German one 1.5 as "1,5".
//
// Both csproj files set InvariantGlobalization. The test project copies the viewer's
// runtimeconfig.json beside the tests, and the runtime reads the setting from there.

using System.Globalization;
using System.Text.Json;

namespace AdvancedViewer.Tests
{
    [TestClass]
    public sealed class InvariantCultureTests
    {
        [TestMethod]
        public void The_viewer_runs_in_the_invariant_culture()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "MR1AdvancedViewer.runtimeconfig.json");
            using JsonDocument config = JsonDocument.Parse(File.ReadAllText(path));

            JsonElement properties = config.RootElement.GetProperty("runtimeOptions").GetProperty("configProperties");

            Assert.IsTrue(properties.TryGetProperty("System.Globalization.Invariant", out JsonElement invariant),
                "The viewer's csproj doesn't set InvariantGlobalization.");
            Assert.IsTrue(invariant.GetBoolean());
        }

        // So the tests' expected values hold on any machine, as the viewer's output does.
        [TestMethod]
        public void The_tests_run_in_the_invariant_culture()
        {
            Assert.AreEqual(CultureInfo.InvariantCulture, CultureInfo.CurrentCulture);
        }
    }
}
