using System;
using System.Globalization;
using System.Threading;
using NUnit.Framework;
using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestFixture]
    public sealed class MoneyUtilsTest
    {
        #region Fields
        private CultureInfo temp;
        private readonly CultureInfo testCultureInfo = new CultureInfo("ru-RU", false);
        #endregion

        #region Init/Clean
        [SetUp]
        public void SetUp()
        {
            temp = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = testCultureInfo;
        }

        [TearDown]
        public void TearDown()
        {
            Thread.CurrentThread.CurrentCulture = temp;
        }
        #endregion

        [Test]
        public void MoneyToStringForPrint()
        {
            var sum = 0m;
            Assert.AreEqual(string.Format("0{0}00", DecimalSeparator), sum.MoneyToStringForPrint(2));
            Assert.AreEqual(string.Format("0{0}0", DecimalSeparator), sum.MoneyToStringForPrint(1));
            Assert.AreEqual("0", sum.MoneyToStringForPrint(0));
            Assert.AreEqual("0", sum.MoneyToStringForPrint(-1));
            Assert.AreEqual("0", sum.MoneyToStringForPrint(-2));

            sum = 2345.561m;
            Assert.AreEqual(string.Format("2{0}345{1}56", GroupSeparator, DecimalSeparator), sum.MoneyToStringForPrint(2));
            Assert.AreEqual(string.Format("2{0}345{1}6", GroupSeparator, DecimalSeparator), sum.MoneyToStringForPrint(1));
            Assert.AreEqual(string.Format("2{0}346", GroupSeparator), sum.MoneyToStringForPrint(0));
            Assert.AreEqual(string.Format("2{0}350", GroupSeparator), sum.MoneyToStringForPrint(-1));
            Assert.AreEqual(string.Format("2{0}300", GroupSeparator), sum.MoneyToStringForPrint(-2));
            Assert.AreEqual(string.Format("2{0}000", GroupSeparator), sum.MoneyToStringForPrint(-3));
        }

        [Test]
        public void MoneyToString_WithoutCurrencySign()
        {
            var sum = 0m;
            Assert.AreEqual(string.Format("0{0}00", DecimalSeparator), sum.MoneyToString(2));
            Assert.AreEqual(string.Format("0{0}0", DecimalSeparator), sum.MoneyToString(1));
            Assert.AreEqual("0", sum.MoneyToString(0));
            Assert.AreEqual("0", sum.MoneyToString(-1));
            Assert.AreEqual("0", sum.MoneyToString(-2));

            sum = 2345.561m;
            Assert.AreEqual(string.Format("2{0}345{1}56", GroupSeparator, DecimalSeparator), sum.MoneyToString(2));
            Assert.AreEqual(string.Format("2{0}345{1}6", GroupSeparator, DecimalSeparator), sum.MoneyToString(1));
            Assert.AreEqual(string.Format("2{0}346", GroupSeparator), sum.MoneyToString(0));
            Assert.AreEqual(string.Format("2{0}350", GroupSeparator), sum.MoneyToString(-1));
            Assert.AreEqual(string.Format("2{0}300", GroupSeparator), sum.MoneyToString(-2));
            Assert.AreEqual(string.Format("2{0}000", GroupSeparator), sum.MoneyToString(-3));
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void MoneyToString_WithCurrencySign_NullCurrencyString()
        {
            0m.MoneyToString(2, null, true);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void MoneyToString_WithCurrencySign_EmptyCurrencyString()
        {
            0m.MoneyToString(2, " ", true);
        }

        [Test]
        public void MoneyToString_WithCurrencySign()
        {
            var sum = 0m;
            var currency = "р.";
            Assert.AreEqual(string.Format("0{0}00\u00A0р.", DecimalSeparator), sum.MoneyToString(2, currency, true));
            Assert.AreEqual(string.Format("0{0}0\u00A0р.", DecimalSeparator), sum.MoneyToString(1, currency, true));
            Assert.AreEqual("0\u00A0р.", sum.MoneyToString(0, currency, true));
            Assert.AreEqual("0\u00A0р.", sum.MoneyToString(-1, currency, true));
            Assert.AreEqual("0\u00A0р.", sum.MoneyToString(-2, currency, true));

            sum = 2345.561m;
            currency = "$";
            Assert.AreEqual(string.Format("$\u00A02{0}345{1}56", GroupSeparator, DecimalSeparator), sum.MoneyToString(2, currency, false));
            Assert.AreEqual(string.Format("$\u00A02{0}345{1}6", GroupSeparator, DecimalSeparator), sum.MoneyToString(1, currency, false));
            Assert.AreEqual(string.Format("$\u00A02{0}346", GroupSeparator), sum.MoneyToString(0, currency, false));
            Assert.AreEqual(string.Format("$\u00A02{0}350", GroupSeparator), sum.MoneyToString(-1, currency, false));
            Assert.AreEqual(string.Format("$\u00A02{0}300", GroupSeparator), sum.MoneyToString(-2, currency, false));
            Assert.AreEqual(string.Format("$\u00A02{0}000", GroupSeparator), sum.MoneyToString(-3, currency, false));

            // \u00A0 — неразрывный пробел
        }

        #region Helpers
        private static CultureInfo CurrentCulture
        {
            get { return Thread.CurrentThread.CurrentUICulture; }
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