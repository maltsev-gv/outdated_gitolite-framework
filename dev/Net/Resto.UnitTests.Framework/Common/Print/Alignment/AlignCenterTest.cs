using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.CashServer.Agent.Print.Alignment;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Alignment
{
    [TestClass]
    public class AlignCenterTest : TestBase
    {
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
            AlignCenter.Instance.Format(line, width, fillSymbols);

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

            AlignCenter.Instance.Format(line, width, fillSymbols);

            Assert.AreEqual(expected, line.ToString());
        }
    }
}