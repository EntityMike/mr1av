// Tool details tests: the name, version, description, and copyright the viewer shows match the
// built file's details, as Windows reads them from its version resource for Properties → Details.
// So nothing the viewer shows can drift from what the file says.

using System.Diagnostics;

namespace AdvancedViewer.Tests
{
    [TestClass]
    public sealed class ToolDetailsTests
    {
        private static readonly FileVersionInfo FileDetails =
            FileVersionInfo.GetVersionInfo(typeof(ToolDetails).Assembly.Location);

        [TestMethod]
        public void The_name_is_the_files_product_name()
        {
            Assert.AreEqual(FileDetails.ProductName, ToolDetails.Name);
        }

        // The product version is the csproj's Version as written. Matching it in three parts also
        // checks that no commit hash was added to it.
        [TestMethod]
        public void The_name_and_version_is_the_product_name_and_its_three_part_version()
        {
            Assert.AreEqual(FileDetails.ProductName + " " + FileDetails.ProductVersion, ToolDetails.NameAndVersion);
        }

        // Windows calls the description "Comments" in the version resource. Properties → Details
        // doesn't show it on Windows 10 and 11, but it's there.
        [TestMethod]
        public void The_description_is_the_files_comments()
        {
            Assert.AreEqual(FileDetails.Comments, ToolDetails.Description);
        }

        [TestMethod]
        public void The_copyright_is_the_files_copyright()
        {
            Assert.AreEqual(FileDetails.LegalCopyright, ToolDetails.Copyright);
        }
    }
}
