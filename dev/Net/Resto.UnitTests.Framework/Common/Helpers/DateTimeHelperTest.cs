using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common.Helpers;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Helpers
{
    /// <summary>
    /// Summary description for DateTimeHelperTest
    /// </summary>
    [TestClass]
    public class DateTimeHelperTest
    {
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void DateTimeHelper_CalculateMinutesToAddForRound_ThrowsArgumentExceptionСurrentMinutesLess0()
        {
            DateTimeHelper.CalculateMinutesToAddForRound(-1, 10);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void DateTimeHelper_CalculateMinutesToAddForRound_ThrowsArgumentExceptionRoundValueLess0()
        {
            DateTimeHelper.CalculateMinutesToAddForRound(12, -2);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void DateTimeHelper_CalculateMinutesToAddForRound_ThrowsArgumentExceptionRoundValueEquals0()
        {
            DateTimeHelper.CalculateMinutesToAddForRound(14, 0);
        }

        [TestMethod]
        public void DateTimeHelper_CalculateMinutesToAddForRound_ForRoundValue15()
        {
            const int roundValue = 15;

            int value = DateTimeHelper.CalculateMinutesToAddForRound(0, roundValue);
            Assert.AreEqual(0, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(1, roundValue);
            Assert.AreEqual(-1, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(7, roundValue);
            Assert.AreEqual(-7, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(8, roundValue);
            Assert.AreEqual(7, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(roundValue, roundValue);
            Assert.AreEqual(0, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(30, roundValue);
            Assert.AreEqual(0, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(35, roundValue);
            Assert.AreEqual(-5, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(39, roundValue);
            Assert.AreEqual(6, value);

            value = DateTimeHelper.CalculateMinutesToAddForRound(52, roundValue);
            Assert.AreEqual(value, -7);

            value = DateTimeHelper.CalculateMinutesToAddForRound(53, roundValue);
            Assert.AreEqual(value, 7);

            value = DateTimeHelper.CalculateMinutesToAddForRound(56, roundValue);
            Assert.AreEqual(value, 4);

            value = DateTimeHelper.CalculateMinutesToAddForRound(65, roundValue);
            Assert.AreEqual(value, -5);

            value = DateTimeHelper.CalculateMinutesToAddForRound(67, roundValue);
            Assert.AreEqual(value, -7);

            value = DateTimeHelper.CalculateMinutesToAddForRound(68, roundValue);
            Assert.AreEqual(value, 7);

            value = DateTimeHelper.CalculateMinutesToAddForRound(70, roundValue);
            Assert.AreEqual(value, 5);
        }

        [TestMethod]
        public void DateTimeHelper_CalculateMinutesToAddForRound_ForRoundValue7()
        {
            const int roundValue = 7;

            int value = DateTimeHelper.CalculateMinutesToAddForRound(0, roundValue);
            Assert.AreEqual(value, 0);

            value = DateTimeHelper.CalculateMinutesToAddForRound(1, roundValue);
            Assert.AreEqual(value, -1);

            value = DateTimeHelper.CalculateMinutesToAddForRound(3, roundValue);
            Assert.AreEqual(value, -3);

            value = DateTimeHelper.CalculateMinutesToAddForRound(4, roundValue);
            Assert.AreEqual(value, 3);

            value = DateTimeHelper.CalculateMinutesToAddForRound(roundValue, roundValue);
            Assert.AreEqual(value, 0);

            value = DateTimeHelper.CalculateMinutesToAddForRound(57, roundValue);
            Assert.AreEqual(value, - 1);

            value = DateTimeHelper.CalculateMinutesToAddForRound(59, roundValue);
            Assert.AreEqual(value, -3);

            value = DateTimeHelper.CalculateMinutesToAddForRound(60, roundValue);
            Assert.AreEqual(value, 3);

            value = DateTimeHelper.CalculateMinutesToAddForRound(62, roundValue);
            Assert.AreEqual(value, 1);
        }

        [TestMethod]
        public void DateTimeHelper_CalculateMinutesToAddForRound_ForRoundValue16()
        {
            const int roundValue = 16;
            int value = DateTimeHelper.CalculateMinutesToAddForRound(0, roundValue);
            Assert.AreEqual(value, 0);

            value = DateTimeHelper.CalculateMinutesToAddForRound(1, roundValue);
            Assert.AreEqual(value, -1);

            value = DateTimeHelper.CalculateMinutesToAddForRound(7, roundValue);
            Assert.AreEqual(value, -7);

            value = DateTimeHelper.CalculateMinutesToAddForRound(8, roundValue);
            Assert.AreEqual(value, 8);

            value = DateTimeHelper.CalculateMinutesToAddForRound(9, roundValue);
            Assert.AreEqual(value, 7);

            value = DateTimeHelper.CalculateMinutesToAddForRound(roundValue, roundValue);
            Assert.AreEqual(value, 0);
        }

        [TestMethod]
        public void DateTimeHelper_RoundToMinutes_ForDateTime()
        {
            const int roundValue = 15;

            DateTime source = Randomizer.GetRandomDateTime();
            DateTime dateTime = new DateTime(source.Year, source.Month, source.Day, source.Hour, 1, 32);
            dateTime = DateTimeHelper.RoundToMinutes(dateTime, roundValue);
            Assert.AreEqual(0, dateTime.Minute);

            source = Randomizer.GetRandomDateTime();
            dateTime = new DateTime(source.Year, source.Month, source.Day, source.Hour, 8, 16);
            dateTime = DateTimeHelper.RoundToMinutes(dateTime, roundValue);
            Assert.AreEqual(roundValue, dateTime.Minute);

            source = Randomizer.GetRandomDateTime();
            dateTime = new DateTime(source.Year, source.Month, source.Day, source.Hour, roundValue, 0);
            dateTime = DateTimeHelper.RoundToMinutes(dateTime, roundValue);
            Assert.AreEqual(roundValue, dateTime.Minute);

            source = Randomizer.GetRandomDateTime();
            dateTime = new DateTime(source.Year, source.Month, source.Day, source.Hour, roundValue + 7, 30);
            dateTime = DateTimeHelper.RoundToMinutes(dateTime, roundValue);
            Assert.AreEqual(roundValue, dateTime.Minute);

            source = Randomizer.GetRandomDateTime();
            dateTime = new DateTime(source.Year, source.Month, source.Day, source.Hour, 58, 29);
            dateTime = DateTimeHelper.RoundToMinutes(dateTime, roundValue);
            Assert.AreEqual(dateTime.Hour, source.Hour + 1);
            Assert.AreEqual(0, dateTime.Minute);
        }

        [TestMethod]
        public void DateTimeHelper_RoundToMinutes_ForTimeSpan()
        {
            const int roundValue = 15;
            
            TimeSpan timeSpan = new TimeSpan(0, 0, roundValue, 0);
            TimeSpan actual = DateTimeHelper.RoundToMinutes(timeSpan, roundValue);
            Assert.AreEqual(new TimeSpan(0, 0, roundValue, 0), actual);

            timeSpan = new TimeSpan(0, 0, roundValue + 7, 0);
            actual = DateTimeHelper.RoundToMinutes(timeSpan, roundValue);
            Assert.AreEqual(new TimeSpan(0, 0, roundValue, 0), actual);

            timeSpan = new TimeSpan(0, 0, roundValue + 8, 0);
            actual = DateTimeHelper.RoundToMinutes(timeSpan, roundValue);
            Assert.AreEqual(new TimeSpan(0, 0, 2 * roundValue, 0), actual);

            
            
            timeSpan = new TimeSpan(0, 0, 2 * roundValue, 0);
            actual = DateTimeHelper.RoundToMinutes(timeSpan, roundValue);
            Assert.AreEqual(new TimeSpan(0, 0, 2 * roundValue, 0), actual);

            timeSpan = new TimeSpan(0, 0, 2 * roundValue + 7, 0);
            actual = DateTimeHelper.RoundToMinutes(timeSpan, roundValue);
            Assert.AreEqual(new TimeSpan(0, 0, 2 * roundValue, 0), actual);

            timeSpan = new TimeSpan(0, 0, 2 * roundValue + 8, 0);
            actual = DateTimeHelper.RoundToMinutes(timeSpan, roundValue);
            Assert.AreEqual(new TimeSpan(0, 0, 3 * roundValue, 0), actual);



            timeSpan = new TimeSpan(0, 0, 5 * roundValue, 0);
            actual = DateTimeHelper.RoundToMinutes(timeSpan, roundValue);
            Assert.AreEqual(new TimeSpan(0, 0, 5 * roundValue, 0), actual);

            timeSpan = new TimeSpan(0, 0, 5 * roundValue + 7, 0);
            actual = DateTimeHelper.RoundToMinutes(timeSpan, roundValue);
            Assert.AreEqual(new TimeSpan(0, 0, 5 * roundValue, 0), actual);

            timeSpan = new TimeSpan(0, 0, 5 * roundValue + 8, 0);
            actual = DateTimeHelper.RoundToMinutes(timeSpan, roundValue);
            Assert.AreEqual(new TimeSpan(0, 0, 6 * roundValue, 0), actual);

        }

        
    }
}
