using System.IO;
using System.Linq;
using AldursLab.WurmApi.Tests.Integration.TempDirs;
using NUnit.Framework;

namespace AldursLab.WurmApi.Tests.Integration.Scenarios.TempDirectoriesTests
{
    [TestFixture]
    public class UnitTests
    {
        static readonly string LocalTestResourcePath = Path.Combine("Scenarios", "TempDirectoriesTests");

        [Test]
        public void CreateEmpty_CreatesAndCleanups()
        {
            DirectoryHandle dirhandle;
            using (
                 dirhandle = TempDirectoriesFactory.CreateEmpty())
            {
                Assert.That(dirhandle.Exists, Is.True, "Directory not created");
            }
            Assert.That(!dirhandle.Exists, Is.True, "Directory not deleted");
        }

        [Test]
        public void CreateByCopy_WithRelativePath_CreatesAndCleanups()
        {
            DirectoryHandle dirhandle;
            using (
                dirhandle =
                    TempDirectoriesFactory.CreateByCopy(Path.Combine(LocalTestResourcePath, "SampleSourceDir")))
            {
                Assert.That(dirhandle.Exists, Is.True, "Directory not created");
                Assert.That(dirhandle.GetFiles().Count(), Is.GreaterThan(0), "No files in temp directory");
            }
            Assert.That(!dirhandle.Exists, Is.True, "Directory not deleted");
        }

        [Test]
        public void CreateByCopy_WithAbsolutePath_CreatesAndCleanups()
        {
            DirectoryHandle dirhandle;
            using (
                dirhandle =
                    TempDirectoriesFactory.CreateByCopy(Path.Combine(TestContext.CurrentContext.TestDirectory,
                        LocalTestResourcePath, "SampleSourceDir")))
            {
                Assert.That(dirhandle.Exists, Is.True, "Directory not created");
                Assert.That(dirhandle.GetFiles().Count(), Is.GreaterThan(0), "No files in temp directory");
            }
            Assert.That(!dirhandle.Exists, Is.True, "Directory not deleted");
        }

        [Test]
        public void CreateByUnzippingFile_WithRelativePath_CreatesAndCleanups()
        {
            DirectoryHandle dirhandle;
            using (
                dirhandle =
                    TempDirectoriesFactory.CreateByUnzippingFile(Path.Combine(LocalTestResourcePath,
                        "SampleZippedDir.7z")))
            {
                Assert.That(dirhandle.Exists, Is.True, "Directory not created");
                Assert.That(dirhandle.GetFiles().Count(), Is.GreaterThan(0), "No files in temp directory");
            }
            Assert.That(!dirhandle.Exists, Is.True, "Directory not deleted");
        }

        [Test]
        public void CreateByUnzippingFile_WithAbsolutePath_CreatesAndCleanups()
        {
            DirectoryHandle dirhandle;
            using (
                dirhandle =
                    TempDirectoriesFactory.CreateByUnzippingFile(Path.Combine(TestContext.CurrentContext.TestDirectory,
                        LocalTestResourcePath, "SampleZippedDir.7z")))
            {
                Assert.That(dirhandle.Exists, Is.True, "Directory not created");
                Assert.That(dirhandle.GetFiles().Count(), Is.GreaterThan(0), "No files in temp directory");
            }
            Assert.That(!dirhandle.Exists, Is.True, "Directory not deleted");
        }
    }
}
