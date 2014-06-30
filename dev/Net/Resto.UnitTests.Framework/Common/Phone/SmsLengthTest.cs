using NUnit.Framework;
using Resto.Framework.Common.Phone;

namespace Resto.UnitTests.Framework.Common.Phone
{
    [TestFixture]
    public sealed class SmsLengthTest
    {
        private const string oneRussianSms = @"одна русская смска должна состоять из 70 символов. а аглицкие - из 160";

        private const string twoRussianSms =
            @"A вот смска, состоящая из 2 частей, должна быть длинной 134 символа, в то время как аглицкие могут быть и длиннее - 306. Some English.";

        private const string thirdPartRussianSms = @"Это третья часть смс. Ей допустимо быть длиной не более 67 символов";

        private const string oneEnglishSms = @"One english sms m@y contain 160 symbols.";

        private const string twoEnglishSms =
            "Two-part english sms may contain 306 symbols and not contain Russian symbol.";

        private const string thirdEngPart = "third english part may contain 153 symbols. it's !!";
        [Test]
        public void LengthEstimationTest()
        {
            CheckEstimation(oneRussianSms, twoRussianSms, thirdPartRussianSms);
            const string oneEng = oneEnglishSms + oneEnglishSms + oneEnglishSms + oneEnglishSms; //160
            const string twoEng = twoEnglishSms + twoEnglishSms + twoEnglishSms + twoEnglishSms + ".."; //306
            const string thirdEng = thirdEngPart + thirdEngPart + thirdEngPart;
            CheckEstimation(oneEng, twoEng, thirdEng);
        }

        private static void CheckEstimation(string oneSms, string twoSms, string thirdSmsPart)
        {
            Assert.AreEqual(1, SmsUtils.GetSmsCountEstimation(oneSms));
            Assert.AreEqual(2, SmsUtils.GetSmsCountEstimation(oneSms + "f"));
            Assert.AreEqual(2, SmsUtils.GetSmsCountEstimation(twoSms));
            Assert.AreEqual(3, SmsUtils.GetSmsCountEstimation(twoSms + "f"));
            Assert.AreEqual(3, SmsUtils.GetSmsCountEstimation(twoSms + thirdSmsPart));
            Assert.AreEqual(4, SmsUtils.GetSmsCountEstimation(twoSms + thirdSmsPart + "f"));
            Assert.AreEqual(4, SmsUtils.GetSmsCountEstimation(twoSms + thirdSmsPart + thirdSmsPart));
            Assert.AreEqual(5, SmsUtils.GetSmsCountEstimation(twoSms + thirdSmsPart + thirdSmsPart + "f"));
        }
    }
}
