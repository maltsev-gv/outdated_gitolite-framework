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
    public class AlignCenterTest : TestBase
    {
        private ICharWidthProvider charWidthProvider;

        protected override void TestInitialize()
        {
            base.TestInitialize();
            charWidthProvider = Mockery.Create<ICharWidthProvider>().Object;
            charWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(1);
        }
        
        [TestMethod]
        public void AlignCenter_Instance()
        {
            var i1 = AlignCenter.Instance;
            var i2 = AlignCenter.Instance;
            Assert.AreSame(i1, i2);
        }
        
        [TestMethod]
        public void AlignCenter_Format()
        {
            var line = new StringBuilder(15, 15);
            var fillSymbols = Randomizer.GetRandomString(3);
            var width = 13;
            var initialString = Randomizer.GetRandomString(4);
            var expected = string.Concat(fillSymbols, fillSymbols.Substring(0, 1),
                                         initialString, fillSymbols, fillSymbols.Substring(0, 2));

            line.Append(initialString);
            AlignCenter.Instance.Format(line, width, fillSymbols, charWidthProvider);

            Assert.AreEqual(expected, line.ToString());
        }

        [TestMethod]
        public void AlignCenter_Format_EmptyString()
        {
            var line = new StringBuilder(10, 10);
            var fillSymbols = Randomizer.GetRandomString(3);
            var width = 9;
            var expected = string.Concat(fillSymbols, fillSymbols.Substring(0, 1),
                                         fillSymbols, fillSymbols.Substring(0, 2));

            AlignCenter.Instance.Format(line, width, fillSymbols, charWidthProvider);

            Assert.AreEqual(expected, line.ToString());
        }

        [TestMethod]
        public void AlignCenter_Format_VariableCharLength()
        {
            var getCharWidth = new Func<char, int>(c => c > 127 ? 2 : 1);
            var fillSymbols = new string(new[] { Randomizer.GetRandomChar(128, 30000), Randomizer.GetRandomChar(128, 30000), Randomizer.GetRandomChar(128, 30000) });
            var initialString = Randomizer.GetRandomString(4);
            var initialStringLength = initialString.Sum(getCharWidth);

            var expected = string.Concat(fillSymbols, fillSymbols.Substring(0, 1),
                                         initialString, fillSymbols, fillSymbols.Substring(0, 1));
            var width = initialStringLength + 18;
            var line = new StringBuilder(width + 1, width + 1);

            line.Append(initialString);
            charWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(getCharWidth);
            AlignCenter.Instance.Format(line, width, fillSymbols, charWidthProvider);
            Assert.AreEqual(expected, line.ToString());

            fillSymbols = new string(new[] { Randomizer.GetRandomChar(128, 30000), Randomizer.GetRandomChar(1, 127), Randomizer.GetRandomChar(128, 30000) });
            expected = string.Concat(fillSymbols, fillSymbols.Substring(0, 1), initialString, fillSymbols, fillSymbols.Substring(0, 2));
            width = initialStringLength + 15;
            line = new StringBuilder(width + 1, width + 1);

            line.Append(initialString);
            charWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(getCharWidth);
            AlignCenter.Instance.Format(line, width, fillSymbols, charWidthProvider);
            Assert.AreEqual(expected, line.ToString());

        }

        [TestMethod]
        public void AlignCenter_Format_EmptyString_VariableCharLength()
        {
            var line = new StringBuilder(10, 10);
            var getCharWidth = new Func<char, int>(c => c > 127 ? 2 : 1);
            var fillSymbols = new string(new[] { Randomizer.GetRandomChar(128, 30000), Randomizer.GetRandomChar(128, 30000), Randomizer.GetRandomChar(128, 30000) });

            var width = 19;
            var expected = string.Concat(fillSymbols, fillSymbols.Substring(0, 1), fillSymbols, fillSymbols.Substring(0, 2));

            charWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(getCharWidth);
            AlignCenter.Instance.Format(line, width, fillSymbols, charWidthProvider);
            Assert.AreEqual(expected, line.ToString());

            fillSymbols = new string(new[] { Randomizer.GetRandomChar(128, 30000), Randomizer.GetRandomChar(1, 127), Randomizer.GetRandomChar(128, 30000) });
            expected = string.Concat(fillSymbols, fillSymbols.Substring(0, 1), fillSymbols, fillSymbols.Substring(0, 2));
            width = 15;
            line = new StringBuilder(width + 1, width + 1);

            charWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(getCharWidth);
            AlignCenter.Instance.Format(line, width, fillSymbols, charWidthProvider);
            Assert.AreEqual(expected, line.ToString());
        }
    }
}