using System.IO;
using System.Linq;
using NUnit.Framework;

namespace AldursLab.Testing.Tests.TempDirectoriesTests
{
    [TestFixture]
    public class UnitTests
    {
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
                    TempDirectoriesFactory.CreateByCopy(Path.Combine("TempDirectoriesTests", "SampleSourceDir")))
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
                        "TempDirectoriesTests", "SampleSourceDir")))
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
                    TempDirectoriesFactory.CreateByUnzippingFile(Path.Combine("TempDirectoriesTests",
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
                        "TempDirectoriesTests", "SampleZippedDir.7z")))
            {
                Assert.That(dirhandle.Exists, Is.True, "Directory not created");
                Assert.That(dirhandle.GetFiles().Count(), Is.GreaterThan(0), "No files in temp directory");
            }
            Assert.That(!dirhandle.Exists, Is.True, "Directory not deleted");
        }

        [Test]
        [Ignore("for manual testing only")]
        [Category("Manual")]
        public void AutoCleanupsOnAppDomainExit()
        {
            TempDirectoriesFactory.CreateEmpty();
            // dir should not be there after testing finishes and finalizers run on manager
        }
    }
}
