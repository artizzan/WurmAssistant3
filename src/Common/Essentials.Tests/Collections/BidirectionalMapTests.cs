using System.Collections.Generic;
using AldursLab.Essentials.Collections;
using NUnit.Framework;

namespace AldursLab.Essentials.Tests.Collections
{
    public class BidirectionalMapTests
    {
        BidirectionalMap<int, string> map;

        [SetUp]
        public void Setup()
        {
            map = new BidirectionalMap<int, string>();
        }

        [Test]
        public void AddsAndGets()
        {
            map.Add(1, "1");
            map.Add(2, "2");

            AssertGets(1, "1");
            AssertGets(2, "2");
        }

        [Test]
        public void Removes()
        {
            map.Add(1, "1");
            map.Add(2, "2");
            map.Add(3, "3");

            map.Remove(1);
            map.Remove("3");

            AssertNotGets(1, "1");
            AssertGets(2, "2");
            AssertNotGets(3, "3");
        }

        void AssertGets(int key1, string key2)
        {
            Assert.That(map.GetByKey1(key1), Is.EqualTo(key2));
            Assert.That(map.GetByKey2(key2), Is.EqualTo(key1));

            int outkey1;
            string outkey2;
            var outkey1Result = map.TryGetByKey1(key1, out outkey2);
            var outkey2Result = map.TryGetByKey2(key2, out outkey1);

            Assert.That(outkey1, Is.EqualTo(key1));
            Assert.That(outkey2, Is.EqualTo(key2));
            Assert.That(outkey1Result, Is.True);
            Assert.That(outkey2Result, Is.True);
        }

        void AssertNotGets(int key1, string key2)
        {
            Assert.Throws<KeyNotFoundException>(() => map.GetByKey1(key1));
            Assert.Throws<KeyNotFoundException>(() => map.GetByKey2(key2));

            int outkey1;
            string outkey2;
            var outkey1Result = map.TryGetByKey1(key1, out outkey2);
            var outkey2Result = map.TryGetByKey2(key2, out outkey1);

            Assert.That(outkey1, Is.EqualTo(default(int)));
            Assert.That(outkey2, Is.Null);
            Assert.That(outkey1Result, Is.False);
            Assert.That(outkey2Result, Is.False);
        }
    }
}
