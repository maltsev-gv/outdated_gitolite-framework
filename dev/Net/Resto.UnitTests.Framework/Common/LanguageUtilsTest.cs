using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestClass]
    public class LanguageUtilsTest
    {
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void LanguageUtils_SelectWordFormAccordingToCount_NegativeCount()
        {
            LanguageUtils.SelectWordFormAccordingToCount(-1, "", "", "");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void LanguageUtils_SelectWordFormAccordingToCount_FirstWordIsNull()
        {
            LanguageUtils.SelectWordFormAccordingToCount(0, null, "", "");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void LanguageUtils_SelectWordFormAccordingToCount_SecondWordIsNull()
        {
            LanguageUtils.SelectWordFormAccordingToCount(0, "", null, "");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void LanguageUtils_SelectWordFormAccordingToCount_ThirdWordIsNull()
        {
            LanguageUtils.SelectWordFormAccordingToCount(0, "", "", null);
        }

        [TestMethod]
        public void LanguageUtils_SelectWordFormAccordingToCount()
        {
            const string wordWithEndFor1 = "сотрудник";
            const string wordWithEndFrom2To4 = "сотрудника";
            const string wordWithEndFrom5To0 = "сотрудников";

            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(0, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFor1, LanguageUtils.SelectWordFormAccordingToCount(1, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom2To4, LanguageUtils.SelectWordFormAccordingToCount(2, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom2To4, LanguageUtils.SelectWordFormAccordingToCount(3, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom2To4, LanguageUtils.SelectWordFormAccordingToCount(4, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(5, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(6, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(7, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(8, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(9, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(10, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(11, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(12, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(13, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(14, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(15, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(16, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(17, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(18, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(19, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(20, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFor1, LanguageUtils.SelectWordFormAccordingToCount(21, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom2To4, LanguageUtils.SelectWordFormAccordingToCount(22, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom2To4, LanguageUtils.SelectWordFormAccordingToCount(23, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom2To4, LanguageUtils.SelectWordFormAccordingToCount(24, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(25, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(26, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(27, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(28, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(29, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(30, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));

            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(107, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom5To0, LanguageUtils.SelectWordFormAccordingToCount(1012, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFrom2To4, LanguageUtils.SelectWordFormAccordingToCount(23563, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
            Assert.AreEqual(wordWithEndFor1, LanguageUtils.SelectWordFormAccordingToCount(958261, wordWithEndFor1, wordWithEndFrom2To4, wordWithEndFrom5To0));
        }
    }
}
