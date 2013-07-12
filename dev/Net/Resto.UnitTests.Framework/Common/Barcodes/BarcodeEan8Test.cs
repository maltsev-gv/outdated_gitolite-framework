using System;
using NUnit.Framework;
using Resto.Framework.Common.Barcodes;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Barcodes
{
    [TestFixture]
    public sealed class BarcodeEan8Test : TestFixtureBase
    {
        private const string BarcodeWithInvalidChecksum = "35967104";
        private readonly string[] ValidBarcodes = new[] {"12345670", "20123451", "35967101", "57063515"};

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void BarcodeTest_Ctor_NullString()
        {
            new BarcodeEan8(null);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_Ctor_ShortLengthString()
        {
            new BarcodeEan8("1234567");
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_Ctor_LongLengthString()
        {
            new BarcodeEan8("123456789");
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_Ctor_NonDigitString()
        {
            new BarcodeEan8("123456d8");
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_Ctor_InvalidChecksumString()
        {
            new BarcodeEan8(BarcodeWithInvalidChecksum);
        }

        [Test]
        [TestCaseSource("ValidBarcodes")]
        public void BarcodeTest_Ctor(string validBarcode)
        {
            var barcode = new BarcodeEan8(validBarcode);
            Assert.AreEqual(validBarcode, barcode.ToString());
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void BarcodeTest_IsValid_NullString()
        {
            BarcodeEan8.IsValid(null);
        }

        [Test]
        public void BarcodeTest_IsValid_InvalidStringLength()
        {
            Assert.IsFalse(BarcodeEan8.IsValid(""));
            Assert.IsFalse(BarcodeEan8.IsValid("123"));
            Assert.IsFalse(BarcodeEan8.IsValid("1234567890"));
        }

        [Test]
        public void BarcodeTest_IsValid_NonDigitString()
        {
            Assert.IsFalse(BarcodeEan8.IsValid("123456s8"));
        }

        [Test]
        public void BarcodeTest_IsValid_InvalidCheckSum()
        {
            Assert.IsFalse(BarcodeEan8.IsValid(BarcodeWithInvalidChecksum));
        }

        [Test]
        [TestCaseSource("ValidBarcodes")]
        public void BarcodeTest_IsValid_ValidBarCode(string validBarcode)
        {
            Assert.IsTrue(BarcodeEan8.IsValid(validBarcode));
        }
    }
}
