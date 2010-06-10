using Moq;
using Resto.CashServer.Agent.Print.TextBlockFormatters;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.TextBlockFormatters
{
    [TestClass]
    public class WrapFormatterTest : TestBase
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

            textBlock.Expect(tb => tb.GetCharWidth(It.IsAny<char>())).Returns(1);
        }
        
        [TestMethod]
        public void WrapFormatter_Format_LineOf5Symbols()
        {
            var str = Randomizer.GetRandomString(5);
            textBlock.Expect(tb => tb.Append(str, 0, 5)).Callback(() => position = 15);
            new WrapFormatter().Format(textBlock.Object, str, position, lineLength);
            Assert.AreEqual(15, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void WrapFormatter_Format_LineOf15Symbols()
        {
            var str = Randomizer.GetRandomString(15);
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 10)).InOrder(order, 0).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 10, 5)).InOrder(order, 2).Callback(() => position = 5);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 1).Callback(() => {
                                                                                      Assert.AreEqual(lineLength, position);
                                                                                      position = 0;
            });
            new WrapFormatter().Format(textBlock.Object, str, position, lineLength);
            Assert.AreEqual(5, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void WrapFormatter_Format_LineOf38Symbols()
        {
            var str = Randomizer.GetRandomString(38);
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 10)).InOrder(order, 0).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 10, 20)).InOrder(order, 2).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 30, 8)).InOrder(order, 4).Callback(() => position = 8);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 1, 3).Callback(() =>
                                                                                   {
                                                                                       Assert.AreEqual(lineLength, position);
                                                                                       position = 0;
                                                                                   });
            new WrapFormatter().Format(textBlock.Object, str, position, lineLength);
            Assert.AreEqual(8, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void WrapFormatter_Format_LineOf26SymbolsFullLine()
        {
            position = lineLength;
            var str = Randomizer.GetRandomString(26);
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 20)).InOrder(order, 1).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 20, 6)).InOrder(order, 3).Callback(() => position = 6);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 0, 2).Callback(() =>
                                                                                   {
                                                                                       Assert.AreEqual(lineLength, position);
                                                                                       position = 0;
                                                                                   });
            new WrapFormatter().Format(textBlock.Object, str, position, lineLength);
            Assert.AreEqual(6, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void WrapFormatter_Format_LineOf40SymbolsEmptyLine()
        {
            position = 0;
            var str = Randomizer.GetRandomString(40);
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 20)).InOrder(order, 0).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 20, 20)).InOrder(order, 2).Callback(() => position = 20);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 1).Callback(() =>
                                                                                {
                                                                                    Assert.AreEqual(lineLength, position);
                                                                                    position = 0;
                                                                                });
            new WrapFormatter().Format(textBlock.Object, str, position, lineLength);
            Assert.AreEqual(20, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void WrapFormatter_Format_LineOf40SymbolsWithSpaces()
        {
            var str = string.Format("{0} {1} {2} {3}", Randomizer.GetRandomString(7),
                                    Randomizer.GetRandomString(11), Randomizer.GetRandomString(8), Randomizer.GetRandomString(11));
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 10)).InOrder(order, 0).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 10, 20)).InOrder(order, 2).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 30, 10)).InOrder(order, 4).Callback(() => position = 10);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 1, 3).Callback(() =>
                                                                                   {
                                                                                       Assert.AreEqual(lineLength, position);
                                                                                       position = 0;
                                                                                   });
            new WrapFormatter().Format(textBlock.Object, str, position, lineLength);
            Assert.AreEqual(10, position);
            textBlock.VerifyAll();
        }
    }
}