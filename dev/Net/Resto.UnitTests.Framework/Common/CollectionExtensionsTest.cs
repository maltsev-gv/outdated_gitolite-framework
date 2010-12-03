using System;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;
using System.Collections.Generic;
using Resto.Framework.Common;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common
{
    [TestFixture]
    public sealed class CollectionExtensionsTest : TestBase
    {
        private sealed class TestData
        {
            public bool Bool { get; set; }
        }

        [Test]
        [Ignore("Тест производительности.")]
        public void BinaryOrderBy_Perfomance()
        {
            const int count = 1000000;
            var list = new List<TestData>(count);
            Enumerable.Range(0, count).Run(i => list.Add(new TestData { Bool = Rand.GetRandomBool() }));
            
            var sw = Stopwatch.StartNew();
            list.BinaryOrderBy(i => i.Bool).ToList();
            Debug.WriteLine("BinaryOrderBy time: " + sw.ElapsedMilliseconds);

            sw = Stopwatch.StartNew();
            list.OrderBy(i => i.Bool).ToList();
            Debug.WriteLine("OrderBy time: " + sw.ElapsedMilliseconds);
        }

        [Test]
        public void BinaryOrderBy([Random(0, 100, 5)] int testDataLength)
        {
            var list = new List<TestData>(testDataLength);
            Enumerable.Range(0, testDataLength).Run(i => list.Add(new TestData { Bool = Rand.GetRandomBool() }));

            CheckBinaryOrderBy(list, data => data.Bool);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void BinaryOrderBy_SourceNull()
        {
            IList<TestData> sources = null;
            sources.OrderBy(i => i.Bool).ToList();
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void BinarOrderBy_SelectorNull()
        {
            var sources = new List<TestData>();
            Func<TestData, bool> selector = null;
            sources.OrderBy(selector).ToList();
        }

        private static void CheckBinaryOrderBy(IList<TestData> source, Func<TestData, bool> selector)
        {
            var ordered = source.BinaryOrderBy(selector).ToList();
            EnumerableAssert.AreEquivalent(source, ordered, (arg1, arg2) => arg1.Equals(arg2));

            Func<TestData, bool> notSelector = i => !selector(i);
            var falseCount = source.Count(notSelector);
            // вначале должны идти falseCount объектов для которых selector == false (notSelector == true)
            Assert.AreEqual(falseCount, ordered.Take(falseCount).Count(notSelector));
        }
    }
}
