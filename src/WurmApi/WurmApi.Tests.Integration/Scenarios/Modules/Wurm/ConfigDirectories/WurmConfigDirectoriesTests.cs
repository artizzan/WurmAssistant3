using System.Linq;
using AldursLab.WurmApi.Modules.Events.Internal.Messages;
using AldursLab.WurmApi.Tests.Integration.Helpers;
using NUnit.Framework;

namespace AldursLab.WurmApi.Tests.Integration.Scenarios.Modules.Wurm.ConfigDirectories
{
    class WurmConfigDirectoriesTests : WurmTests
    {
        // assumption: normalization convention for WurmApi is ToUpperInvariant

        // property-redirect to enable some setup, before wurmapi init 
        IWurmConfigDirectories System => Fixture.WurmApiManager.WurmConfigDirectories;

        [Test]
        public void ReturnsNormalizedNames()
        {
            var realdirnames = SetupDefaultConfigs().Select(s => s.ToUpperInvariant()).OrderBy(s => s).ToArray();
            var dirnames = System.AllDirectoryNamesNormalized.OrderBy(s => s).ToArray();
            Assert.That(dirnames, Is.EqualTo(realdirnames));
        }

        [Test]
        public void ReturnsFullPaths()
        {
            SetupDefaultConfigs();
            var realdirfullpaths = Fixture.WurmClientMock.Configs.Select(s => s.ConfigDir.FullName).OrderBy(s => s).ToArray();
            var dirpaths = System.AllDirectoriesFullPaths.OrderBy(s => s).ToArray();
            Assert.That(dirpaths, Is.EqualTo(realdirfullpaths));
        }

        [Test]
        public void TriggersOnChanged()
        {
            var subscriber = new Subscriber<ConfigDirectoriesChanged>(Fixture.WurmApiManager.InternalEventAggregator);
            var batman = ClientMock.AddConfig("batmobile");
            subscriber.WaitMessages(1);

            // verifying event sent
            Assert.That(subscriber.ReceivedMessages.Count(), Is.GreaterThan(0));

            // verifying data updated
            var allConfigs = System.AllConfigNames.ToList();
            var allDirFullPaths = System.AllDirectoriesFullPaths.ToList();
            var allDirNames = System.AllDirectoryNamesNormalized.ToList();
            Assert.That(allConfigs, Has.Member(batman.NameNormalized).And.Count.EqualTo(1));
            Assert.That(allDirFullPaths, Has.Member(batman.ConfigDir.FullName).And.Count.EqualTo(1));
            Assert.That(allDirNames, Has.Member(batman.ConfigDir.Name.ToUpperInvariant()).And.Count.EqualTo(1));
        }

        [Test]
        public void GetsGamesettingsWhenFileExists()
        {
            var config = ClientMock.AddConfig("batmobile");
            var realPath = config.GameSettings.GameSettingsTxt.FullName;
            var dir1 = System.GetGameSettingsFileFullPathForConfigName("batmobile");
            var dir2 = System.GetGameSettingsFileFullPathForConfigName("Batmobile");
            var dir3 = System.GetGameSettingsFileFullPathForConfigName("BATMOBILE");
            Assert.That(dir1, Is.EqualTo(realPath));
            Assert.That(dir2, Is.EqualTo(realPath));
            Assert.That(dir3, Is.EqualTo(realPath));
        }

        [Test]
        public void ThrowsWhenGamesettingsNotExist()
        {
            Assert.Catch<WurmApiException>(() => System.GetGameSettingsFileFullPathForConfigName("notexisting"));
        }

        string[] SetupDefaultConfigs()
        {
            ClientMock.AddConfig("foo");
            ClientMock.AddConfig("bar");
            return new string[] { "foo", "bar" };
        }
    }
}
