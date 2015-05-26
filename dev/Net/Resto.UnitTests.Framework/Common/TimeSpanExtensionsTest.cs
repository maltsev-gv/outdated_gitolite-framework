using System;
using NUnit.Framework;
using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestFixture]
    public sealed class TimeSpanExtensionsTest
    {
        [Test]
        public void TimeSpanExtensions_TruncateToDays()
        {
            Assert.AreEqual(new TimeSpan(1, 0, 0, 0), new TimeSpan(1, 19, 45, 50, 700).TruncateToDays());
        }

        [Test]
        public void TimeSpanExtensions_TruncateToHours()
        {
            Assert.AreEqual(new TimeSpan(1, 19, 0, 0), new TimeSpan(1, 19, 45, 50, 700).TruncateToHours());
        }

        [Test]
        public void TimeSpanExtensions_TruncateToMinutes()
        {
            Assert.AreEqual(new TimeSpan(1, 19, 45, 0), new TimeSpan(1, 19, 45, 50, 700).TruncateToMinutes());
        }

        [Test]
        public void TimeSpanExtensions_TruncateToSeconds()
        {
            Assert.AreEqual(new TimeSpan(1, 19, 45, 50), new TimeSpan(1, 19, 45, 50, 700).TruncateToSeconds());
        }

        [Test]
        public void TimeSpanExtensions_RoundToDays()
        {
            Assert.AreEqual(new TimeSpan(2, 0, 0, 0), new TimeSpan(2, 11, 59, 59, 999).RoundToDays());
            Assert.AreEqual(new TimeSpan(3, 0, 0, 0), new TimeSpan(2, 12, 0, 0, 0).RoundToDays());
        }

        [Test]
        public void TimeSpanExtensions_RoundToHours()
        {
            Assert.AreEqual(new TimeSpan(2, 11, 0, 0), new TimeSpan(2, 11, 29, 59, 999).RoundToHours());
            Assert.AreEqual(new TimeSpan(2, 12, 0, 0), new TimeSpan(2, 11, 30, 0, 0).RoundToHours());
            Assert.AreEqual(new TimeSpan(3, 0, 0, 0), new TimeSpan(2, 23, 30, 0, 0).RoundToHours());
        }

        [Test]
        public void TimeSpanExtensions_RoundToMinutes()
        {
            Assert.AreEqual(new TimeSpan(2, 11, 45, 0), new TimeSpan(2, 11, 45, 29, 999).RoundToMinutes());
            Assert.AreEqual(new TimeSpan(2, 11, 46, 0), new TimeSpan(2, 11, 45, 30, 0).RoundToMinutes());
            Assert.AreEqual(new TimeSpan(2, 12, 0, 0), new TimeSpan(2, 11, 59, 30, 0).RoundToMinutes());
        }

        [Test]
        public void TimeSpanExtensions_RoundToSeconds()
        {
            Assert.AreEqual(new TimeSpan(2, 11, 45, 20), new TimeSpan(2, 11, 45, 20, 499).RoundToSeconds());
            Assert.AreEqual(new TimeSpan(2, 11, 45, 21), new TimeSpan(2, 11, 45, 20, 500).RoundToSeconds());
            Assert.AreEqual(new TimeSpan(2, 11, 46, 0), new TimeSpan(2, 11, 45, 59, 500).RoundToSeconds());
        }

        [Test]
        public void TimeSpanExtensions_CeilToDays()
        {
            Assert.AreEqual(new TimeSpan(2, 0, 0, 0), new TimeSpan(2, 0, 0, 0, 0).CeilToDays());
            Assert.AreEqual(new TimeSpan(3, 0, 0, 0), new TimeSpan(2, 0, 0, 0, 1).CeilToDays());
        }

        [Test]
        public void TimeSpanExtensions_CeilToHours()
        {
            Assert.AreEqual(new TimeSpan(2, 11, 0, 0), new TimeSpan(2, 11, 0, 0, 0).CeilToHours());
            Assert.AreEqual(new TimeSpan(2, 12, 0, 0), new TimeSpan(2, 11, 0, 0, 1).CeilToHours());
            Assert.AreEqual(new TimeSpan(3, 0, 0, 0), new TimeSpan(2, 23, 0, 0, 1).CeilToHours());
        }

        [Test]
        public void TimeSpanExtensions_CeilToMinutes()
        {
            Assert.AreEqual(new TimeSpan(2, 11, 45, 0), new TimeSpan(2, 11, 45, 0, 0).CeilToMinutes());
            Assert.AreEqual(new TimeSpan(2, 11, 46, 0), new TimeSpan(2, 11, 45, 0, 1).CeilToMinutes());
            Assert.AreEqual(new TimeSpan(2, 12, 0, 0), new TimeSpan(2, 11, 59, 0, 1).CeilToMinutes());
        }

        [Test]
        public void TimeSpanExtensions_CeilToSeconds()
        {
            Assert.AreEqual(new TimeSpan(2, 11, 45, 20), new TimeSpan(2, 11, 45, 20, 0).CeilToSeconds());
            Assert.AreEqual(new TimeSpan(2, 11, 45, 21), new TimeSpan(2, 11, 45, 20, 1).CeilToSeconds());
            Assert.AreEqual(new TimeSpan(2, 11, 46, 0), new TimeSpan(2, 11, 45, 59, 1).CeilToSeconds());
        }
    }
}