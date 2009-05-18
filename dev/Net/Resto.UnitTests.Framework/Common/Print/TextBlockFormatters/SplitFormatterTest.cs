using Moq;
using Resto.CashServer.Agent.Print.TextBlockFormatters;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.TextBlockFormatters
{
    [TestClass]
    public class SplitFormatterTest : TestBase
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
        public void SplitFormatter_Format_LineOf5Symbols()
        {
            var str = Randomizer.GetRandomStringLatin1(5);
            textBlock.Expect(tb => tb.Append(str, 0, 5)).Callback(() => position = 15);
            SplitFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(15, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void SplitFormatter_Format_LineOf15Symbols()
        {
            var str = Randomizer.GetRandomStringLatin1(15);
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 15)).InOrder(order, 1).Callback(() => position = 15);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 0).Callback(() =>
                                                                                {
                                                                                    Assert.AreEqual(10, position);
                                                                                    position = 0;
                                                                                });
            SplitFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(15, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void SplitFormatter_Format_LineOf38Symbols()
        {
            var str = Randomizer.GetRandomStringLatin1(38);
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 20)).InOrder(order, 1).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 20, 18)).InOrder(order, 3).Callback(() => position = 18);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 0, 2).Callback(() =>
                                                                                   {
                                                                                       if (order == 0) { Assert.AreEqual(10, position);}
                                                                                       if (order == 2) { Assert.AreEqual(lineLength, position);}
                                                                                       position = 0;
                                                                                   });
            SplitFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(18, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void SplitFormatter_Format_LineOf26SymbolsFullLine()
        {
            position = lineLength;
            var str = Randomizer.GetRandomStringLatin1(26);
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 20)).InOrder(order, 1).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 20, 6)).InOrder(order, 3).Callback(() => position = 6);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 0, 2).Callback(() =>
                                                                                   {
                                                                                       Assert.AreEqual(position, lineLength);
                                                                                       position = 0;
                                                                                   });
            SplitFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(6, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void SplitFormatter_Format_LineOf16SymbolsFullLineWithSpaces()
        {
            position = lineLength;
            var str = string.Concat(new string(' ', 2), Randomizer.GetRandomStringLatin1(8),
                                    new string(' ', 3), Randomizer.GetRandomStringLatin1(3));
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 2, 14)).InOrder(order, 1).Callback(() => position = 16);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 0).Callback(() =>
                                                                                {
                                                                                    Assert.AreEqual(position, lineLength);
                                                                                    position = 0;
                                                                                });
            SplitFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(16, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void SplitFormatter_Format_LineOf40SymbolsEmptyLine()
        {
            position = 0;
            var str = Randomizer.GetRandomStringLatin1(40);
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 20)).InOrder(order, 0).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 20, 20)).InOrder(order, 2).Callback(() => position = 20);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 1).Callback(() =>
                                                                                {
                                                                                    Assert.AreEqual(position, lineLength);
                                                                                    position = 0;
                                                                                });
            SplitFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(20, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void SplitFormatter_Format_LineOf40SymbolsEmptyLineWithSpaces()
        {
            position = 0;
            var str = string.Concat(Randomizer.GetRandomStringLatin1(10), new string(' ', 2), Randomizer.GetRandomStringLatin1(8),
                                    new string(' ', 3), Randomizer.GetRandomStringLatin1(3),
                                    new string(' ', 2), Randomizer.GetRandomStringLatin1(8), new string(' ', 4));
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 20)).InOrder(order, 0).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 23, 13)).InOrder(order, 2).Callback(() => position = 20);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 1).Callback(() =>
                                                                                {
                                                                                    Assert.AreEqual(position, lineLength);
                                                                                    position = 0;
                                                                                });
            SplitFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(20, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void SplitFormatter_Format_LineOf40SymbolsWithSpaces()
        {
            var str = string.Join(" ", new[] {Randomizer.GetRandomStringLatin1(3),
                                              Randomizer.GetRandomStringLatin1(4), Randomizer.GetRandomStringLatin1(8), 
                                              Randomizer.GetRandomStringLatin1(8), Randomizer.GetRandomStringLatin1(13)});
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 8)).InOrder(order, 0).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 9, 17)).InOrder(order, 2).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 27, 13)).InOrder(order, 4).Callback(() => position = 13);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 1, 3).Callback(() =>
                                                                                   {
                                                                                       Assert.AreEqual(position, lineLength);
                                                                                       position = 0;
                                                                                   });
            SplitFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(13, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void SplitFormatter_Format_LineOf35WithSpacesAtStart()
        {
            var str = string.Concat(" ", Randomizer.GetRandomStringLatin1(3), " ",
                                    Randomizer.GetRandomStringLatin1(4), new string(' ', 5),
                                    Randomizer.GetRandomStringLatin1(8), new string(' ', 2),
                                    Randomizer.GetRandomStringLatin1(11));
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 9)).InOrder(order, 0).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 14, 8)).InOrder(order, 2).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 24, 11)).InOrder(order, 4).Callback(() => position = 11);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 1, 3).Callback(() =>
                                                                                   {
                                                                                       Assert.AreEqual(position, lineLength);
                                                                                       position = 0;
                                                                                   });
            SplitFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(11, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void SplitFormatter_Format_LineOf40SpacesAtEnd()
        {
            var str = string.Concat(Randomizer.GetRandomStringLatin1(3), " ",
                                    Randomizer.GetRandomStringLatin1(4), new string(' ', 5),
                                    Randomizer.GetRandomStringLatin1(5), new string(' ', 2),
                                    Randomizer.GetRandomStringLatin1(7), new string(' ', 6));
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 8)).InOrder(order, 0).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 13, 14)).InOrder(order, 2).Callback(() => position = 20);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 1).Callback(() =>
                                                                                {
                                                                                    Assert.AreEqual(position, lineLength);
                                                                                    position = 0;
                                                                                });
            SplitFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(20, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void SplitFormatter_Format_LineOf39SpacesAtEndExceededLine()
        {
            var str = string.Concat(Randomizer.GetRandomStringLatin1(3), " ",
                                    Randomizer.GetRandomStringLatin1(4), new string(' ', 5),
                                    Randomizer.GetRandomStringLatin1(5), new string(' ', 2),
                                    Randomizer.GetRandomStringLatin1(11), new string(' ', 8));
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 8)).InOrder(order, 0).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 13, 18)).InOrder(order, 2).Callback(() => position = 20);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 1, 3).Callback(() =>
                                                                                   {
                                                                                       Assert.AreEqual(position, lineLength);
                                                                                       position = 0;
                                                                                   });
            SplitFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(0, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void SplitFormatter_Format_LineOf64WithLineBreaks()
        {
            var str = string.Concat(Randomizer.GetRandomStringLatin1(3), " ",
                                    Randomizer.GetRandomStringLatin1(4), new string(' ', 5),
                                    Randomizer.GetRandomStringLatin1(5), "\n",
                                    Randomizer.GetRandomStringLatin1(11), new string(' ', 8), "\n",
                                    Randomizer.GetRandomStringLatin1(10), new string(' ', 3),
                                    Randomizer.GetRandomStringLatin1(5), "\r\n",
                                    Randomizer.GetRandomStringLatin1(5));
            var order = new CallOrder();

            textBlock.Expect(tb => tb.Append(str, 0, 8)).InOrder(order, 0).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 13, 5)).InOrder(order, 2).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 19, 11)).InOrder(order, 4).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 39, 18)).InOrder(order, 6).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 59, 5)).InOrder(order, 8).Callback(() => position = 5);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 1, 3, 5, 7).Callback(() =>
            {
                Assert.AreEqual(position, lineLength);
                position = 0;
            });
            SplitFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(5, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void SplitFormatter_Format_LineOf30WithLineBreaksAndSpaces()
        {
            var str = string.Concat(Randomizer.GetRandomStringLatin1(10), new string(' ', 15),
                                    "\r\n", new string(' ', 3));
            var order = new CallOrder();

            position = 0;
            textBlock.Expect(tb => tb.Append(str, 0, 10)).InOrder(order, 0).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 27, 3)).InOrder(order, 3).Callback(() => position = 3);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 1, 2).Callback(() => position = 0);
            SplitFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(3, position);
            textBlock.VerifyAll();
        }

        [TestMethod]
        public void SplitFormatter_Format_LineOf72WithLineBreaksAtTheEnd()
        {
            var str = string.Concat(Randomizer.GetRandomStringLatin1(20), "\n",
                                    Randomizer.GetRandomStringLatin1(11), new string(' ', 9), "\r\n",
                                    Randomizer.GetRandomStringLatin1(5), new string(' ', 2),
                                    Randomizer.GetRandomStringLatin1(18), new string(' ', 2), "\r\n");
            var order = new CallOrder();

            position = 20;
            textBlock.Expect(tb => tb.Append(str, 0, 20)).InOrder(order, 1).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 21, 11)).InOrder(order, 3).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 43, 5)).InOrder(order, 5).Callback(() => position = 20);
            textBlock.Expect(tb => tb.Append(str, 50, 18)).InOrder(order, 7).Callback(() => position = 20);
            textBlock.Expect(tb => tb.NewLine()).InOrder(order, 0, 2, 4, 6, 8).Callback(() =>
            {
                Assert.AreEqual(position, lineLength);
                position = 0;
            });
            SplitFormatter.Instance.Format(textBlock.Object, str);
            Assert.AreEqual(0, position);
            textBlock.VerifyAll();
        }
    }
}