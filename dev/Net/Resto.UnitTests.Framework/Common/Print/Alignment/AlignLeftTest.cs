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
    public class AlignLeftTest : TestBase
    {
        private ICharWidthProvider charWidthProvider;
        
        protected override void TestInitialize()
        {
            base.TestInitialize();
            charWidthProvider = Mockery.Create<ICharWidthProvider>().Object;
            charWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(1);
        }
        
        [TestMethod]
        public void AlignLeft_Instance()
        {
            var i1 = AlignLeft.Instance;
            var i2 = AlignLeft.Instance;
            Assert.AreSame(i1, i2);
        }
        
        [TestMethod]
        public void AlignLeft_Format()
        {
            var line = new StringBuilder(10, 10);
            var fillSymbols = Randomizer.GetRandomString(3);
            var width = 9;
            var initialString = Randomizer.GetRandomString(4);
            var expected = string.Concat(initialString, fillSymbols, fillSymbols.Substring(0, 2));

            line.Append(initialString);
            AlignLeft.Instance.Format(line, width, fillSymbols, charWidthProvider);

            Assert.AreEqual(expected, line.ToString());
        }

        [TestMethod]
        public void AlignLeft_FormatEmpty_String()
        {
            var line = new StringBuilder(10, 10);
            var fillSymbols = Randomizer.GetRandomString(3);
            var width = 8;
            var expected = string.Concat(fillSymbols, fillSymbols, fillSymbols.Substring(0, 2));

            AlignLeft.Instance.Format(line, width, fillSymbols, charWidthProvider);

            Assert.AreEqual(expected, line.ToString());
        }
        
        [TestMethod]
        public void AlignLeft_Format_VariableCharLength()
        {
            var getCharWidth = new Func<char, int>(c => c > 127 ? 2 : 1);
            var fillSymbols = Randomizer.GetRandomString(3);
            var fillSymbolsLength = fillSymbols.Sum(getCharWidth);
            var fillSymbolsPartLength = fillSymbols.Substring(0, 2).Sum(getCharWidth);
            var initialString = Randomizer.GetRandomString(4);
            var initialStringLength = initialString.Sum(getCharWidth);
            
            var expected = string.Concat(initialString, fillSymbols, fillSymbols.Substring(0, 2));
            var width = initialStringLength + fillSymbolsLength + fillSymbolsPartLength;
            var line = new StringBuilder(width + 1, width + 1);

            line.Append(initialString);
            charWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(getCharWidth);
            AlignLeft.Instance.Format(line, width, fillSymbols, charWidthProvider);
            Assert.AreEqual(expected, line.ToString());

            fillSymbols = new string(new [] {Randomizer.GetRandomChar(), Randomizer.GetRandomChar(128, 129), Randomizer.GetRandomChar()});
            fillSymbolsLength = fillSymbols.Sum(getCharWidth);
            fillSymbolsPartLength = getCharWidth(fillSymbols[0]);
            width = initialStringLength + fillSymbolsLength + fillSymbolsPartLength + 1;
            expected = string.Concat(initialString, fillSymbols, fillSymbols[0]);
            
            line = new StringBuilder(width + 1, width + 1);
            line.Append(initialString);
            AlignLeft.Instance.Format(line, width, fillSymbols, charWidthProvider);
            Assert.AreEqual(expected, line.ToString());
        }

        [TestMethod]
        public void AlignLeft_FormatEmpty_String_VariableCharLength()
        {
            var line = new StringBuilder(10, 10);
            var getCharWidth = new Func<char, int>(c => c > 127 ? 2 : 1);
            var fillSymbols = Randomizer.GetRandomString(3);
            var fillSymbolsLength = fillSymbols.Sum(getCharWidth);
            var fillSymbolsPartLength = fillSymbols.Substring(0, 2).Sum(getCharWidth);

            var width = fillSymbolsLength + fillSymbolsLength + fillSymbolsPartLength;
            var expected = string.Concat(fillSymbols, fillSymbols, fillSymbols.Substring(0, 2));
            charWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(getCharWidth);
            AlignLeft.Instance.Format(line, width, fillSymbols, charWidthProvider);

            Assert.AreEqual(expected, line.ToString());
        }
    }
}