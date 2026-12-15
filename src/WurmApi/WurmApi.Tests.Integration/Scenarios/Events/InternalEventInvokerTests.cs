using System;
using System.Linq;
using System.Threading;
using AldursLab.WurmApi.Modules.Events;
using AldursLab.WurmApi.Modules.Events.Internal;
using AldursLab.WurmApi.Modules.Events.Internal.Messages;
using AldursLab.WurmApi.Tests.Integration.Builders;
using AldursLab.WurmApi.Tests.Integration.Helpers;
using NUnit.Framework;
using Telerik.JustMock;

namespace AldursLab.WurmApi.Tests.Integration.Scenarios.Events
{
    public class InternalEventInvokerTests
    {
        readonly IWurmApiLogger logger = Mock.Create<IWurmApiLogger>().RedirectToTraceOut();
        InternalEventInvoker invoker;
        InternalEventAggregator eventAggregator;
        Subscriber<TestMessage> receiver;
        readonly Func<Message> messageFactory = () => new TestMessage();
            
        [SetUp]
        public void Setup()
        {
            eventAggregator = new InternalEventAggregator();
            receiver = new Subscriber<TestMessage>(eventAggregator);
            //receiver = new MessageReceiver(eventAggregator);
            invoker = new InternalEventInvoker(eventAggregator, logger, new ThreadPoolMarshaller(logger))
            {
                LoopDelayMillis = 1
            };
        }

        [TearDown]
        public void TearDown()
        {
            invoker.Dispose();
        }

        [Test]
        public void InvokesEvents()
        {
            var handle = invoker.Create(messageFactory, TimeSpan.Zero);
            
            Assert.That(receiver.ReceivedMessages.Count(), Is.EqualTo(0));

            invoker.Trigger(handle);

            receiver.WaitMessages(1);
        }

        [Test]
        public void RespectsEventDelay()
        {
            var handle = invoker.Create(messageFactory, TimeSpan.FromMilliseconds(1000));
            Assert.That(receiver.ReceivedMessages.Count(), Is.EqualTo(0));

            invoker.Trigger(handle);
            receiver.WaitMessages(1);

            invoker.Trigger(handle);
            Thread.Sleep(10);
            Assert.That(receiver.ReceivedMessages.Count(), Is.EqualTo(1));

            receiver.WaitMessages(2);
        }

        [Test]
        public void BundlesMultipleSignals()
        {
            var handle = invoker.Create(messageFactory, TimeSpan.FromMilliseconds(1000));
            Assert.That(receiver.ReceivedMessages.Count(), Is.EqualTo(0));
            invoker.Trigger(handle);
            receiver.WaitMessages(1);

            invoker.Trigger(handle);
            invoker.Trigger(handle);
            invoker.Trigger(handle);

            receiver.WaitMessages(2);
            Thread.Sleep(500);
            Assert.That(receiver.ReceivedMessages.Count(), Is.EqualTo(2));
        }

        class TestMessage : Message { }
    }
}