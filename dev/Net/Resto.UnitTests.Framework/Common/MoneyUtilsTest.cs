using System;
using System.Globalization;
using NUnit.Framework;
using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestFixture]
    public sealed class MoneyUtilsTest
    {
        #region Tests

        #region MoneyRound
        [Test]
        public void MoneyRoundTest()
        {
            var sum = 0m;
            Assert.AreEqual(0m, sum.MoneyRound(2, 0m));
            Assert.AreEqual(0m, sum.MoneyRound(2, 0.5m));
            Assert.AreEqual(0m, sum.MoneyRound(2, 5m));
            Assert.AreEqual(0m, sum.MoneyRound(2, 50m));

            Assert.AreEqual(0m, sum.MoneyRound(1, 0m));
            Assert.AreEqual(0m, sum.MoneyRound(1, 0.5m));
            Assert.AreEqual(0m, sum.MoneyRound(1, 5m));
            Assert.AreEqual(0m, sum.MoneyRound(1, 50m));

            Assert.AreEqual(0m, sum.MoneyRound(0, 0m));
            Assert.AreEqual(0m, sum.MoneyRound(0, 0.5m));
            Assert.AreEqual(0m, sum.MoneyRound(0, 5m));
            Assert.AreEqual(0m, sum.MoneyRound(0, 50m));

            Assert.AreEqual(0m, sum.MoneyRound(-1, 0m));
            Assert.AreEqual(0m, sum.MoneyRound(-1, 0.5m));
            Assert.AreEqual(0m, sum.MoneyRound(-1, 5m));
            Assert.AreEqual(0m, sum.MoneyRound(-1, 50m));

            Assert.AreEqual(0m, sum.MoneyRound(-2, 0m));
            Assert.AreEqual(0m, sum.MoneyRound(-2, 0.5m));
            Assert.AreEqual(0m, sum.MoneyRound(-2, 5m));
            Assert.AreEqual(0m, sum.MoneyRound(-2, 50m));

            Assert.AreEqual(0m, sum.MoneyRound(-3, 0m));
            Assert.AreEqual(0m, sum.MoneyRound(-3, 0.5m));
            Assert.AreEqual(0m, sum.MoneyRound(-3, 5m));
            Assert.AreEqual(0m, sum.MoneyRound(-3, 50m));


            sum = 2345.561m;
            Assert.AreEqual(2345.56m, sum.MoneyRound(2, 0m));
            Assert.AreEqual(2345.5m, sum.MoneyRound(2, 0.5m));
            Assert.AreEqual(2345m, sum.MoneyRound(2, 5m));
            Assert.AreEqual(2350m, sum.MoneyRound(2, 50m));

            Assert.AreEqual(2345.6m, sum.MoneyRound(1, 0m));
            Assert.AreEqual(2345.5m, sum.MoneyRound(1, 0.5m));
            Assert.AreEqual(2345m, sum.MoneyRound(1, 5m));
            Assert.AreEqual(2350m, sum.MoneyRound(1, 50m));

            Assert.AreEqual(2346m, sum.MoneyRound(0, 0m));
            Assert.AreEqual(2346m, sum.MoneyRound(0, 0.5m));
            Assert.AreEqual(2345m, sum.MoneyRound(0, 5m));
            Assert.AreEqual(2350m, sum.MoneyRound(0, 50m));

            Assert.AreEqual(2350m, sum.MoneyRound(-1, 0m));
            Assert.AreEqual(2350m, sum.MoneyRound(-1, 0.5m));
            Assert.AreEqual(2350m, sum.MoneyRound(-1, 5m));
            Assert.AreEqual(2350m, sum.MoneyRound(-1, 50m));

            Assert.AreEqual(2300m, sum.MoneyRound(-2, 0m));
            Assert.AreEqual(2300m, sum.MoneyRound(-2, 0.5m));
            Assert.AreEqual(2300m, sum.MoneyRound(-2, 5m));
            Assert.AreEqual(2300m, sum.MoneyRound(-2, 50m));

            Assert.AreEqual(2000m, sum.MoneyRound(-3, 0m));
            Assert.AreEqual(2000m, sum.MoneyRound(-3, 0.5m));
            Assert.AreEqual(2000m, sum.MoneyRound(-3, 5m));
            Assert.AreEqual(2000m, sum.MoneyRound(-3, 50m));


            sum = -2345.561m;
            Assert.AreEqual(-2345.56m, sum.MoneyRound(2, 0m));
            Assert.AreEqual(-2345.5m, sum.MoneyRound(2, 0.5m));
            Assert.AreEqual(-2345m, sum.MoneyRound(2, 5m));
            Assert.AreEqual(-2350m, sum.MoneyRound(2, 50m));

            Assert.AreEqual(-2345.6m, sum.MoneyRound(1, 0m));
            Assert.AreEqual(-2345.5m, sum.MoneyRound(1, 0.5m));
            Assert.AreEqual(-2345m, sum.MoneyRound(1, 5m));
            Assert.AreEqual(-2350m, sum.MoneyRound(1, 50m));

            Assert.AreEqual(-2346m, sum.MoneyRound(0, 0m));
            Assert.AreEqual(-2346m, sum.MoneyRound(0, 0.5m));
            Assert.AreEqual(-2345m, sum.MoneyRound(0, 5m));
            Assert.AreEqual(-2350m, sum.MoneyRound(0, 50m));

            Assert.AreEqual(-2350m, sum.MoneyRound(-1, 0m));
            Assert.AreEqual(-2350m, sum.MoneyRound(-1, 0.5m));
            Assert.AreEqual(-2350m, sum.MoneyRound(-1, 5m));
            Assert.AreEqual(-2350m, sum.MoneyRound(-1, 50m));

            Assert.AreEqual(-2300m, sum.MoneyRound(-2, 0m));
            Assert.AreEqual(-2300m, sum.MoneyRound(-2, 0.5m));
            Assert.AreEqual(-2300m, sum.MoneyRound(-2, 5m));
            Assert.AreEqual(-2300m, sum.MoneyRound(-2, 50m));

            Assert.AreEqual(-2000m, sum.MoneyRound(-3, 0m));
            Assert.AreEqual(-2000m, sum.MoneyRound(-3, 0.5m));
            Assert.AreEqual(-2000m, sum.MoneyRound(-3, 5m));
            Assert.AreEqual(-2000m, sum.MoneyRound(-3, 50m));


            sum = 123.45m;
            Assert.AreEqual(123.45m, sum.MoneyRound(2, 0.01m));
            Assert.AreEqual(123m, sum.MoneyRound(2, 1m));
            Assert.AreEqual(125m, sum.MoneyRound(2, 5m));
            Assert.AreEqual(120m, sum.MoneyRound(-1, 0.01m));
            Assert.AreEqual(100m, sum.MoneyRound(-1, 50m));
        }
        #endregion

        #region MoneyToString
        [Test]
        public void MoneyToStringForPrint()
        {
            var sum = 0m;
            Assert.AreEqual(string.Format("0{0}00", DecimalSeparator), sum.MoneyToStringForPrint(2, 0m));
            Assert.AreEqual(string.Format("0{0}0", DecimalSeparator), sum.MoneyToStringForPrint(1, 0m));
            Assert.AreEqual("0", sum.MoneyToStringForPrint(0, 0m));
            Assert.AreEqual("0", sum.MoneyToStringForPrint(-1, 0m));
            Assert.AreEqual("0", sum.MoneyToStringForPrint(-2, 0m));

            sum = 2345.561m;
            Assert.AreEqual(string.Format("2{0}345{1}56", GroupSeparator, DecimalSeparator), sum.MoneyToStringForPrint(2, 0m));
            Assert.AreEqual(string.Format("2{0}345{1}6", GroupSeparator, DecimalSeparator), sum.MoneyToStringForPrint(1, 0m));
            Assert.AreEqual(string.Format("2{0}346", GroupSeparator), sum.MoneyToStringForPrint(0, 0m));
            Assert.AreEqual(string.Format("2{0}350", GroupSeparator), sum.MoneyToStringForPrint(-1, 0m));
            Assert.AreEqual(string.Format("2{0}300", GroupSeparator), sum.MoneyToStringForPrint(-2, 0m));
            Assert.AreEqual(string.Format("2{0}000", GroupSeparator), sum.MoneyToStringForPrint(-3, 0m));
        }

        [Test]
        public void MoneyToString_WithoutCurrencySign()
        {
            var sum = 0m;
            Assert.AreEqual(string.Format("0{0}00", DecimalSeparator), sum.MoneyToString(2, 0m));
            Assert.AreEqual(string.Format("0{0}0", DecimalSeparator), sum.MoneyToString(1, 0m));
            Assert.AreEqual("0", sum.MoneyToString(0, 0m));
            Assert.AreEqual("0", sum.MoneyToString(-1, 0m));
            Assert.AreEqual("0", sum.MoneyToString(-2, 0m));

            sum = 2345.561m;
            Assert.AreEqual(string.Format("2{0}345{1}56", GroupSeparator, DecimalSeparator), sum.MoneyToString(2, 0m));
            Assert.AreEqual(string.Format("2{0}345{1}6", GroupSeparator, DecimalSeparator), sum.MoneyToString(1, 0m));
            Assert.AreEqual(string.Format("2{0}346", GroupSeparator), sum.MoneyToString(0, 0m));
            Assert.AreEqual(string.Format("2{0}350", GroupSeparator), sum.MoneyToString(-1, 0m));
            Assert.AreEqual(string.Format("2{0}300", GroupSeparator), sum.MoneyToString(-2, 0m));
            Assert.AreEqual(string.Format("2{0}000", GroupSeparator), sum.MoneyToString(-3, 0m));
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void MoneyToString_WithCurrencySign_NullCurrencyString()
        {
            0m.MoneyToString(2, 0m, null, true);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void MoneyToString_WithCurrencySign_EmptyCurrencyString()
        {
            0m.MoneyToString(2, 0m, " ", true);
        }

        [Test]
        public void MoneyToString_WithCurrencySign()
        {
            var sum = 0m;
            var currency = "р.";
            Assert.AreEqual(string.Format("0{0}00\u00A0р.", DecimalSeparator), sum.MoneyToString(2, 0m, currency, true));
            Assert.AreEqual(string.Format("0{0}0\u00A0р.", DecimalSeparator), sum.MoneyToString(1, 0m, currency, true));
            Assert.AreEqual("0\u00A0р.", sum.MoneyToString(0, 0m, currency, true));
            Assert.AreEqual("0\u00A0р.", sum.MoneyToString(-1, 0m, currency, true));
            Assert.AreEqual("0\u00A0р.", sum.MoneyToString(-2, 0m, currency, true));

            sum = 2345.561m;
            currency = "$";
            Assert.AreEqual(string.Format("$\u00A02{0}345{1}56", GroupSeparator, DecimalSeparator), sum.MoneyToString(2, 0m, currency, false));
            Assert.AreEqual(string.Format("$\u00A02{0}345{1}6", GroupSeparator, DecimalSeparator), sum.MoneyToString(1, 0m, currency, false));
            Assert.AreEqual(string.Format("$\u00A02{0}346", GroupSeparator), sum.MoneyToString(0, 0m, currency, false));
            Assert.AreEqual(string.Format("$\u00A02{0}350", GroupSeparator), sum.MoneyToString(-1, 0m, currency, false));
            Assert.AreEqual(string.Format("$\u00A02{0}300", GroupSeparator), sum.MoneyToString(-2, 0m, currency, false));
            Assert.AreEqual(string.Format("$\u00A02{0}000", GroupSeparator), sum.MoneyToString(-3, 0m, currency, false));

            // \u00A0 — неразрывный пробел
        }
        #endregion

        #endregion

        #region Helpers
        private static CultureInfo CurrentCulture
        {
            get { return CultureInfo.CurrentUICulture; }
        }

        private static string DecimalSeparator
        {
            get { return CurrentCulture.NumberFormat.NumberDecimalSeparator; }
        }

        private static string GroupSeparator
        {
            get { return CurrentCulture.NumberFormat.NumberGroupSeparator; }
        }
        #endregion
    }
}