using System;
using System.Linq;
using System.Threading;
using AldursLab.WurmApi.Modules.Events;
using AldursLab.WurmApi.Modules.Events.Public;
using AldursLab.WurmApi.Tests.Integration.Builders;
using AldursLab.WurmApi.Tests.Integration.Helpers;
using NUnit.Framework;
using Telerik.JustMock;

namespace AldursLab.WurmApi.Tests.Integration.Scenarios.Events
{
    public class PublicEventInvokerTests
    {
        readonly IWurmApiLogger logger = Mock.Create<IWurmApiLogger>().RedirectToTraceOut();
        PublicEventInvoker invoker;
        EventAwaiter<EventArgs> eventAwaiter;
            
        [SetUp]
        public void Setup()
        {
            invoker = new PublicEventInvoker(new ThreadPoolMarshaller(logger), logger)
            {
                LoopDelayMillis = 1
            };

            eventAwaiter = new EventAwaiter<EventArgs>();
            Foovent += eventAwaiter.Handle;
        }

        [TearDown]
        public void TearDown()
        {
            invoker.Dispose();
        }

        [Test]
        public void InvokesEvents()
        {
            var handle = invoker.Create(OnFoovent, TimeSpan.Zero);
            Assert.That(eventAwaiter.Invocations.Count(), Is.EqualTo(0));

            invoker.Trigger(handle);

            eventAwaiter.WaitInvocations(1);
        }

        [Test]
        public void RespectsEventDelay()
        {
            var handle = invoker.Create(OnFoovent, TimeSpan.FromMilliseconds(500));
            Assert.That(eventAwaiter.Invocations.Count(), Is.EqualTo(0));

            invoker.Trigger(handle);

            eventAwaiter.WaitInvocations(1);

            invoker.Trigger(handle);

            Thread.Sleep(5);
            Assert.That(eventAwaiter.Invocations.Count(), Is.EqualTo(1));

            eventAwaiter.WaitInvocations(2);
        }

        [Test]
        public void BundlesMultipleSignals()
        {
            var handle = invoker.Create(OnFoovent, TimeSpan.FromMilliseconds(500));
            Assert.That(eventAwaiter.Invocations.Count(), Is.EqualTo(0));
            invoker.Trigger(handle);

            eventAwaiter.WaitInvocations(1);

            invoker.Trigger(handle);
            invoker.Trigger(handle);
            invoker.Trigger(handle);

            eventAwaiter.WaitInvocations(2);

            Thread.Sleep(500);

            Assert.That(eventAwaiter.Invocations.Count(), Is.EqualTo(2));
        }

        public event EventHandler<EventArgs> Foovent;

        public virtual void OnFoovent()
        {
            var handler = Foovent;
            handler?.Invoke(this, EventArgs.Empty);
        }
    }
}
