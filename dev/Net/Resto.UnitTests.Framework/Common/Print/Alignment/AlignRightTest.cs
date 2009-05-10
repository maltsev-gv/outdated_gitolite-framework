using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.CashServer.Agent.Print.Alignment;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Alignment
{
    [TestClass]
    public class AlignRightTest : TestBase
    {
        [TestMethod]
        public void AlignRight_Instance()
        {
            var i1 = AlignRight.Instance;
            var i2 = AlignRight.Instance;
            Assert.AreSame(i1, i2);
        }
        
        [TestMethod]
        public void AlignRight_Format()
        {
            var line = new StringBuilder(10, 10);
            var fillSymbols = Randomizer.GetRandomString(3);
            var width = 9;
            var initialString = Randomizer.GetRandomString(4);
            var expected = string.Concat(fillSymbols, fillSymbols.Substring(0, 2), initialString);

            line.Append(initialString);
            AlignRight.Instance.Format(line, width, fillSymbols);
            Assert.AreEqual(expected, line.ToString());
        }

        [TestMethod]
        public void AlignRight_FormatEmpty_String()
        {
            var line = new StringBuilder(10, 10);
            var fillSymbols = Randomizer.GetRandomString(3);
            var width = 8;
            var expected = string.Concat(fillSymbols, fillSymbols, fillSymbols.Substring(0, 2));

            AlignRight.Instance.Format(line, width, fillSymbols);

            Assert.AreEqual(expected, line.ToString());
        }
    }
}