using System;
using System.Linq;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Resto.CashServer.Agent.Print.Alignment;
using Resto.Framework.Common.Print.VirtualTape;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Alignment
{
    [TestClass]
    public class AlignJustifyTest : TestBase
    {
        private ICharWidthProvider charWidthProvider;

        protected override void TestInitialize()
        {
            base.TestInitialize();
            charWidthProvider = Mockery.Create<ICharWidthProvider>().Object;
            charWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(1);
        }
        
        [TestMethod]
        public void AlignJustify_Instance()
        {
            var i1 = AlignJustify.Instance;
            var i2 = AlignJustify.Instance;
            Assert.AreSame(i1, i2);
        }
        
        [TestMethod]
        public void AlignJustify_Format()
        {
            var fillSymbols = Randomizer.GetRandomStringLatin1(3);
            var word0 = Randomizer.GetRandomStringLatin1(5);
            var word0Space = new string(' ', 2);
            var word1 = Randomizer.GetRandomStringLatin1(3);
            var word1NoBreakSpace = "\u00A0";
            var word1Space = new string(' ', 1);
            var word2 = Randomizer.GetRandomStringLatin1(4);
            var word2Space = new string(' ', 3);
            var word3 = Randomizer.GetRandomStringLatin1(4);
            var initialString = string.Concat(word0, word0Space, word1, word1Space, word1NoBreakSpace,
                                              word2, word2Space, word3);
            var width = initialString.Length + 16;
            var line = new StringBuilder(width + 2, width + 2);

            var word0SpaceExpected = new string(' ', 6);
            var word1SpaceExpected = new string(' ', 4);
            var word2SpaceExpected = new string(' ', 12);
            var expected = string.Concat(word0, word0SpaceExpected, word1, word1SpaceExpected, word1NoBreakSpace,
                                         word2, word2SpaceExpected, word3);

            line.Append(initialString);
            AlignJustify.Instance.Format(line, width, fillSymbols, charWidthProvider);
            Assert.AreEqual(expected, line.ToString());
        }

        [TestMethod]
        public void AlignJustify_Format_NoSpaces()
        {
            var fillSymbols = Randomizer.GetRandomStringLatin1(3);
            var initialString = Randomizer.GetRandomStringLatin1(5);
            var width = initialString.Length + 5;
            var line = new StringBuilder(width + 2, width + 2);

            var expected = string.Concat(initialString, fillSymbols, fillSymbols.Substring(0, 2));

            line.Append(initialString);
            AlignJustify.Instance.Format(line, width, fillSymbols, charWidthProvider);
            Assert.AreEqual(expected, line.ToString());
        }

        [TestMethod]
        public void AlignJustify_Format_EmptyString()
        {
            var line = new StringBuilder(10, 10);
            var fillSymbols = Randomizer.GetRandomString(3);
            var width = 8;
            var expected = string.Concat(fillSymbols, fillSymbols, fillSymbols.Substring(0, 2));

            AlignJustify.Instance.Format(line, width, fillSymbols, charWidthProvider);

            Assert.AreEqual(expected, line.ToString());
        }  
      
        [TestMethod]
        public void AlignJustify_Format_VariableCharLength()
        {
            var getCharWidth = new Func<char, int>(c => c > 127 ? 2 : 1);

            var fillSymbols = Randomizer.GetRandomStringWithoutSpaces(3);
            var word0 = Randomizer.GetRandomStringWithoutSpaces(5);
            var word0Space = new string(' ', 2);
            var word1 = Randomizer.GetRandomStringWithoutSpaces(3);
            var word1NoBreakSpace = "\u00A0";
            var word1Space = new string(' ', 1);
            var word2 = Randomizer.GetRandomStringWithoutSpaces(4);
            var word2Space = new string(' ', 3);
            var word3 = Randomizer.GetRandomStringWithoutSpaces(4);
            var initialString = string.Concat(word0, word0Space, word1, word1Space, word1NoBreakSpace,
                                              word2, word2Space, word3);
            var width = initialString.Sum(getCharWidth) + 16;
            var line = new StringBuilder(width + 2, width + 2);

            var word0SpaceExpected = new string(' ', 6);
            var word1SpaceExpected = new string(' ', 4);
            var word2SpaceExpected = new string(' ', 12);
            var expected = string.Concat(word0, word0SpaceExpected, word1, word1SpaceExpected, word1NoBreakSpace,
                                         word2, word2SpaceExpected, word3);

            line.Append(initialString);
            charWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(getCharWidth);
            AlignJustify.Instance.Format(line, width, fillSymbols, charWidthProvider);
            Assert.AreEqual(expected, line.ToString());
        }

        [TestMethod]
        public void AlignJustify_Format_NoSpaces_VariableCharLength()
        {
            var getCharWidth = new Func<char, int>(c => c > 127 ? 2 : 1);
            var fillSymbols = Randomizer.GetRandomString(3);
            var fillSymbolsLength = fillSymbols.Sum(getCharWidth);
            var fillSymbolsPartLength = fillSymbols.Substring(0, 2).Sum(getCharWidth);
            var initialString = Randomizer.GetRandomStringWithoutSpaces(5);
            var initialStringLength = initialString.Sum(getCharWidth);

            var expected = string.Concat(initialString, fillSymbols, fillSymbols.Substring(0, 2));
            var width = initialStringLength + fillSymbolsLength + fillSymbolsPartLength;
            var line = new StringBuilder(width + 1, width + 1);

            line.Append(initialString);
            charWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(getCharWidth);
            AlignJustify.Instance.Format(line, width, fillSymbols, charWidthProvider);
            Assert.AreEqual(expected, line.ToString());
        }

        [TestMethod]
        public void AlignJustify_Format_EmptyString_VariableCharLength()
        {
            var line = new StringBuilder(10, 10);
            var getCharWidth = new Func<char, int>(c => c > 127 ? 2 : 1);
            var fillSymbols = Randomizer.GetRandomString(3);
            var fillSymbolsLength = fillSymbols.Sum(getCharWidth);
            var fillSymbolsPartLength = fillSymbols.Substring(0, 2).Sum(getCharWidth);

            var width = fillSymbolsLength + fillSymbolsLength + fillSymbolsPartLength;
            var expected = string.Concat(fillSymbols, fillSymbols, fillSymbols.Substring(0, 2));
            charWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(getCharWidth);
            AlignJustify.Instance.Format(line, width, fillSymbols, charWidthProvider);

            Assert.AreEqual(expected, line.ToString());
        }
    }
}