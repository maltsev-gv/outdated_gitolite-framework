using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.CashServer.Agent.Print.Alignment;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Alignment
{
    [TestClass]
    public class AlignLeftTest : TestBase
    {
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
            AlignLeft.Instance.Format(line, width, fillSymbols);

            Assert.AreEqual(expected, line.ToString());
        }

        [TestMethod]
        public void AlignLeft_FormatEmpty_String()
        {
            var line = new StringBuilder(10, 10);
            var fillSymbols = Randomizer.GetRandomString(3);
            var width = 8;
            var expected = string.Concat(fillSymbols, fillSymbols, fillSymbols.Substring(0, 2));

            AlignLeft.Instance.Format(line, width, fillSymbols);

            Assert.AreEqual(expected, line.ToString());
        }
    }
}