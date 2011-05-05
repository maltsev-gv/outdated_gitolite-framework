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
            Assert.AreEqual("0,00", sum.MoneyToStringForPrint(2));
            Assert.AreEqual("0,0", sum.MoneyToStringForPrint(1));
            Assert.AreEqual("0", sum.MoneyToStringForPrint(0));
            Assert.AreEqual("0", sum.MoneyToStringForPrint(-1));
            Assert.AreEqual("0", sum.MoneyToStringForPrint(-2));

            sum = 2345.561m;
            Assert.AreEqual("2345,56", sum.MoneyToStringForPrint(2));
            Assert.AreEqual("2345,6", sum.MoneyToStringForPrint(1));
            Assert.AreEqual("2346", sum.MoneyToStringForPrint(0));
            Assert.AreEqual("2350", sum.MoneyToStringForPrint(-1));
            Assert.AreEqual("2300", sum.MoneyToStringForPrint(-2));
            Assert.AreEqual("2000", sum.MoneyToStringForPrint(-3));
        }

        [Test]
        public void MoneyToString_WithoutCurrencySign()
        {
            var sum = 0m;
            Assert.AreEqual("0,00", sum.MoneyToString(2));
            Assert.AreEqual("0,0", sum.MoneyToString(1));
            Assert.AreEqual("0", sum.MoneyToString(0));
            Assert.AreEqual("0", sum.MoneyToString(-1));
            Assert.AreEqual("0", sum.MoneyToString(-2));

            sum = 2345.561m;
            Assert.AreEqual("2\u00A0345,56", sum.MoneyToString(2));
            Assert.AreEqual("2\u00A0345,6", sum.MoneyToString(1));
            Assert.AreEqual("2\u00A0346", sum.MoneyToString(0));
            Assert.AreEqual("2\u00A0350", sum.MoneyToString(-1));
            Assert.AreEqual("2\u00A0300", sum.MoneyToString(-2));
            Assert.AreEqual("2\u00A0000", sum.MoneyToString(-3));

            // \u00A0 — неразрывный пробел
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
            Assert.AreEqual("0,00\u00A0р.", sum.MoneyToString(2, currency, true));
            Assert.AreEqual("0,0\u00A0р.", sum.MoneyToString(1, currency, true));
            Assert.AreEqual("0\u00A0р.", sum.MoneyToString(0, currency, true));
            Assert.AreEqual("0\u00A0р.", sum.MoneyToString(-1, currency, true));
            Assert.AreEqual("0\u00A0р.", sum.MoneyToString(-2, currency, true));

            sum = 2345.561m;
            currency = "$";
            Assert.AreEqual("$\u00A02\u00A0345,56", sum.MoneyToString(2, currency, false));
            Assert.AreEqual("$\u00A02\u00A0345,6", sum.MoneyToString(1, currency, false));
            Assert.AreEqual("$\u00A02\u00A0346", sum.MoneyToString(0, currency, false));
            Assert.AreEqual("$\u00A02\u00A0350", sum.MoneyToString(-1, currency, false));
            Assert.AreEqual("$\u00A02\u00A0300", sum.MoneyToString(-2, currency, false));
            Assert.AreEqual("$\u00A02\u00A0000", sum.MoneyToString(-3, currency, false));

            // \u00A0 — неразрывный пробел
        }
    }
}