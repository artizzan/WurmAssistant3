using System.Threading;
using System.Threading.Tasks;
using AldursLab.WurmApi.Tests.Integration.Helpers;
using AldursLab.WurmApi.Utility;
using NUnit.Framework;

namespace AldursLab.WurmApi.Tests.Integration.Scenarios.Utility
{
    public class SignallizableThreadedOperationTests
    {
        [Test]
        public void ExecutesOnSignals()
        {
            int testVal = 0;

            var op = new RepeatableThreadedOperation(() => testVal++);
            Thread.Sleep(100);

            Assert.That(testVal, Is.EqualTo(0));
            op.Signal();
            Thread.Sleep(100);

            Assert.That(testVal, Is.EqualTo(1));
            op.Signal();
            Thread.Sleep(100);

            Assert.That(testVal, Is.EqualTo(2));
        }

        [Test]
        public void SignalledWhileWorking_ExecutesTwice()
        {
            int testVal = 0;
            var op = new RepeatableThreadedOperation(() =>
            {
                Thread.Sleep(100);
                testVal++;
            });
            // signal to begin first operation
            op.Signal();

            // in middle of first operation, signal multiple times
            Thread.Sleep(50);
            op.Signal();
            op.Signal();
            op.Signal();
            op.Signal();

            // after enough time, assert that operation executed twice
            // once at the beginning, once for multiple further signals
            Thread.Sleep(300);
            Assert.That(testVal, Is.EqualTo(2));
        }

        [Test]
        public async Task InitialOperationCanBeAwaited()
        {
            int testVal = 0;
            var op = new RepeatableThreadedOperation(() =>
            {
                testVal++;
            });
            Assert.That(testVal, Is.EqualTo(0));
            Assert.That(op.OperationCompletedAtLeastOnce, Is.False);

            op.Signal();
            await op.OperationCompletedAtLeastOnceAwaiter;

            Assert.That(testVal, Is.EqualTo(1));
            Assert.That(op.OperationCompletedAtLeastOnce, Is.True);

            op.Signal();
            await Task.Delay(100);

            Assert.That(testVal, Is.EqualTo(2));
            Assert.That(op.OperationCompletedAtLeastOnce, Is.True);

            op.Signal();
            await Task.Delay(100);

            Assert.That(testVal, Is.EqualTo(3));
            Assert.That(op.OperationCompletedAtLeastOnce, Is.True);
        }

        [Test]
        public async Task IfFirstOperationFaulted_DoesNotTriggerAwaiter()
        {
            var op = new RepeatableThreadedOperation(() =>
            {
                throw new DummyException();
            });
            op.Signal();

            bool anyAwaiterCompleted = false;
            Task t1 = new Task(async () =>
            {
                await op.OperationCompletedAtLeastOnceAwaiter;
                anyAwaiterCompleted = true;
            }, TaskCreationOptions.LongRunning);
            t1.Start();
            Task t2 = new Task(() =>
            {
                op.WaitSynchronouslyForInitialOperation();
                anyAwaiterCompleted = true;
            }, TaskCreationOptions.LongRunning);
            t2.Start();

            await Task.Delay(200);

            Assert.That(op.OperationCompletedAtLeastOnce, Is.False);
            Assert.That(anyAwaiterCompleted, Is.False);
        }

        [Test]
        public void Disposes()
        {
            var op = new RepeatableThreadedOperation(() =>
            {
            });
            op.Signal();
            Thread.Sleep(100);
            op.Dispose();
        }

        [Test]
        public void Disposes_WhenFaulted()
        {
            var op = new RepeatableThreadedOperation(() =>
            {
                throw new DummyException();
            });
            op.Signal();
            Thread.Sleep(100);
            op.Dispose();
        }
    }
}
