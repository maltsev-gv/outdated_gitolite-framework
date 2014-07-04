using System;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Resto.Framework.Common.Phone;

namespace Resto.UnitTests.Framework.Common.Phone
{
    [TestFixture]
    public sealed class SmsLengthTest
    {
        private static readonly Regex NonLatinRegex = new Regex(@"(?=\w)(?![a-zA-Z\d]).");
        /// <summary>
        /// Сообщение из не больше 70 интернациональных символов передается одной SMS.
        /// </summary>
        private static readonly string OneNonLatinSms = GetStringWithNonLatinSymbols(70);

        /// <summary>
        /// Сообщение из не более 134 интернациональных символов передается двумя SMS.
        /// </summary>
        private static readonly string TwoNonLatinSms = GetStringWithNonLatinSymbols(134);

        /// <summary>
        /// Строка из 67 интернациональных символов, которая полностью заполняет третью и последующую SMS при отправке сообщения длиной больше 134 интернациональных символов.
        /// </summary>
        private static readonly string ThirdNonLatinSms = GetStringWithNonLatinSymbols(67);

        /// <summary>
        /// Сообщение из 160 английских символов, которое отправляется одной SMS.
        /// </summary>
        private readonly static string OneEnglishSms = Resto.Framework.Testing.Rand.GetRandomStringLatin1AlphaNum(160);

        /// <summary>
        /// Сообщение из 306 английских символов, которое отправляется двумя SMS.
        /// </summary>
        private readonly static string TwoEnglishSms = Resto.Framework.Testing.Rand.GetRandomStringLatin1AlphaNum(306);

        /// <summary>
        /// Строка из 153 английских символов, которая полностью заполняет третью и последующую SMS при отправке сообщения длиной больше 306 символов.
        /// </summary>
        private readonly static string ThirdEngPart = Resto.Framework.Testing.Rand.GetRandomStringLatin1AlphaNum(153);
        
        private static string GetStringWithNonLatinSymbols(int length)
        {
            int i = 10;
            while(i>0)
            {
                var result = Resto.Framework.Testing.Rand.GetRandomString(length);
                if (NonLatinRegex.IsMatch(result))
                    return result;
                i--;
            } 
            throw new InvalidOperationException(@"Could not generate not latin string");
        }

        [Test]
        public void LengthEstimationTest()
        {
            CheckEstimation(OneNonLatinSms, TwoNonLatinSms, ThirdNonLatinSms);
            CheckEstimation(OneEnglishSms, TwoEnglishSms, ThirdEngPart);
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
