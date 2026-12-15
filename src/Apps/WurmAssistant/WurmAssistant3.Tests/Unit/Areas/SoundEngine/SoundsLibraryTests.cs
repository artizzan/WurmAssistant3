using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AldursLab.Testing;
using AldursLab.WurmAssistant3.Areas.Core;
using AldursLab.WurmAssistant3.Areas.SoundManager;
using NUnit.Framework;
using Telerik.JustMock;
using Telerik.JustMock.AutoMock;
using Telerik.JustMock.Helpers;

namespace AldursLab.WurmAssistant3.Tests.Unit.Areas.SoundEngine
{
    class SoundsLibraryTests : UnitTest<SoundsLibrary>
    {
        DirectoryHandle sourceSoundsDir;
        DirectoryHandle dataDir;
        string soundBankDir;

        [SetUp]
        public void Setup()
        {
            sourceSoundsDir = TempDirectoriesFactory.CreateByUnzippingFile(Path.Combine("Resources", "sounds_wav.7z"));
            dataDir = TempDirectoriesFactory.CreateEmpty();
            var waDataDir = Mock.Create<IWurmAssistantDataDirectory>();
            waDataDir.Arrange(directory => directory.DirectoryPath).Returns(dataDir.FullName);
            Kernel.Bind<IWurmAssistantDataDirectory>().ToConstant(waDataDir);
            soundBankDir = Path.Combine(dataDir.FullName, SoundsLibrary.SoundbankDirName);
        }

        [Test]
        public void AddSound()
        {
            bool eventFired = false;
            Service.SoundsChanged += (sender, args) => eventFired = true;

            var sourcePath = Path.Combine(sourceSoundsDir.FullName, "bvvt.wav");
            var sourceExtension = Path.GetExtension(sourcePath);
            Service.Import(sourcePath);

            var sound = Service.GetAllSounds().Single();
            Assert.That(sound.Name, Is.EqualTo("bvvt"));
            Assert.That(sound.FileFullName.Contains(sound.Id.ToString() + sourceExtension), Is.True);
            Assert.That(File.Exists(Path.Combine(soundBankDir, sound.FileFullName)), Is.True);
            Assert.That(eventFired, Is.True);
        }

        [Test]
        public void ModifySound()
        {
            bool eventFired = false;
            var sound = SetupSingleSound();
            Service.SoundsChanged += (sender, args) => eventFired = true;
            Service.Rename(sound, "test");
            Service.AdjustVolume(sound, 0.9f);

            var verifySound = Service.TryGetSound(sound.Id);
            Assert.That(verifySound, Is.Not.Null);
            Assert.That(verifySound.Name, Is.EqualTo("test"));
            Assert.That(verifySound.AdjustedVolume, Is.EqualTo(0.9f));
            Assert.That(eventFired, Is.True);
        }

        [Test]
        public void RemoveSound()
        {
            bool eventFired = false;
            var sound = SetupSingleSound();
            Service.SoundsChanged += (sender, args) => eventFired = true;
            Service.Remove(sound);

            Assert.That(Service.TryGetSound(sound.Id), Is.Null);
            Assert.That(Service.GetAllSounds().FirstOrDefault(resource => resource.Id == sound.Id), Is.Null);
            Assert.That(eventFired, Is.True);
            Assert.That(Directory.GetFiles(soundBankDir).Length, Is.EqualTo(0));
        }

        ISoundResource SetupSingleSound()
        {
            var sourcePath = Path.Combine(sourceSoundsDir.FullName, "bvvt.wav");
            var sourceExtension = Path.GetExtension(sourcePath);
            Service.Import(sourcePath);
            return Service.GetAllSounds().Single(resource => resource.Name == "bvvt");
        }
    }
}
