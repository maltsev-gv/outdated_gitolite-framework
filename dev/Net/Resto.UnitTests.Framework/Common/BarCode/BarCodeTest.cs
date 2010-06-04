using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common.BarCode;
using Resto.Framework.Testing;
using BarCodeBase = Resto.Framework.Common.BarCode.BarCode;

namespace Resto.UnitTests.Framework.Common.BarCode
{
    [TestClass]
    public class BarCodeTest : TestBase
    {
        [TestMethod]
        public void TestBarCodeFactory()
        {
            // Создаем код UPC-A
            BarCodeBase barCode_UPC_A = BarCodeFactory.CreateLinearBarCode("123456789012");
            Assert.IsTrue(barCode_UPC_A as UPCABarCode != null);

            // Создаем код EAN-12
            BarCodeBase barCode_EAN_13 = BarCodeFactory.CreateLinearBarCode("1234567890123");
            Assert.IsTrue(barCode_EAN_13 as EAN13BarCode != null);

            // Создаем код Code11
            BarCodeBase barCode_Code11 = BarCodeFactory.CreateLinearBarCode("12345678901");
            Assert.IsTrue(barCode_Code11 as Code11BarCode != null);

            // Создаем заведомо неверный код длиной 14
            BarCodeBase barCode_Bad14 = BarCodeFactory.CreateLinearBarCode("12345678901234");
            Assert.IsNull(barCode_Bad14);

            // Создаем заведомо неверный код UPC-A (содержит не только цифры)
            BarCodeBase barCode_Bad_UPC_A = BarCodeFactory.CreateLinearBarCode("123456 8901A");
            Assert.IsNull(barCode_Bad_UPC_A);

            // Создаем заведомо неверный код EAN-13 (содержит не только цифры)
            BarCodeBase barCode_Bad_EAN_13 = BarCodeFactory.CreateLinearBarCode("12-45678r0123");
            Assert.IsNull(barCode_Bad_EAN_13);
        }

        [TestMethod]
        public void TestBarCodeGenerator()
        {
            const string country = "2";
            const RestoBarCodeType type = RestoBarCodeType.ORDER;
            const string data1 = "1234567890";
            const string data2 = "777";

            // генерим код EAN-13
            BarCodeBase barCode_EAN_13 =
                BarCodeFactory.CreateLinearBarCode(RestoBarCodeGenerator.Generate(country, type, data1));
            Assert.IsTrue(barCode_EAN_13 as EAN13BarCode != null);
            Assert.AreEqual(barCode_EAN_13.ToString().Substring(0, BarCodeInfo.EAN13Length - 1),
                            country + (short)type + data1);

            // генерим код EAN-13
            barCode_EAN_13 = BarCodeFactory.CreateLinearBarCode(RestoBarCodeGenerator.GenerateRestoCode(type, data2));
            Assert.IsTrue(barCode_EAN_13 as EAN13BarCode != null);
            Assert.AreEqual(barCode_EAN_13.ToString().Substring(0, BarCodeInfo.EAN13Length - 1),
                            country + (short)type + "0000000" + data2);
        }
    }
}
