using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestClass]
    public sealed class TimeSpanExtensionsTest
    {
        [TestMethod]
        public void TimeSpanExtensions_TruncateToDays()
        {
            Assert.AreEqual(new TimeSpan(1, 0, 0, 0), new TimeSpan(1, 19, 45, 50, 700).TruncateToDays());
        }

        [TestMethod]
        public void TimeSpanExtensions_TruncateToHours()
        {
            Assert.AreEqual(new TimeSpan(1, 19, 0, 0), new TimeSpan(1, 19, 45, 50, 700).TruncateToHours());
        }

        [TestMethod]
        public void TimeSpanExtensions_TruncateToMinutes()
        {
            Assert.AreEqual(new TimeSpan(1, 19, 45, 0), new TimeSpan(1, 19, 45, 50, 700).TruncateToMinutes());
        }

        [TestMethod]
        public void TimeSpanExtensions_TruncateToSeconds()
        {
            Assert.AreEqual(new TimeSpan(1, 19, 45, 50), new TimeSpan(1, 19, 45, 50, 700).TruncateToSeconds());
        }

        [TestMethod]
        public void TimeSpanExtensions_RoundToDays()
        {
            Assert.AreEqual(new TimeSpan(2, 0, 0, 0), new TimeSpan(2, 11, 59, 59, 999).RoundToDays());
            Assert.AreEqual(new TimeSpan(3, 0, 0, 0), new TimeSpan(2, 12, 0, 0, 0).RoundToDays());
        }

        [TestMethod]
        public void TimeSpanExtensions_RoundToHours()
        {
            Assert.AreEqual(new TimeSpan(2, 11, 0, 0), new TimeSpan(2, 11, 29, 59, 999).RoundToHours());
            Assert.AreEqual(new TimeSpan(2, 12, 0, 0), new TimeSpan(2, 11, 30, 0, 0).RoundToHours());
            Assert.AreEqual(new TimeSpan(3, 0, 0, 0), new TimeSpan(2, 23, 30, 0, 0).RoundToHours());
        }

        [TestMethod]
        public void TimeSpanExtensions_RoundToMinutes()
        {
            Assert.AreEqual(new TimeSpan(2, 11, 45, 0), new TimeSpan(2, 11, 45, 29, 999).RoundToMinutes());
            Assert.AreEqual(new TimeSpan(2, 11, 46, 0), new TimeSpan(2, 11, 45, 30, 0).RoundToMinutes());
            Assert.AreEqual(new TimeSpan(2, 12, 0, 0), new TimeSpan(2, 11, 59, 30, 0).RoundToMinutes());
        }

        [TestMethod]
        public void TimeSpanExtensions_RoundToSeconds()
        {
            Assert.AreEqual(new TimeSpan(2, 11, 45, 20), new TimeSpan(2, 11, 45, 20, 499).RoundToSeconds());
            Assert.AreEqual(new TimeSpan(2, 11, 45, 21), new TimeSpan(2, 11, 45, 20, 500).RoundToSeconds());
            Assert.AreEqual(new TimeSpan(2, 11, 46, 0), new TimeSpan(2, 11, 45, 59, 500).RoundToSeconds());
        }
    }
}