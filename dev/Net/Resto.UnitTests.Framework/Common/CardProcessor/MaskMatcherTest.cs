using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Resto.Framework.Common.CardProcessor;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.CardProcessor
{
    // ReSharper disable InconsistentNaming
    [TestFixture]
    public sealed class MaskMatcherTest
    {
        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void MaskMatcherConstruction_ParameterValidation()
        {
            new MaskMatcher(null);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void MaskMatcherGetMatches_ParameterValidation_MasksCollectionNull()
        {
            var matcher = new MaskMatcher(new string[0]);
            matcher.GetMatches(null);
        }

        [Test]
        public void MaskMatcherGetMatches_OneExactMask()
        {
            var mask = Rand.GetRandomStringNumber(10);
            var matcher = new MaskMatcher(new[] { mask });

            CollectionAssert.IsEmpty(matcher.GetMatches(mask + Rand.GetRandomStringNumber(5)));
            CollectionAssert.AreEquivalent(new[] { mask }, matcher.GetMatches(mask));
        }

        [Test]
        public void MaskMatcherGetMatches_ManyExactMasks_SuccessMatch()
        {
            var masks = GenerateExactMasks();
            var matcher = new MaskMatcher(masks);

            foreach (var mask in masks)
            {
                CollectionAssert.AreEquivalent(new[] { mask }, matcher.GetMatches(mask));
            }
        }

        [Test]
        public void MaskMatcherGetMatches_ManyExactMasks_FailSuffix()
        {
            var masks = GenerateExactMasks();
            var matcher = new MaskMatcher(masks);

            foreach (var mask in masks)
            {
                CollectionAssert.IsEmpty(matcher.GetMatches(mask + Rand.GetRandomStringNumber(Rand.GetRandomInt32(1, 5))));
            }
        }

        [Test]
        public void MaskMatcherGetMatches_ManyExactMasks_FailPrefix()
        {
            var masks = GenerateExactMasks();
            var matcher = new MaskMatcher(masks);

            foreach (var mask in masks)
            {
                CollectionAssert.IsEmpty(matcher.GetMatches(Rand.GetRandomStringNumber(Rand.GetRandomInt32(1, 5)) + mask));
            }
        }

        [Test]
        public void MaskMatcherGetMatches_ManyExactMasks_FailRandom()
        {
            var masks = GenerateExactMasks();
            var matcher = new MaskMatcher(masks);

            var termsNotMatchedByMasks = Rand.CreateSeveralItems(() => Rand.GetRandomStringNumber(Rand.GetRandomInt32(1, 30)))
                .Where(t => !masks.Contains(t));
            foreach (var mask in termsNotMatchedByMasks.Take(masks.Count))
            {
                CollectionAssert.IsEmpty(matcher.GetMatches(mask));
            }
        }

        [Test]
        public void MaskMatcherGetMatches_Wildcard_SimpleTest()
        {
            var matcher = new MaskMatcher(new[] { "*123*45" });

            CollectionAssert.IsEmpty(matcher.GetMatches("12"));
            CollectionAssert.IsEmpty(matcher.GetMatches("123345"));
            CollectionAssert.IsEmpty(matcher.GetMatches("1123346"));
            CollectionAssert.IsEmpty(matcher.GetMatches("11123345"));
            CollectionAssert.IsEmpty(matcher.GetMatches("11233451"));

            CollectionAssert.AreEqual(new[] { "a123=45" }, matcher.GetMatches("a123=45"));
            CollectionAssert.AreEqual(new[] { "2123345" }, matcher.GetMatches("2123345"));
        }

        [Test]
        public void MaskMatcherGetMatches_Capture_OneDigit()
        {
            var matcher = new MaskMatcher(new[] { "N" });

            CollectionAssert.IsEmpty(matcher.GetMatches("22"));
            CollectionAssert.IsEmpty(matcher.GetCaptures("22"));
            CollectionAssert.IsEmpty(matcher.GetMatches("A"));
            CollectionAssert.IsEmpty(matcher.GetCaptures("A"));
            CollectionAssert.AreEqual(new[] { "2" }, matcher.GetCaptures("2"));
        }

        [Test]
        public void MaskMatcherGetMatches_Capture_SolidDigitCapture()
        {
            var matcher = new MaskMatcher(new[] { "5482NNNNNNNNN***" });

            CollectionAssert.IsEmpty(matcher.GetMatches("5482123445545**12"));
            CollectionAssert.IsEmpty(matcher.GetCaptures("5482123445545**12"));
            CollectionAssert.IsEmpty(matcher.GetMatches("5482A23445545*12"));
            CollectionAssert.IsEmpty(matcher.GetCaptures("5482A23445545**12"));
            CollectionAssert.AreEqual(new[] { "5482987654321***" }, matcher.GetMatches("5482987654321***"));
            CollectionAssert.AreEqual(new[] { "987654321" }, matcher.GetCaptures("5482987654321***"));

            var number = Rand.GetRandomStringNumber(9);
            CollectionAssert.AreEqual(new[] { number }, matcher.GetCaptures("5482" + number + "***"));

            var latin = Rand.GetRandomStringLatin1(9);
            CollectionAssert.IsEmpty(matcher.GetCaptures("5482" + latin + "***"));
        }

        [Test]
        public void MaskMatcherGetMatches_Capture_ComplexDigitCapture()
        {
            var matcher = new MaskMatcher(new[] { "NNN5482NNNNNN***" });
            var number1 = Rand.GetRandomStringNumber(3);
            var number2 = Rand.GetRandomStringNumber(6);
            CollectionAssert.AreEqual(new[] { number1 + number2 }, matcher.GetCaptures(number1 + "5482" + number2 + "123"));

            var latin1 = Rand.GetRandomStringLatin1(3);
            var latin2 = Rand.GetRandomStringLatin1(6);
            CollectionAssert.IsEmpty(matcher.GetCaptures(latin1 + "5482" + latin2 + "123"));
        }
        [Test]
        public void MaskMatcherGetMatches_Capture_OneLatinOrDigit()
        {
            var matcher = new MaskMatcher(new[] { "N" }, MaskMatcherCaptureKind.DigitsAndLatinChars);

            CollectionAssert.IsEmpty(matcher.GetMatches("22"));
            CollectionAssert.IsEmpty(matcher.GetCaptures("22"));
            CollectionAssert.IsEmpty(matcher.GetMatches("zz"));
            CollectionAssert.IsEmpty(matcher.GetCaptures("Ё"));
            CollectionAssert.AreEqual(new[] { "2" }, matcher.GetCaptures("2"));
            CollectionAssert.AreEqual(new[] { "a" }, matcher.GetCaptures("a"));
            CollectionAssert.AreEqual(new[] { "B" }, matcher.GetCaptures("B"));
        }

        [Test]
        public void MaskMatcherGetMatches_Capture_SolidLatinOrDigitCapture()
        {
            var matcher = new MaskMatcher(new[] { "5NNN**" }, MaskMatcherCaptureKind.DigitsAndLatinChars);

            CollectionAssert.IsEmpty(matcher.GetMatches("51234pp"));
            CollectionAssert.IsEmpty(matcher.GetCaptures("51234pp"));
            CollectionAssert.IsEmpty(matcher.GetMatches("612345"));
            CollectionAssert.IsEmpty(matcher.GetCaptures("612345"));

            CollectionAssert.AreEqual(new[] { "5a1Z==" }, matcher.GetMatches("5a1Z=="));
            CollectionAssert.AreEqual(new[] { "a1Z" }, matcher.GetCaptures("5a1Z=="));

            var latin1AlphaNum = Rand.GetRandomStringLatin1AlphaNum(3);
            CollectionAssert.AreEqual(
                new[] { latin1AlphaNum }, 
                matcher.GetCaptures("5" + latin1AlphaNum + Rand.GetRandomString(2)));
        }

        [Test]
        public void MaskMatcherGetMatches_Capture_ComplexLatinOrDigitCapture()
        {
            var matcher = new MaskMatcher(new[] { "NNN1+1=2NNNN**" }, MaskMatcherCaptureKind.DigitsAndLatinChars);
            var randomStringLatin1AlphaNum1 = Rand.GetRandomStringLatin1AlphaNum(3);
            var randomStringLatin1AlphaNum2 = Rand.GetRandomStringNumber(4);
            CollectionAssert.AreEqual(
                new[] { randomStringLatin1AlphaNum1 + randomStringLatin1AlphaNum2 }, 
                matcher.GetCaptures(randomStringLatin1AlphaNum1 + "1+1=2" + randomStringLatin1AlphaNum2 + Rand.GetRandomString(2)));
        }

        private static List<string> GenerateExactMasks()
        {
            return Rand.CreateSeveralItems(() => Rand.GetRandomStringNumber(10), Rand.GetRandomInt32(10, 30))
                .Distinct().ToList();
        }
    }
    // ReSharper restore InconsistentNaming
}
