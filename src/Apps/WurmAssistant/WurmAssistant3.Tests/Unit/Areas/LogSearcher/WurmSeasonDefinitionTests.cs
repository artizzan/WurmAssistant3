using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AldursLab.WurmApi;
using AldursLab.WurmAssistant3.Areas.Calendar;
using NUnit.Framework;

namespace AldursLab.WurmAssistant3.Tests.Unit.Areas.LogSearcher
{
    class WurmSeasonDefinitionTests
    {
        [Test]
        public void WhenSameYear_LengthCorrect()
        {
            var def = new WurmSeasonDefinition()
            {
                DayBegin = 5,
                DayEnd = 15
            };

            Assert.That(def.Length, Is.EqualTo(10));
        }

        [Test]
        public void WhenCrossYears_LengthCorrect()
        {
            var def = new WurmSeasonDefinition()
            {
                DayBegin = 250,
                DayEnd = 50
            };

            Assert.That(def.Length, Is.EqualTo(WurmCalendar.DaysInYear - 250 + 50));
        }
    }
}
