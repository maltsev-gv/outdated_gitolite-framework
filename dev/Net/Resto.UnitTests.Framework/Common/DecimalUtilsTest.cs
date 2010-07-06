using System;
using System.Globalization;
using System.Threading;
using NUnit.Framework;
using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestFixture]
    public class DecimalUtilsTest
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
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void MoneyToStringForPrint_NegativeFractionalPartLength()
        {
            0m.MoneyToStringForPrint(-1);
        }

        [Test]
        public void MoneyToStringForPrint()
        {
            var sum = 0m;
            Assert.AreEqual("0,00", sum.MoneyToStringForPrint(2));
            Assert.AreEqual("0,0", sum.MoneyToStringForPrint(1));
            Assert.AreEqual("0", sum.MoneyToStringForPrint(0));

            sum = 1234.561m;
            Assert.AreEqual("1234,56", sum.MoneyToStringForPrint(2));
            Assert.AreEqual("1234,6", sum.MoneyToStringForPrint(1));
            Assert.AreEqual("1235", sum.MoneyToStringForPrint(0));
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void MoneyToString_WithoutCurrencySign_NegativeFractionalPartLength()
        {
            0m.MoneyToString(-1);
        }

        [Test]
        public void MoneyToString_WithoutCurrencySign()
        {
            var sum = 0m;
            Assert.AreEqual("0,00", sum.MoneyToString(2));
            Assert.AreEqual("0,0", sum.MoneyToString(1));
            Assert.AreEqual("0", sum.MoneyToString(0));

            sum = 1234.561m;
            Assert.AreEqual("1\u00A0234,56", sum.MoneyToString(2));
            Assert.AreEqual("1\u00A0234,6", sum.MoneyToString(1));
            Assert.AreEqual("1\u00A0235", sum.MoneyToString(0));

            // \u00A0 — неразрывный пробел
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void MoneyToString_WithCurrencySign_NegativeFractionalPartLength()
        {
            0m.MoneyToString(-1, "$", false);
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

            sum = 1234.561m;
            currency = "$";
            Assert.AreEqual("$\u00A01\u00A0234,56", sum.MoneyToString(2, currency, false));
            Assert.AreEqual("$\u00A01\u00A0234,6", sum.MoneyToString(1, currency, false));
            Assert.AreEqual("$\u00A01\u00A0235", sum.MoneyToString(0, currency, false));

            // \u00A0 — неразрывный пробел
        }
    }
}
