using System;
using System.Globalization;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestClass]
    public class DecimalUtilsTest
    {
        #region Fields
        private CultureInfo temp;
        private readonly CultureInfo testCultureInfo = new CultureInfo("ru-RU", false);
        #endregion

        #region Init/Clean
        [TestInitialize]
        public void SetUp()
        {
            temp = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = testCultureInfo;
        }

        [TestCleanup]
        public void TearDown()
        {
            Thread.CurrentThread.CurrentCulture = temp;
        }
        #endregion

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void MoneyToStringForPrint_NegativeFractionalPartLength()
        {
            0m.MoneyToStringForPrint(-1);
        }

        [TestMethod]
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

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void MoneyToString_WithoutCurrencySign_NegativeFractionalPartLength()
        {
            0m.MoneyToString(-1);
        }

        [TestMethod]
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

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void MoneyToString_WithCurrencySign_NegativeFractionalPartLength()
        {
            0m.MoneyToString(-1, "$", false);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void MoneyToString_WithCurrencySign_NullCurrencyString()
        {
            0m.MoneyToString(2, null, true);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void MoneyToString_WithCurrencySign_EmptyCurrencyString()
        {
            0m.MoneyToString(2, " ", true);
        }

        [TestMethod]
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
