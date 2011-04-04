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
    public sealed class MaskMatcherTest : TestBase
    {
        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void MaskMatcherConstruction_ParameterValidation()
        {
            new MaskMatcher(null);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void MaskMatcherConstruction_ParameterValidation_MaskNull()
        {
            new MaskMatcher(new[] { "mask", null });
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void MaskMatcherGetMatches_ParameterValidation_ForEmptyMask()
        {
            new MaskMatcher(new[] { string.Empty });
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
        public void MaskMatcherGetMatches_Capture_OneChar()
        {
            var matcher = new MaskMatcher(new[] { "N" });

            CollectionAssert.IsEmpty(matcher.GetMatches("22"));
            CollectionAssert.IsEmpty(matcher.GetCaptures("22"));
            CollectionAssert.AreEqual(new[] { "2" }, matcher.GetCaptures("2"));
        }

        [Test]
        public void MaskMatcherGetMatches_Capture_SolidCapture()
        {
            var matcher = new MaskMatcher(new[] { "5482NNNNNNNNN***" });

            CollectionAssert.IsEmpty(matcher.GetMatches("5482123445545**12"));
            CollectionAssert.IsEmpty(matcher.GetCaptures("5482123445545**12"));
            CollectionAssert.AreEqual(new[] { "5482NNNNNNNNN***" }, matcher.GetMatches("5482NNNNNNNNN***"));
            CollectionAssert.AreEqual(new[] { "NNNNNNNNN" }, matcher.GetCaptures("5482NNNNNNNNN***"));
            var number = Rand.GetRandomStringNumber(9);
            CollectionAssert.AreEqual(new[] { number }, matcher.GetCaptures("5482" + number + "***"));
        }

        [Test]
        public void MaskMatcherGetMatches_Capture_ComplexCapture()
        {
            var matcher = new MaskMatcher(new[] { "NNN5482NNNNNN***" });

            CollectionAssert.AreEqual(new[] { "NNN5482NNNNNN***" }, matcher.GetMatches("NNN5482NNNNNN***"));
            var number1 = Rand.GetRandomStringNumber(3);
            var number2 = Rand.GetRandomStringNumber(6);
            CollectionAssert.AreEqual(new[] { number1 + number2 }, matcher.GetCaptures(number1 + "5482" + number2 + "123"));
        }

        private static List<string> GenerateExactMasks()
        {
            return Rand.CreateSeveralItems(() => Rand.GetRandomStringNumber(10), Rand.GetRandomInt32(10, 30))
                .Distinct().ToList();
        }
    }
    // ReSharper restore InconsistentNaming
}
