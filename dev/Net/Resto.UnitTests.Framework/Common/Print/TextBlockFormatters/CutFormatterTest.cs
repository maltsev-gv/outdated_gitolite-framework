using Moq;

using NUnit.Framework;

using Resto.Framework.Common.Print.TextBlockFormatters;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.TextBlockFormatters
{
    [TestFixture]
    public class CutFormatterTest : TestFixtureBase
    {
        private Mock<ITextBlock> textBlock;
        private int lineLength;
        private int position;

        protected override void SetUp()
        {
            base.SetUp();
            textBlock = Mockery.Create<ITextBlock>();
            lineLength = 20;
            position = 10;

            textBlock.Expect(tb => tb.GetCharWidth(It.IsAny<char>())).Returns(1);
        }

        [Test]
        public void CutFormatter_Format_LineOf5Symbols()
        {
            var str = Rand.GetRandomString(5);
            textBlock.Expect(tb => tb.Append(str, 0, 5)).Callback(() => position = 15);
            new CutFormatter().Format(textBlock.Object, str, position, lineLength);
            Assert.AreEqual(15, position);
            textBlock.VerifyAll();
        }

        [Test]
        public void CutFormatter_Format_LineOf15Symbols()
        {
            var str = Rand.GetRandomString(15);
            textBlock.Expect(tb => tb.Append(str, 0, 10)).Callback(() => position = 20);
            new CutFormatter().Format(textBlock.Object, str, position, lineLength);
            Assert.AreEqual(20, position);
            textBlock.VerifyAll();
        }

        [Test]
        public void CutFormatter_Format_LineOf38Symbols()
        {
            var str = Rand.GetRandomString(38);

            textBlock.Expect(tb => tb.Append(str, 0, 10)).Callback(() => position = 20);
            new CutFormatter().Format(textBlock.Object, str, position, lineLength);
            Assert.AreEqual(20, position);
            textBlock.VerifyAll();
        }

        [Test]
        public void CutFormatter_Format_LineOf26SymbolsFullLine()
        {
            position = lineLength;
            var str = Rand.GetRandomString(26);
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 20)).InOrder(order, 1).Callback(() => position = 20);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 0).Callback(() =>
                                                                                {
                                                                                    Assert.AreEqual(lineLength, position);
                                                                                    position = 0;
                                                                                });
            new CutFormatter().Format(textBlock.Object, str, position, lineLength);
            Assert.AreEqual(20, position);
            textBlock.VerifyAll();
        }

        [Test]
        public void CutFormatter_Format_LineOf40SymbolsEmptyLine()
        {
            position = 0;
            var str = Rand.GetRandomString(40);

            textBlock.Expect(tb => tb.Append(str, 0, 20)).Callback(() => position = 20);
            new CutFormatter().Format(textBlock.Object, str, position, lineLength);
            Assert.AreEqual(20, position);
            textBlock.VerifyAll();
        }

        [Test]
        public void CutFormatter_Format_LineOf40SymbolsWithSpaces()
        {
            var str = string.Format("{0} {1} {2} {3}", Rand.GetRandomString(7),
                                    Rand.GetRandomString(11), Rand.GetRandomString(9), Rand.GetRandomString(10));

            textBlock.Expect(tb => tb.Append(str, 0, 10)).Callback(() => position = 20);
            new CutFormatter().Format(textBlock.Object, str, position, lineLength);
            Assert.AreEqual(20, position);
            textBlock.VerifyAll();
        }
    }
}