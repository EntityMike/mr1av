// Update check tests: whether a release's tag is newer than the running version, which decides
// whether the update notice shows. No network: the check's request isn't tested here.

namespace AdvancedViewer.Tests
{
    [TestClass]
    public sealed class UpdateCheckTests
    {
        // The running version as the assembly gives it, with all four parts.
        private static readonly Version Running = new Version(1, 3, 0, 0);

        [TestMethod]
        public void A_newer_tag_is_the_newer_release()
        {
            Assert.AreEqual(new Version(1, 4, 0), UpdateCheck.NewerRelease("1.4.0", Running));
        }

        [TestMethod]
        public void An_equal_tag_is_no_newer_release()
        {
            Assert.IsNull(UpdateCheck.NewerRelease("1.3.0", Running));
        }

        [TestMethod]
        public void An_older_tag_is_no_newer_release()
        {
            Assert.IsNull(UpdateCheck.NewerRelease("1.2.0", Running));
        }

        [TestMethod]
        [DataRow("latest")]
        [DataRow("")]
        [DataRow(null)]
        public void An_unreadable_empty_or_missing_tag_is_no_newer_release(string? tag)
        {
            Assert.IsNull(UpdateCheck.NewerRelease(tag, Running));
        }

        // Tags are plain versions, and a leading v isn't stripped, so such a release shows no
        // notice. ADR 0002 says why.
        [TestMethod]
        public void A_v_tag_is_no_newer_release()
        {
            Assert.IsNull(UpdateCheck.NewerRelease("v1.4.0", Running));
        }

        // Version counts a missing part as lower than 0, so 1.3.0 and 1.3.0.0 differ unless both
        // are cut to three parts first.
        [TestMethod]
        public void A_three_part_tag_equals_the_same_four_part_version()
        {
            Assert.IsNull(UpdateCheck.NewerRelease("1.3.0", Running));
            Assert.IsNull(UpdateCheck.NewerRelease("1.3.0.0", new Version(1, 3, 0)));
        }

        [TestMethod]
        public void The_newer_release_has_three_parts()
        {
            Assert.AreEqual(new Version(1, 4, 0), UpdateCheck.NewerRelease("1.4.0.0", Running));
        }
    }
}
