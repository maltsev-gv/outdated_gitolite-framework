using System;
using NUnit.Framework;
using Resto.Framework.Common.Barcodes;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Barcodes
{
    [TestFixture]
    public sealed class BarcodeEan13Test : TestFixtureBase
    {
        private const string ValidInternalBarcode = "2123456789072";
        private const string BarcodeWithInvalidChecksum = "2123456789071";
        private const string ValidExternalBarcode = "4600494000843";

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void BarcodeTest_Ctor_NullString()
        {
            new BarcodeEan13(null);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_Ctor_ShortLengthString()
        {
            new BarcodeEan13("123456789012");
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_Ctor_LongLengthString()
        {
            new BarcodeEan13("12345678901234");
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_Ctor_NonDigitString()
        {
            new BarcodeEan13("123456789d123");
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_Ctor_InvalidChecksumString()
        {
            new BarcodeEan13(BarcodeWithInvalidChecksum);
        }

        [Test]
        public void BarcodeTest_Ctor()
        {
            var internalBarcode = new BarcodeEan13(ValidInternalBarcode);
            var externalBarcode = new BarcodeEan13(ValidExternalBarcode);

            Assert.AreEqual(ValidInternalBarcode, internalBarcode.ToString());
            Assert.AreEqual(ValidExternalBarcode, externalBarcode.ToString());
            Assert.IsTrue(internalBarcode.IsInternal);
            Assert.IsFalse(externalBarcode.IsInternal);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void BarcodeTest_IsValid_NullString()
        {
            BarcodeEan13.IsValid(null);
        }

        [Test]
        public void BarcodeTest_IsValid_InvalidStringLength()
        {
            Assert.IsFalse(BarcodeEan13.IsValid(""));
            Assert.IsFalse(BarcodeEan13.IsValid("123"));
            Assert.IsFalse(BarcodeEan13.IsValid("123456789012345678912340"));
        }

        [Test]
        public void BarcodeTest_IsValid_NonDigitString()
        {
            Assert.IsFalse(BarcodeEan13.IsValid("1234567890s23"));
        }

        [Test]
        public void BarcodeTest_IsValid_InvalidCheckSum()
        {
            Assert.IsFalse(BarcodeEan13.IsValid("4600494000842"));
        }

        [Test]
        public void BarcodeTest_IsValid_ValidBarCode()
        {
            Assert.IsTrue(BarcodeEan13.IsValid(ValidInternalBarcode));
            Assert.IsTrue(BarcodeEan13.IsValid(ValidExternalBarcode));
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void BarcodeTest_IsValidProductArticle_NullString()
        {
            BarcodeEan13.IsValidProductArticle(null);
        }

        [Test]
        public void BarcodeTest_IsValidProductArticle_InvalidStringLength()
        {
            Assert.IsFalse(BarcodeEan13.IsValidProductArticle(""));
            Assert.IsFalse(BarcodeEan13.IsValidProductArticle("1234"));
            Assert.IsFalse(BarcodeEan13.IsValidProductArticle("123456"));
        }

        [Test]
        public void BarcodeTest_IsValidProductArticle_NonDigitString()
        {
            Assert.IsFalse(BarcodeEan13.IsValidProductArticle("12a45"));
        }

        [Test]
        public void BarcodeTest_IsValidProductArticle_ValidProductArticle()
        {
            Assert.IsTrue(BarcodeEan13.IsValidProductArticle("12345"));
            Assert.IsTrue(BarcodeEan13.IsValidProductArticle("00000"));
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void BarcodeTest_CreateBarcodeForProduct_NullArticle()
        {
            BarcodeEan13.CreateBarcodeForProduct(1, null, 1m);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_CreateBarcodeForProduct_SecondNumLessThanZero()
        {
            BarcodeEan13.CreateBarcodeForProduct(-1, "12345", 1m);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_CreateBarcodeForProduct_SecondNumGreaterThanNine()
        {
            BarcodeEan13.CreateBarcodeForProduct(10, "12345", 1m);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_CreateBarcodeForProduct_NonDigitArticle()
        {
            BarcodeEan13.CreateBarcodeForProduct(1, "12a45", 1m);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_CreateBarcodeForProduct_ArticleLengthLessThanFiveChars()
        {
            BarcodeEan13.CreateBarcodeForProduct(1, "1234", 1m);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_CreateBarcodeForProduct_ArticleLengthGreaterThanFiveChars()
        {
            BarcodeEan13.CreateBarcodeForProduct(1, "123456", 1m);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_CreateBarcodeForProduct_AmountEqualToZero()
        {
            BarcodeEan13.CreateBarcodeForProduct(1, "12345", 0.0001m);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_CreateBarcodeForProduct_AmountEqualOrGreaterThanHundred()
        {
            BarcodeEan13.CreateBarcodeForProduct(1, "12345", 99.9999m);
        }

        [Test]
        public void BarcodeTest_CreateBarcodeForProduct()
        {
            var barcode = BarcodeEan13.CreateBarcodeForProduct(1, "12345", 1.33m);
            Assert.IsTrue(BarcodeEan13.IsValid(barcode.ToString()));
            Assert.AreEqual("211234501330", barcode.ToString().Substring(0, 12));
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_CreateInternalBarcode2_SecondNumLessThanZero()
        {
            BarcodeEan13.CreateInternalBarcode(-1, 123);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void BarcodeTest_CreateInternalBarcode2_SecondNumGreaterThanNine()
        {
            BarcodeEan13.CreateInternalBarcode(10, 123);
        }

        [Test]
        public void BarcodeTest_CreateInternalBarcode2()
        {
            var barcode = BarcodeEan13.CreateInternalBarcode(0, 123);
            Assert.IsTrue(barcode.IsInternal);
            Assert.IsTrue(BarcodeEan13.IsValid(barcode.ToString()));
            Assert.AreEqual("200000000123", barcode.ToString().Substring(0, 12));
        }

        [Test]
        [ExpectedException(typeof(InvalidOperationException))]
        public void BarcodeTest_SecondNum_ExternalBarcode()
        {
            var _ = new BarcodeEan13(ValidExternalBarcode).SecondNum;
        }

        [Test]
        public void BarcodeTest_SecondNum_InternalBarcode()
        {
            var barcode = new BarcodeEan13(ValidInternalBarcode);
            Assert.AreEqual(int.Parse(ValidInternalBarcode.Substring(1, 1)), barcode.SecondNum);

            barcode = BarcodeEan13.CreateBarcodeForProduct(5, "11111", 1m);
            Assert.AreEqual(5, barcode.SecondNum);

            barcode = BarcodeEan13.CreateInternalBarcode(3, 12);
            Assert.AreEqual(3, barcode.SecondNum);
        }

        [Test]
        [ExpectedException(typeof(InvalidOperationException))]
        public void BarcodeTest_BarcodeData_ExternalBarcode()
        {
            var _ = new BarcodeEan13(ValidExternalBarcode).BarcodeDataHash;
        }

        [Test]
        public void BarcodeTest_BarcodeData_InternalBarcode()
        {
            var barcode = BarcodeEan13.CreateInternalBarcode(2, 12345);
            Assert.AreEqual(12345, barcode.BarcodeDataHash);
        }

        [Test]
        [ExpectedException(typeof(InvalidOperationException))]
        public void BarcodeTest_ProductArticle_ExternalBarcode()
        {
            var _ = new BarcodeEan13(ValidExternalBarcode).ProductArticle;
        }

        [Test]
        public void BarcodeTest_ProductArticle_InternalBarcode()
        {
            var barcode = BarcodeEan13.CreateBarcodeForProduct(1, "12345", 12m);
            Assert.AreEqual("12345", barcode.ProductArticle);
        }

        [Test]
        [ExpectedException(typeof(InvalidOperationException))]
        public void BarcodeTest_ProductAmount_ExternalBarcode()
        {
            var _ = new BarcodeEan13(ValidExternalBarcode).ProductAmount;
        }

        [Test]
        public void BarcodeTest_ProductAmount_InternalBarcode()
        {
            var barcode = BarcodeEan13.CreateBarcodeForProduct(0, "12345", 12m);
            Assert.AreEqual(12m, barcode.ProductWeight);

            barcode = BarcodeEan13.CreateBarcodeForProduct(0, "12345", 0.33m);
            Assert.AreEqual(0.33m, barcode.ProductWeight);

            barcode = BarcodeEan13.CreateBarcodeForProduct(0, "12345", 10.9999m);
            Assert.AreEqual(11m, barcode.ProductWeight);

            barcode = BarcodeEan13.CreatePieceBarcodeForProduct(1, "12345", 5);
            Assert.AreEqual(5, barcode.ProductAmount);
        }
    }
}
