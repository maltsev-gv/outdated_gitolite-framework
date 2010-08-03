using System;
using NUnit.Framework;
using Resto.Framework.Common.BarCode;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.BarCode
{
    [TestFixture]
    public class BarCodeTest : TestFixtureBase
    {
        [Test]
        public void TestBarCodeFactory_Ean13()
        {
            var barCodeEan13 = BarCodeFactory.CreateLinearBarCode("1234567890123");
            Assert.IsFalse(barCodeEan13 as InternalBarCode != null);
            barCodeEan13 = BarCodeFactory.CreateLinearBarCode("234567890123");
            Assert.IsFalse(barCodeEan13 as InternalBarCode != null); 
            barCodeEan13 = BarCodeFactory.CreateLinearBarCode("2345678901234");
            Assert.IsTrue(barCodeEan13 as InternalBarCode != null);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestBarCodeFactory_NullData()
        {
            BarCodeFactory.CreateLinearBarCode(null);
        }

        [Test]
        [ExpectedException(typeof(ArgumentException))]
        public void TestBarCodeFactory_EmptyData()
        {
            BarCodeFactory.CreateLinearBarCode("");
        }

        [Test]
        public void TestBarCodeGenerator()
        {
            const string country = "2";
            const RestoBarCodeType type = RestoBarCodeType.ORDER;
            const string data1 = "1234567890";
            const string data2 = "777";

            // генерим код EAN-13
            var barCodeEan13 = BarCodeFactory.GenerateOrderBarcode(data1);
            Assert.IsTrue(barCodeEan13 != null);
            Assert.AreEqual(barCodeEan13.ToString().Substring(0, 12),
                            country + (short)type + data1);

            // генерим код EAN-13
            barCodeEan13 = BarCodeFactory.GenerateOrderBarcode(data2);
            Assert.IsTrue(barCodeEan13 != null);
            Assert.AreEqual(barCodeEan13.ToString().Substring(0, 12),
                            country + (short)type + "0000000" + data2);
        }
    }
}
