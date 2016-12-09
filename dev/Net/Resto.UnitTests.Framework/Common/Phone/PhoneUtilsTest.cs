using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using NUnit.Framework;
using Resto.Framework.Common.Phone;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Phone
{
    [TestFixture]
    public sealed class PhoneUtilsTest
    {
        private const int ValidPhoneWithoutCountryCodeLength = 10;
        private const int ValidInternationalPhoneMinLength = 11;
        private const int ValidInternationalPhoneMaxLength = 13;
        private const int ValidShortPhoneMinLength = 4;
        private const int ValidShortPhoneMaxLength = 7;

        /// <summary>
        /// Валидные номера в формате без кода страны.
        /// </summary>
        private readonly IList<string> validCellPhonesWithoutCountryCode;

        /// <summary>
        /// Валидные номера в международном формате.
        /// </summary>
        private readonly IList<string> validInternationalCellPhones;

        /// <summary>
        /// Валидные номера в коротком формате.
        /// </summary>
        private readonly IList<string> validShortCellPhones;

        /// <summary>
        /// Невалидные номера для международного формата.
        /// </summary>
        private readonly IList<string> invalidInternationalCellPhones;

        /// <summary>
        /// Невалидные номера для международного формата.
        /// </summary>
        private readonly IList<string> invalidCellPhonesWithoutCountryCodeOrShortNumber;

        private static readonly string[] RussianCultureNames = { "ru", "ru-Ru" };
        private static readonly string[] NonRussianCultureNames = { "en", "en-Us" };
        private static readonly string[] CultureNames = RussianCultureNames.Concat(NonRussianCultureNames).ToArray();

        public PhoneUtilsTest()
        {
            validCellPhonesWithoutCountryCode = Rand.CreateSeveralItems(() => Rand.GetRandomStringNumber(ValidPhoneWithoutCountryCodeLength)).ToList();
            validInternationalCellPhones = validCellPhonesWithoutCountryCode.Select(phone => string.Format("+7{0}", phone))
                .Concat(validCellPhonesWithoutCountryCode.Select(phone => string.Format("8{0}", phone)))
                .Concat(Enumerable.Range(ValidInternationalPhoneMinLength, ValidInternationalPhoneMaxLength - ValidInternationalPhoneMinLength + 1).Select(Rand.GetRandomStringNumber))
                .ToList();
            validShortCellPhones = Enumerable.Range(ValidShortPhoneMinLength, ValidShortPhoneMaxLength - ValidShortPhoneMinLength + 1)
                .Select(Rand.GetRandomStringNumber)
                .ToList();

            invalidInternationalCellPhones = Enumerable.Range(1, ValidInternationalPhoneMinLength - 1)
                .Concat(Enumerable.Range(ValidInternationalPhoneMaxLength + 1, 2))
                .Select(Rand.GetRandomStringNumber)
                .ToList();

            //промежуточные варианты могут подходить под разные форматы, поскольку проверка PhoneUtils.IsMatchFullOrWithoutCountryCodeOrShortNumber очень общая
            invalidCellPhonesWithoutCountryCodeOrShortNumber = Enumerable.Range(1, ValidShortPhoneMinLength - 1)
                .Concat(Enumerable.Range(ValidInternationalPhoneMaxLength + 1, 2))
                .Select(Rand.GetRandomStringNumber)
                .ToList();
        }

        [Test]
        public void PhoneInternationalMatchingTest()
        {
            validInternationalCellPhones.ForEach(phone => Assert.IsTrue(PhoneUtils.IsMatch(phone)));

            validCellPhonesWithoutCountryCode.ForEach(phone => Assert.IsFalse(PhoneUtils.IsMatch(phone)));
            validShortCellPhones.ForEach(phone => Assert.IsFalse(PhoneUtils.IsMatch(phone)));
            invalidInternationalCellPhones.ForEach(phone => Assert.IsFalse(PhoneUtils.IsMatch(phone)));
            invalidCellPhonesWithoutCountryCodeOrShortNumber.ForEach(phone => Assert.IsFalse(PhoneUtils.IsMatch(phone)));
        }

        [Test]
        public void PhoneFullMatchingTest()
        {
            validInternationalCellPhones.ForEach(phone => Assert.IsTrue(PhoneUtils.IsMatchFullOrWithoutCountryCodeOrShortNumber(phone)));
            validCellPhonesWithoutCountryCode.ForEach(phone => Assert.IsTrue(PhoneUtils.IsMatchFullOrWithoutCountryCodeOrShortNumber(phone)));
            validShortCellPhones.ForEach(phone => Assert.IsTrue(PhoneUtils.IsMatchFullOrWithoutCountryCodeOrShortNumber(phone)));

            invalidCellPhonesWithoutCountryCodeOrShortNumber.ForEach(phone => Assert.IsFalse(PhoneUtils.IsMatchFullOrWithoutCountryCodeOrShortNumber(phone)));
        }

        [Test]
        public void PhoneValidationTest()
        {
            var cultureName = CultureNames.GetRandom();
            var cityCode = Rand.GetRandomStringNumber(3);
            var countryCode = string.Format("+{0}", Rand.GetRandomInt32(1, 9));
            validInternationalCellPhones.ForEach(phone => Assert.IsTrue(PhoneUtils.Validate(phone, cultureName, cityCode, countryCode)));
            validCellPhonesWithoutCountryCode.ForEach(phone => Assert.IsTrue(PhoneUtils.Validate(phone, cultureName, cityCode, countryCode)));
            validShortCellPhones.ForEach(phone =>
            {
                //с короткими номерами сложнее: нужно подбирать код города
                var cityCodeLength = ValidInternationalPhoneMinLength - phone.Length - countryCode.Length + 1;
                Assert.IsTrue(PhoneUtils.Validate(phone, cultureName, Rand.GetRandomStringNumber(cityCodeLength), countryCode));
                Assert.IsFalse(PhoneUtils.Validate(phone, cultureName, Rand.GetRandomStringNumber(cityCodeLength - 1), countryCode));
            });

            invalidCellPhonesWithoutCountryCodeOrShortNumber.ForEach(phone => Assert.IsFalse(PhoneUtils.Validate(phone, cultureName, cityCode, countryCode)));
        }

        [Test]
        public void PhoneInternationalNormalizationTest()
        {
            var nonRussianCultureName = NonRussianCultureNames.GetRandom();
            var cityCode = Rand.GetRandomStringNumber(3);
            var countryCode = string.Format("+{0}", Rand.GetRandomInt32(1, 9));
            validInternationalCellPhones.ForEach(phone =>
            {
                var normalizedPhone = NormalizePhonePlus(phone);
                Assert.AreEqual(normalizedPhone, PhoneUtils.TryNormalize(phone, nonRussianCultureName));
                Assert.AreEqual(normalizedPhone, PhoneUtils.Normalize(phone, nonRussianCultureName, cityCode, countryCode));
            });

            var russianCultureName = RussianCultureNames.GetRandom();
            validInternationalCellPhones.ForEach(phone =>
            {
                var normalizedPhone = phone.Length == ValidInternationalPhoneMinLength && phone.StartsWith("8")
                    ? string.Format("7{0}", phone.Substring(1, phone.Length - 1))
                    : phone;
                normalizedPhone = NormalizePhonePlus(normalizedPhone);
                Assert.AreEqual(normalizedPhone, PhoneUtils.TryNormalize(phone, russianCultureName));
                Assert.AreEqual(normalizedPhone, PhoneUtils.Normalize(phone, russianCultureName, cityCode, countryCode));
            });

            validCellPhonesWithoutCountryCode
                .Concat(validShortCellPhones)
                .Concat(invalidInternationalCellPhones)
                .Concat(invalidCellPhonesWithoutCountryCodeOrShortNumber)
                .ForEach(phone =>
            {
                Assert.IsNull(PhoneUtils.TryNormalize(phone, CultureNames.GetRandom()));
            });
        }

        [Test]
        public void PhoneFullNormalizationTest()
        {
            var cultureName = CultureNames.GetRandom();
            var cityCode = Rand.GetRandomStringNumber(3);
            var countryCode = string.Format("+{0}", Rand.GetRandomInt32(1, 9));
            validCellPhonesWithoutCountryCode.ForEach(phone =>
            {
                var normalizedPhone = string.Format("{0}{1}", countryCode, phone);
                Assert.AreEqual(normalizedPhone, PhoneUtils.Normalize(phone, cultureName, cityCode, countryCode));
            });

            validShortCellPhones.ForEach(phone =>
            {
                var cityCodeLength = ValidInternationalPhoneMinLength - phone.Length - countryCode.Length + 1;
                cityCode = Rand.GetRandomStringNumber(cityCodeLength);
                var normalizedPhone = string.Format("{0}{1}{2}", countryCode, cityCode, phone);
                Assert.AreEqual(normalizedPhone, PhoneUtils.Normalize(phone, cultureName, cityCode, countryCode));
                Assert.AreEqual(phone, PhoneUtils.Normalize(phone, cultureName, Rand.GetRandomStringNumber(cityCodeLength - 1), countryCode));
            });

            invalidCellPhonesWithoutCountryCodeOrShortNumber.ForEach(phone =>
            {
                Assert.AreEqual(phone, PhoneUtils.Normalize(phone, cultureName, cityCode, countryCode));
            });
        }

        [NotNull]
        private static string NormalizePhonePlus([NotNull] string phone)
        {
            return phone.StartsWith("+") ? phone : string.Format("+{0}", phone);
        }
    }
}
