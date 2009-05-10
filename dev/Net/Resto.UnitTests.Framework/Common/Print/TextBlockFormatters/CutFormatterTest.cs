using Moq;
using Resto.CashServer.Agent.Print.TextBlockFormatters;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.TextBlockFormatters
{
    [TestClass]
    public class CutFormatterTest : TestBase
    {
        private Mock<ITextBlock> textBlock;
        private int lineLength;
        private int position;

        protected override void TestInitialize()
        {
            base.TestInitialize();
            textBlock = Mockery.Create<ITextBlock>();
            lineLength = 20;
            position = 10;

            textBlock.ExpectGet(tb => tb.LineLength).Returns(() => lineLength);
            textBlock.ExpectGet(tb => tb.Position).Returns(() => position);
        }

        [TestMethod]
        public void CutFormatter_Format_LineOf5Symbols()
        {
            var str = Randomizer.GetRandomString(5);
            textBlock.Expect(tb => tb.Append(str)).Callback(() => position = 15);
            CutFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(15, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void CutFormatter_Format_LineOf15Symbols()
        {
            var str = Randomizer.GetRandomString(15);
            textBlock.Expect(tb => tb.Append(str.Substring(0, 10))).Callback(() => position = 20);
            CutFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(20, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void CutFormatter_Format_LineOf38Symbols()
        {
            var str = Randomizer.GetRandomString(38);

            textBlock.Expect(tb => tb.Append(str.Substring(0, 10))).Callback(() => position = 20);
            CutFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(20, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void CutFormatter_Format_LineOf26SymbolsFullLine()
        {
            position = lineLength;
            var str = Randomizer.GetRandomString(26);
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str.Substring(0, 20))).InOrder(order, 1).Callback(() => position = 20);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 0).Callback(() =>
                                                                                {
                                                                                    Assert.AreEqual(lineLength, position);
                                                                                    position = 0;
                                                                                });
            CutFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(20, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void CutFormatter_Format_LineOf40SymbolsEmptyLine()
        {
            position = 0;
            var str = Randomizer.GetRandomString(40);

            textBlock.Expect(tb => tb.Append(str.Substring(0, 20))).Callback(() => position = 20);
            CutFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(20, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void CutFormatter_Format_LineOf40SymbolsWithSpaces()
        {
            var str = string.Format("{0} {1} {2} {3}", Randomizer.GetRandomString(7),
                                    Randomizer.GetRandomString(11), Randomizer.GetRandomString(9), Randomizer.GetRandomString(10));

            textBlock.Expect(tb => tb.Append(str.Substring(0, 10))).Callback(() => position = 20);
            CutFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(20, position);
            textBlock.VerifyAll();
        }
    }
}