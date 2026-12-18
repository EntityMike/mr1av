// A golden-file test for MRUtilities' lookups: every breed name (each main and sub breed
// value, 0–22) and every tech name (each main breed value, 0–22), written one per line and
// compared with Golden/Lookups.txt. A change to a name updates the golden file in the same
// commit, so every name change shows in that commit's diff.
//
// Each output is quoted, so a blank name shows as "" and no line ends in a space that an
// editor might strip.
//
// On a mismatch the test writes what it got to Lookups.actual.txt in the test output
// folder, and its message gives the command that shows the difference.

namespace AdvancedViewer.Tests
{
    [TestClass]
    public sealed class LookupsGoldenFileTests
    {
        // 0–19 are the game's breeds, and 20–22 its special ones. The game uses those only
        // as sub breeds, but the lookups take them as a main breed too, so both are covered.
        private const int BreedValueCount = 23;

        private static readonly (string Name, Func<int?, string> Lookup)[] TechLookups =
        [
            (nameof(MRUtilities.GetHit1TechName), MRUtilities.GetHit1TechName),
            (nameof(MRUtilities.GetHit2TechName), MRUtilities.GetHit2TechName),
            (nameof(MRUtilities.GetHeavy1TechName), MRUtilities.GetHeavy1TechName),
            (nameof(MRUtilities.GetHeavy2TechName), MRUtilities.GetHeavy2TechName),
            (nameof(MRUtilities.GetWither1TechName), MRUtilities.GetWither1TechName),
            (nameof(MRUtilities.GetWither2TechName), MRUtilities.GetWither2TechName),
            (nameof(MRUtilities.GetRanged1TechName), MRUtilities.GetRanged1TechName),
            (nameof(MRUtilities.GetRanged2TechName), MRUtilities.GetRanged2TechName),
            (nameof(MRUtilities.GetSpecial1TechName), MRUtilities.GetSpecial1TechName),
            (nameof(MRUtilities.GetSpecial2TechName), MRUtilities.GetSpecial2TechName),
        ];

        [TestMethod]
        public void Lookups_match_the_golden_file()
        {
            string goldenPath = Path.Combine(AppContext.BaseDirectory, "Golden", "Lookups.txt");
            string actualPath = Path.Combine(AppContext.BaseDirectory, "Lookups.actual.txt");

            List<string> actual = WriteEveryLookup();
            // Compare line by line, so the golden file's line endings don't matter.
            string[] golden = File.Exists(goldenPath) ? File.ReadAllLines(goldenPath) : [];

            if (actual.SequenceEqual(golden))
            {
                return;
            }

            File.WriteAllLines(actualPath, actual);
            Assert.Fail(
                "The lookups' output differs from AdvancedViewer.Tests/Golden/Lookups.txt. "
                + "To see how, run from the repo root:\n"
                + $"  git diff --no-index AdvancedViewer.Tests/Golden/Lookups.txt \"{actualPath.Replace('\\', '/')}\"");
        }

        private static List<string> WriteEveryLookup()
        {
            List<string> lines = [];

            for (int main = 0; main < BreedValueCount; main++)
            {
                for (int sub = 0; sub < BreedValueCount; sub++)
                {
                    lines.Add($"FormatBreedName({main}, {sub}) = \"{MRUtilities.FormatBreedName(main, sub)}\"");
                }
            }

            foreach ((string name, Func<int?, string> lookup) in TechLookups)
            {
                for (int main = 0; main < BreedValueCount; main++)
                {
                    lines.Add($"{name}({main}) = \"{lookup(main)}\"");
                }
            }

            return lines;
        }
    }
}
