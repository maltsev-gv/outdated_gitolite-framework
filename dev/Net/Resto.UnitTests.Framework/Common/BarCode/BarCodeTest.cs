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
            BarCodeBase barCode_UPC_A = BarCodeFactory.CreateLinearBarCode("123456789012");
            Assert.IsTrue(barCode_UPC_A as UPCABarCode != null);

            BarCodeBase barCode_EAN_13 = BarCodeFactory.CreateLinearBarCode("1234567890123");
            Assert.IsTrue(barCode_EAN_13 as EAN13BarCode != null);

            BarCodeBase barCode_Bad11 = BarCodeFactory.CreateLinearBarCode("12345678901");
            Assert.IsNull(barCode_Bad11);

            BarCodeBase barCode_Bad14 = BarCodeFactory.CreateLinearBarCode("12345678901234");
            Assert.IsNull(barCode_Bad14);

            BarCodeBase barCode_Bad_UPC_A = BarCodeFactory.CreateLinearBarCode("123456 8901A");
            Assert.IsNull(barCode_Bad_UPC_A);

            BarCodeBase barCode_Bad_EAN_13 = BarCodeFactory.CreateLinearBarCode("12-45678r0123");
            Assert.IsNull(barCode_Bad_EAN_13);
        }
    }
}
