using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace AldursLab.WurmApi.Tests.Integration.Scenarios.Modules.Wurm.LogsHistory
{
    [TestFixture(Platform.Windows)]
    [TestFixture(Platform.Linux)]
    class WurmLogsHistoryTests : WurmTests
    {
        public WurmLogsHistoryTests(Platform targetPlatform) : base(targetPlatform)
        {}

        public IWurmLogsHistory System => Fixture.WurmApiManager.LogsHistory;

        [SetUp]
        public void Setup()
        {
            ClientMock.PopulateFromZip(Path.Combine(TestPaksZippedDirFullPath, "logs-samples-realdata.7z"));
        }

        [TearDown]
        public void Teardown()
        {
        }

        [Test]
        public async Task Scans()
        {
            var results = await System.ScanAsync(new LogSearchParameters()
            {
                MinDate = DateTime.MinValue,
                MaxDate = DateTime.MaxValue,
                CharacterName = "Testguy",
                LogType = LogType.Skills
            });
            Assert.That(results.Any(), Is.True);
        }

        [Test]
        public async Task RetrievesCorrectData_MonthlyFile_FullMonth(
            [Values(ScanResultOrdering.Ascending, ScanResultOrdering.Descending)] ScanResultOrdering ordering)
        {
            var results = await System.ScanAsync(new LogSearchParameters()
            {
                MinDate = new DateTime(2012, 8, 1),
                MaxDate = new DateTime(2012, 8, 31),
                CharacterName = "testguy",
                LogType = LogType.Skills,
                ScanResultOrdering = ordering
            });
            Assert.That(results.Count, Is.EqualTo(62));

            LogEntry alphaBoundary;
            LogEntry betaBoundary;
            if (ordering == ScanResultOrdering.Ascending)
            {
                alphaBoundary = results.First();
                betaBoundary = results.Last();
            }
            else
            {
                alphaBoundary = results.Last();
                betaBoundary = results.First();
            }

            Assert.That(betaBoundary.Timestamp, Is.EqualTo(new DateTime(2012, 8, 27, 1, 17, 51)));
            Assert.That(betaBoundary.Content, Is.EqualTo("Paving increased  to 19"));
            Assert.That(alphaBoundary.Timestamp, Is.EqualTo(new DateTime(2012, 8, 18, 17, 28, 19)));
            Assert.That(alphaBoundary.Content, Is.EqualTo("First aid increased by 0,0124 to 23,392"));
        }

        [Test]
        public async Task RetrievesCorrectData_MonthlyFile_SingleDay([Values(ScanResultOrdering.Ascending, ScanResultOrdering.Descending)] ScanResultOrdering ordering)
        {
            var results = await System.ScanAsync(new LogSearchParameters()
            {
                MinDate = new DateTime(2012, 8, 19),
                MaxDate = new DateTime(2012, 8, 19),
                CharacterName = "Testguy",
                LogType = LogType.Skills,
                ScanResultOrdering = ordering
            });
            Assert.That(results.Count, Is.EqualTo(8));

            LogEntry alphaBoundary;
            LogEntry betaBoundary;
            if (ordering == ScanResultOrdering.Ascending)
            {
                alphaBoundary = results.First();
                betaBoundary = results.Last();
            }
            else
            {
                alphaBoundary = results.Last();
                betaBoundary = results.First();
            }

            Assert.That(betaBoundary.Timestamp, Is.EqualTo(new DateTime(2012, 8, 19, 23, 53, 27)));
            Assert.That(betaBoundary.Content, Is.EqualTo("Mind increased  to 27"));
            Assert.That(alphaBoundary.Timestamp, Is.EqualTo(new DateTime(2012, 8, 19, 0, 9, 44)));
            Assert.That(alphaBoundary.Content, Is.EqualTo("Miscellaneous items increased by 0,0105 to 52,467"));
        }

        [Test]
        public async Task RetrievesCorrectData_DailyFile_SingleDay([Values(ScanResultOrdering.Ascending, ScanResultOrdering.Descending)] ScanResultOrdering ordering)
        {
            var results = await System.ScanAsync(new LogSearchParameters()
            {
                MinDate = new DateTime(2012, 9, 22),
                MaxDate = new DateTime(2012, 9, 22),
                CharacterName = "Testguy",
                LogType = LogType.Skills,
                ScanResultOrdering = ordering
            });
            Assert.That(results.Count, Is.EqualTo(18));

            LogEntry alphaBoundary;
            LogEntry betaBoundary;
            if (ordering == ScanResultOrdering.Ascending)
            {
                alphaBoundary = results.First();
                betaBoundary = results.Last();
            }
            else
            {
                alphaBoundary = results.Last();
                betaBoundary = results.First();
            }

            Assert.That(betaBoundary.Timestamp, Is.EqualTo(new DateTime(2012, 9, 22, 22, 51, 57)));
            Assert.That(betaBoundary.Content, Is.EqualTo("Healing increased by 0,104 to 12,295"));
            Assert.That(alphaBoundary.Timestamp, Is.EqualTo(new DateTime(2012, 9, 22, 19, 05, 44)));
            Assert.That(alphaBoundary.Content, Is.EqualTo("Mining increased by 0,104 to 47,472"));
        }

        [Test]
        public async Task RetrievesCorrectData_MixedFiles_ManyDays([Values(ScanResultOrdering.Ascending, ScanResultOrdering.Descending)] ScanResultOrdering ordering)
        {
            var results = await System.ScanAsync(new LogSearchParameters()
            {
                MinDate = new DateTime(2011, 8, 22),
                MaxDate = new DateTime(2013, 9, 22),
                CharacterName = "Testguy",
                LogType = LogType.Skills,
                ScanResultOrdering = ordering
            });
            Assert.That(results.Count, Is.EqualTo(62 + 57 + 18 + 9 + 142));

            LogEntry alphaBoundary;
            LogEntry betaBoundary;
            if (ordering == ScanResultOrdering.Ascending)
            {
                alphaBoundary = results.First();
                betaBoundary = results.Last();
            }
            else
            {
                alphaBoundary = results.Last();
                betaBoundary = results.First();
            }

            Assert.That(betaBoundary.Timestamp, Is.EqualTo(new DateTime(2012, 9, 23, 23, 37, 13)));
            Assert.That(betaBoundary.Content, Is.EqualTo("Gardening increased by 0,106 to 26,977"));
            Assert.That(alphaBoundary.Timestamp, Is.EqualTo(new DateTime(2012, 8, 18, 17, 28, 19)));
            Assert.That(alphaBoundary.Content, Is.EqualTo("First aid increased by 0,0124 to 23,392"));
        }

        [Test]
        public async Task ScansAreCancellable()
        {
            var cts = new CancellationTokenSource();
            cts.Cancel();
            var resultsAwaiter = System.ScanAsync(new LogSearchParameters()
            {
                MinDate = DateTime.MinValue,
                MaxDate = DateTime.MaxValue,
                CharacterName = "Testguy",
                LogType = LogType.Skills
            }, cts.Token);
            try
            {
                await resultsAwaiter;
                Assert.Fail("no exception thrown");
            }
            catch (Exception exception)
            {
                Assert.That(exception, Is.TypeOf<OperationCanceledException>());
            }
        }

        [Test]
        public void Scans_Synchronously()
        {
            var results = System.Scan(new LogSearchParameters()
            {
                MinDate = DateTime.MinValue,
                MaxDate = DateTime.MaxValue,
                CharacterName = "Testguy",
                LogType = LogType.Skills
            });
            Assert.That(results.Any(), Is.True);
        }

        [Test]
        public void Scans_SynchronousScansAreCancellable()
        {
            var cts = new CancellationTokenSource();
            cts.Cancel();
            try
            {
                System.Scan(new LogSearchParameters()
                {
                    MinDate = DateTime.MinValue,
                    MaxDate = DateTime.MaxValue,
                    CharacterName = "Testguy",
                    LogType = LogType.Skills
                },
                    cts.Token);
                Assert.Fail("no exception thrown");
            }
            catch (Exception exception)
            {
                Assert.That(exception, Is.TypeOf<OperationCanceledException>());
            }
        }
    }
}
