using NUnit.Framework;

namespace AldursLab.WurmApi.Tests.Integration.Scenarios.Modules.Wurm.LogDefinitions
{
    class WurmLogDefinitionsTests : WurmTests
    {
        IWurmLogDefinitions System => Fixture.WurmApiManager.LogDefinitions;

        [Test]
        public void RecognizesTypes()
        {
            var type = System.TryGetTypeFromLogFileName("_Combat.2012-08.txt");
            Assert.That(type, Is.EqualTo(LogType.Combat));
        }

        [Test]
        public void ReturnsUnspecifiedForUnknown()
        {
            var type = System.TryGetTypeFromLogFileName("nonsense.txt");
            Assert.That(type, Is.EqualTo(LogType.Unspecified));
        }
    }
}
