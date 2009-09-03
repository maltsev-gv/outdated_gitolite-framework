using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common.Helpers;

namespace Resto.UnitTests.Framework.Common.Helpers
{
    public partial class DateTimeHelperTest
    {
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ThrowsArgumentExceptionСurrentMinutesLess0Test()
        {
            DateTimeHelper.CalculateMinutesToAddForRound(-1, 10);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ThrowsArgumentExceptionRoundValueLess0Test()
        {
            DateTimeHelper.CalculateMinutesToAddForRound(12, -2);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ThrowsArgumentExceptionRoundValueEquals0Test()
        {
            DateTimeHelper.CalculateMinutesToAddForRound(14, 0);
        }

        [TestMethod]
        public void CalculateMinutesToAddForRound15Test()
        {
            int value = DateTimeHelper.CalculateMinutesToAddForRound(0, 15);
            Assert.AreEqual(0, value);
            
            value = DateTimeHelper.CalculateMinutesToAddForRound(1, 15);
            Assert.AreEqual(-1, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(7, 15);
            Assert.AreEqual(-7, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(8, 15);
            Assert.AreEqual(7, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(30, 15);
            Assert.AreEqual(0, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(35, 15);
            Assert.AreEqual(-5, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(39, 15);
            Assert.AreEqual(6, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(52, 15);
            Assert.AreEqual(-7, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(53, 15);
            Assert.AreEqual(7, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(56, 15);
            Assert.AreEqual(4, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(65, 15);
            Assert.AreEqual(-5, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(67, 15);
            Assert.AreEqual(-7, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(68, 15);
            Assert.AreEqual(7, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(70, 15);
            Assert.AreEqual(5, value);
        }

        [TestMethod]
        public void CalculateMinutesToAddForRound7Test()
        {
            int value = DateTimeHelper.CalculateMinutesToAddForRound(0, 7);
            Assert.AreEqual(0, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(1, 7);
            Assert.AreEqual(-1, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(3, 7);
            Assert.AreEqual(-3, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(4, 7);
            Assert.AreEqual(3, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(57, 7);
            Assert.AreEqual(-1, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(59, 7);
            Assert.AreEqual(-3, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(60, 7);
            Assert.AreEqual(3, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(62, 7);
            Assert.AreEqual(1, value);
        }

    }
}
