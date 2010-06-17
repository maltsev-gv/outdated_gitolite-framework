using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Resto.CashServer.Agent.Print.Alignment;
using Resto.CashServer.Agent.Print.Tags;
using Resto.CashServer.Agent.Print.TextBlockFormatters;
using Resto.CashServer.Agent.Print.VirtualTape;
using Resto.Framework.Common.Print.VirtualTape;
using Resto.Framework.Testing;
using Resto.Framework.Testing.PropertyTesting;

namespace Resto.UnitTests.Framework.Common.Print.VirtualTape
{
    [TestClass]
    public class TapeTest : TestBase
    {
        private FontPack defaultFontPack;
        private Mock<IAlign> defaultAlignMock;
        private Mock<ITextBlockFormatter> defaultFormatterMock;
        private ICharWidthProvider defaultCharWidthProvider;
        private string defaultFillSymbols;
        private Font defaultFont;
        private Tape defaultTape;

        protected override void TestInitialize()
        {
            defaultFontPack = CreateFontPack(20, 30, 40);
            defaultFont = defaultFontPack.Font0;
            defaultAlignMock = Mockery.Create<IAlign>();
            defaultFillSymbols = Randomizer.GetRandomStringLatin1(3);
            defaultFormatterMock = Mockery.Create<ITextBlockFormatter>();


            defaultCharWidthProvider = Mockery.Create<ICharWidthProvider>().Object;
            defaultCharWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(1);

            defaultTape = new Tape(defaultFontPack, defaultCharWidthProvider)
                              {
                                  FillSymbols = defaultFillSymbols,
                                  TextBlockFormatter = defaultFormatterMock.Object
                              };
            defaultTape.SetAlign(defaultAlignMock.Object);
        }

        [TestMethod]
        public void Tape_Instance()
        {
            var tape = new Tape(defaultFontPack, defaultCharWidthProvider);
            var textBlock = (ITextBlock) tape;

            Assert.AreEqual(" ", tape.FillSymbols);
            Assert.AreEqual(defaultFontPack.Font0, tape.CurrentFont);
            Assert.AreEqual(defaultFontPack, tape.Fonts);
            Assert.AreEqual(0, tape.TotalLength);
            Assert.AreEqual(typeof(WrapFormatter), tape.TextBlockFormatter.GetType());
            Assert.AreEqual(AlignLeft.Instance, tape.Align);

            var input = Randomizer.GetRandomStringLatin1(10);
            textBlock.Append(input, 0, input.Length);
            Assert.AreEqual(10, tape.TotalLength);
            Assert.AreEqual(tape.CurrentFont.Esc + input + new string(' ', defaultFontPack.Font0.Width - 10),
                            tape.GetLines()[0]);
        }
        
        [TestMethod]
        public void Tape_Properties()
        {
            var tape = (ITape)defaultTape;
            var textBlock = (ITextBlock) tape;
            PropertyTester.VerifyPropertySet(new PropertyList
                                                 {
                                                     {() => tape.FillSymbols, v => tape.FillSymbols = v,
                                                         Randomizer.GetRandomStringLatin1(3), Randomizer.GetRandomStringLatin1(4)},
                                                     {() => tape.TextBlockFormatter, v => tape.TextBlockFormatter = v,
                                                         defaultFormatterMock.Object, Mockery.Create<ITextBlockFormatter>().Object}
                                                 }, new ReadOnlyPropertyList
                                                        { 
                                                            () => tape.Align, 
                                                            () => tape.CurrentFont, 
                                                            () => tape.Fonts, 
                                                            () => tape.TotalLength, 
                                                        });
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Tape_SetFillSymbols_ArgumentNullException()
        {
            defaultTape.FillSymbols = null;
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Tape_SetFillSymbols_ArgumentException()
        {
            defaultTape.FillSymbols = string.Empty;
        }

        [TestMethod]
        public void Tape_Append()
        {
            var length = 10;
            var input = Randomizer.GetRandomStringLatin1(length);
            var textBlock = (ITextBlock) defaultTape;
            var expected = input;

            defaultAlignMock
                .Expect(a => a.Format(It.IsAny<StringBuilder>(), defaultFontPack.Font0.Width, defaultFillSymbols, defaultCharWidthProvider))
                .Callback((StringBuilder sb, int w, string f, ICharWidthProvider cwp) => Assert.AreEqual(expected, sb.ToString()));
            textBlock.Append(input, 0, input.Length);
            
            Assert.AreEqual(length, defaultTape.TotalLength);
            
            var line = defaultTape.GetLines()[0];
            expected = defaultTape.CurrentFont.Esc + input;
            Assert.AreEqual(expected, line);

            expected = input + input.Substring(2, 5);
            length += 5;
            textBlock.Append(input, 2, 5);

            Assert.AreEqual(length, defaultTape.TotalLength);

            line = defaultTape.GetLines()[0];
            expected = defaultTape.CurrentFont.Esc + input + input.Substring(2, 5);
            Assert.AreEqual(expected, line);
        }

        [TestMethod]
        public void Tape_NewLine()
        {
            var inputStringLength = 10;
            var input = Randomizer.GetRandomStringLatin1(inputStringLength);
            var textBlock = (ITextBlock)defaultTape;

            defaultAlignMock
                .Expect(a => a.Format(It.IsAny<StringBuilder>(), defaultFontPack.Font0.Width, defaultFillSymbols, defaultCharWidthProvider))
                .Callback((StringBuilder sb, int w, string f, ICharWidthProvider cwp) =>
                              {
                                  Assert.AreEqual(input, sb.ToString());
                                  sb.Append(new string(' ', w - inputStringLength));
                              });

            defaultFormatterMock
                .Expect(f => f.Format(defaultTape, It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .Callback((ITextBlock tb, string s, int p, int l) =>
                              {
                                  Assert.AreEqual(input, s);
                                  Assert.AreEqual(defaultTape.CurrentFont.Width, l);
                                  Assert.IsTrue(l > p);
                                  ((ITextBlock)defaultTape).Append(input, 0, input.Length);
                              });

            textBlock.Append(input, 0, input.Length);
            Assert.AreEqual(inputStringLength, GetRealLastLineLength());
            textBlock.NewLine();
            Assert.AreEqual(defaultTape.CurrentFont.Width + defaultTape.CurrentFont.Esc.Length, defaultTape.TotalLength);
            Assert.AreEqual(0, defaultTape.TotalLength - defaultTape.GetLines().Sum(s => s.Length));
            Assert.AreEqual(1, defaultTape.GetLines().Count);

            textBlock.NewLine();
            Assert.AreEqual(defaultTape.CurrentFont.Width + defaultTape.CurrentFont.Esc.Length, defaultTape.TotalLength);
            Assert.AreEqual(0, defaultTape.TotalLength - defaultTape.GetLines().Sum(s => s.Length));
            Assert.AreEqual(1, defaultTape.GetLines().Count);

            inputStringLength = 12;
            input = Randomizer.GetRandomStringLatin1(inputStringLength);
            textBlock.Append(input, 0, input.Length);
            Assert.AreEqual(inputStringLength, GetRealLastLineLength());
            textBlock.NewLine();
            Assert.AreEqual(2 * defaultTape.CurrentFont.Width + defaultTape.CurrentFont.Esc.Length, defaultTape.TotalLength);
            Assert.AreEqual(0, defaultTape.TotalLength - defaultTape.GetLines().Sum(s => s.Length));
            Assert.AreEqual(2, defaultTape.GetLines().Count);

            defaultTape.SetAlign(AlignJustify.Instance);
            Assert.AreEqual(0, defaultTape.TotalLength - defaultTape.GetLines().Sum(s => s.Length));
            Assert.AreEqual(2, defaultTape.GetLines().Count);

            inputStringLength = 5;
            input = Randomizer.GetRandomStringLatin1(inputStringLength) + "  " + Randomizer.GetRandomStringLatin1(inputStringLength);
            var line = new StringBuilder(input);
            AlignJustify.Instance.Format(line, defaultTape.CurrentFont.Width, defaultTape.FillSymbols, defaultCharWidthProvider);
            var justifyFormatted = line.ToString();

            defaultTape.AppendTextBlock(input);
            textBlock.NewLine();
            Assert.AreEqual(0, defaultTape.TotalLength - defaultTape.GetLines().Sum(s => s.Length));
            Assert.AreEqual(3, defaultTape.GetLines().Count);
            Assert.AreEqual(justifyFormatted, defaultTape.GetLines()[2]);
        }

        [TestMethod]
        public void Tape_AppendTextBlock()
        {
            var length = 10;
            var input = Randomizer.GetRandomStringLatin1(length);
            var position = 0;

            defaultFormatterMock
                .Expect(f => f.Format(defaultTape, input, It.IsAny<int>(), It.IsAny<int>()))
                .Callback((ITextBlock tb, string s, int p, int l) => 
                {
                    Assert.AreEqual(input, s);
                    Assert.AreEqual(defaultTape.CurrentFont.Width, l);
                    Assert.IsTrue(l > p);
                    ((ITextBlock)defaultTape).Append(s, 0, s.Length);
                    position = p + s.Length;
                });
            defaultTape.AppendTextBlock(input);
            Assert.AreEqual(length, defaultTape.TotalLength);
            Assert.AreEqual(length, position);

            defaultTape.AppendTextBlock(input);
            Assert.AreEqual(2 * length, defaultTape.TotalLength);
            Assert.AreEqual(2 * length, position); 
        }

        [TestMethod]
        public void Tape_AppendTextBlock_WithFormat_1Paramter()
        {
            var formatString = Randomizer.GetRandomStringLatin1(10) + "{0}" + Randomizer.GetRandomStringLatin1(10);
            var param = Randomizer.GetRandomStringLatin1(13);
            var extectedString = formatString.Replace("{0}", param);
            Mock<Tape> tapeMock = Mockery.Create<Tape>(MockBehavior.Strict, defaultFontPack, defaultCharWidthProvider);
            tapeMock.Expect(f => f.AppendTextBlock(extectedString));
            tapeMock.Object.AppendTextBlock(formatString, param);
            tapeMock.VerifyAll();
        }

        [TestMethod]
        public void Tape_AppendTextBlock_WithFormat_2Paramters()
        {
            var formatString = Randomizer.GetRandomStringLatin1(10) + "{1}" + Randomizer.GetRandomStringLatin1(10)
                               + "{0}" + Randomizer.GetRandomStringLatin1(5);
            var param1 = Randomizer.GetRandomStringLatin1(13);
            var param2 = Randomizer.GetRandomStringLatin1(14);
            var extectedString = formatString.Replace("{0}", param1).Replace("{1}", param2);
            Mock<Tape> tapeMock = Mockery.Create<Tape>(MockBehavior.Strict, defaultFontPack, defaultCharWidthProvider);
            tapeMock.Expect(f => f.AppendTextBlock(extectedString));
            tapeMock.Object.AppendTextBlock(formatString, param1, param2);
            tapeMock.VerifyAll();
        }

        [TestMethod]
        public void Tape_AppendTextBlock_WithFormat_nParamters()
        {
            const int n = 5;
            var formatStringBuilder = new StringBuilder();
            var expectedStringBuilder = new StringBuilder();
            var parameters = new object[n];
            for(int i=0; i<n; i++ )
            {
                var salt = Randomizer.GetRandomStringLatin1(4);
                parameters[i] = Randomizer.GetRandomStringLatin1(7);
                formatStringBuilder.AppendFormat("{0}{{{1}}}", salt, i);
                expectedStringBuilder.AppendFormat("{0}{1}", salt, parameters[i]);
            }
            Mock<Tape> tapeMock = Mockery.Create<Tape>(MockBehavior.Strict, defaultFontPack, defaultCharWidthProvider);
            tapeMock.Expect(f => f.AppendTextBlock(expectedStringBuilder.ToString()));
            tapeMock.Object.AppendTextBlock(formatStringBuilder.ToString(), parameters);
            tapeMock.VerifyAll();
        }

        [TestMethod]
        public void Tape_Clear()
        {
            var textBlock = (ITextBlock)defaultTape;
            var newAlign = Mockery.Create<IAlign>();
            newAlign.Expect(a => a.Format(It.IsAny<StringBuilder>(), It.IsAny<int>(), defaultFillSymbols, defaultCharWidthProvider));
            defaultAlignMock.Expect(a => a.Format(It.IsAny<StringBuilder>(), It.IsAny<int>(), defaultTape.FillSymbols, defaultCharWidthProvider));

            var anotherInput = Randomizer.GetRandomStringLatin1(Randomizer.GetRandomInt32(1, defaultTape.CurrentFont.Width - 1));
            textBlock.Append(anotherInput, 0, anotherInput.Length);
            defaultTape.SetFont(defaultFontPack.Font2);
            anotherInput = Randomizer.GetRandomStringLatin1(Randomizer.GetRandomInt32(1, defaultTape.CurrentFont.Width - 1));
            textBlock.Append(anotherInput, 0, anotherInput.Length);
            defaultTape.SetAlign(newAlign.Object);
            anotherInput = Randomizer.GetRandomStringLatin1(Randomizer.GetRandomInt32(1, defaultTape.CurrentFont.Width - 1));
            textBlock.Append(anotherInput, 0, anotherInput.Length);

            Assert.IsTrue(defaultTape.TotalLength > 0);
            Assert.IsTrue(GetRealLastLineLength() > 0);
            Assert.AreEqual(3, defaultTape.GetLines().Count);

            defaultTape.Reset();
            Assert.AreEqual(0, defaultTape.TotalLength);
            Assert.AreEqual(0, defaultTape.GetLines().Count);
            Assert.AreEqual(" ", defaultTape.FillSymbols);
            Assert.AreEqual(defaultFont, defaultTape.CurrentFont);
            Assert.AreEqual(defaultFontPack, defaultTape.Fonts);
            Assert.AreEqual(typeof(WrapFormatter), defaultTape.TextBlockFormatter.GetType());
            Assert.AreEqual(AlignLeft.Instance, defaultTape.Align);

            var input = Randomizer.GetRandomStringLatin1(10);
            textBlock.Append(input, 0, input.Length);
            Assert.AreEqual(10, defaultTape.TotalLength);
            Assert.AreEqual(defaultTape.CurrentFont.Esc + input + new string(' ', defaultFontPack.Font0.Width - 10),
                            defaultTape.GetLines()[0]);
        }

        [TestMethod]
        public void Tape_GetLines()
        {
            var inputStringLength = 5;
            var input = Randomizer.GetRandomStringLatin1(inputStringLength);
            var textBlock = (ITextBlock)defaultTape;
            Func<string, string> getExpected = s => string.Concat(defaultTape.CurrentFont.Esc, s,
                                                                  new string(' ', defaultTape.CurrentFont.Width - s.Length));

            defaultAlignMock
                .Expect(a => a.Format(It.IsAny<StringBuilder>(), defaultFontPack.Font0.Width, defaultFillSymbols, defaultCharWidthProvider))
                .Callback((StringBuilder sb, int w, string f, ICharWidthProvider cwp) => 
                          sb.Append(new string(' ', w - sb.Length)));

            defaultAlignMock
                .Expect(a => a.Format(It.IsAny<StringBuilder>(), defaultFontPack.Font1.Width, defaultFillSymbols, defaultCharWidthProvider))
                .Callback((StringBuilder sb, int w, string f, ICharWidthProvider cwp) =>
                          sb.Append(new string(' ', w - sb.Length)));

            defaultFormatterMock
                .Expect(f => f.Format(defaultTape, It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .Callback((ITextBlock tb, string s, int p, int l) =>
                {
                    Assert.AreEqual(input, s);
                    Assert.AreEqual(defaultTape.CurrentFont.Width, l);
                    Assert.IsTrue(l > p);
                    ((ITextBlock)defaultTape).Append(s, 0, s.Length);
                });

            Assert.AreEqual(0, defaultTape.GetLines().Count);

            textBlock.Append(input, 0, input.Length);
            Assert.AreEqual(inputStringLength, defaultTape.TotalLength);
            Assert.AreEqual(1, defaultTape.GetLines().Count);
            Assert.AreEqual(getExpected(input), defaultTape.GetLines()[0]);

            var newInput = input + Randomizer.GetRandomStringLatin1(inputStringLength);
            var line0Expected = getExpected(input + newInput);

            textBlock.Append(newInput, 0, newInput.Length);
            Assert.AreEqual(3 * inputStringLength, defaultTape.TotalLength);
            Assert.AreEqual(1, defaultTape.GetLines().Count);
            Assert.AreEqual(line0Expected, defaultTape.GetLines()[0]);
            Assert.AreEqual(1, defaultTape.GetLines().Count);

            defaultTape.SetFont(defaultFontPack.Font1);
            Assert.AreEqual(0, defaultTape.TotalLength - defaultTape.GetLines().Sum(s => s.Length));
            Assert.AreEqual(1, defaultTape.GetLines().Count);

            inputStringLength = 8;
            var anotherInput = Randomizer.GetRandomStringLatin1(inputStringLength);
            var line1Expected = getExpected(anotherInput);

            textBlock.Append(anotherInput, 0, anotherInput.Length);
            Assert.AreEqual(inputStringLength, GetRealLastLineLength());
            Assert.AreEqual(line1Expected, defaultTape.GetLines()[1]);
            Assert.AreEqual(2, defaultTape.GetLines().Count);

            textBlock.NewLine();
            Assert.AreEqual(0, defaultTape.TotalLength - defaultTape.GetLines().Sum(s => s.Length));
            Assert.AreEqual(2, defaultTape.GetLines().Count);
            Assert.AreEqual(line0Expected, defaultTape.GetLines()[0]);
            Assert.AreEqual(line1Expected, defaultTape.GetLines()[1]);

            defaultTape.SetAlign(AlignJustify.Instance);
            Assert.AreEqual(0, defaultTape.TotalLength - defaultTape.GetLines().Sum(s => s.Length));
            Assert.AreEqual(2, defaultTape.GetLines().Count);

            inputStringLength = 5;
            input = Randomizer.GetRandomStringLatin1(inputStringLength) + "  " + Randomizer.GetRandomStringLatin1(inputStringLength);
            var line = new StringBuilder(input);
            AlignLeft.Instance.Format(line, defaultTape.CurrentFont.Width, defaultTape.FillSymbols, defaultCharWidthProvider);
            var leftFormatted = line.ToString();

            defaultTape.AppendTextBlock(input);
            Assert.AreEqual(input.Length, GetRealLastLineLength());
            Assert.AreEqual(3, defaultTape.GetLines().Count);
            Assert.AreEqual(leftFormatted, defaultTape.GetLines()[2]);
        }

        private int GetRealLastLineLength()
        {
            return defaultTape.GetLines().Last().Length - defaultTape.GetLines().Sum(s => s.Length) + defaultTape.TotalLength;
        }

        [TestMethod]
        public void Tape_NewParagraph()
        {
            var inputStringLength = 10;
            var input = Randomizer.GetRandomStringLatin1(inputStringLength);

            defaultAlignMock
                .Expect(a => a.Format(It.IsAny<StringBuilder>(), It.IsAny<int>(), defaultTape.FillSymbols, defaultCharWidthProvider))
                .Callback((StringBuilder sb, int w, string f, ICharWidthProvider cwp) =>
                              {
                                  Assert.AreEqual(input, sb.ToString());
                                  sb.Append(new string(' ', w - input.Length));
                              });

            defaultFormatterMock
                .Expect(f => f.Format(defaultTape, It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .Callback((ITextBlock tb, string s, int p, int l) =>
                {
                    Assert.AreEqual(input, s);
                    Assert.AreEqual(defaultTape.CurrentFont.Width, l);
                    Assert.IsTrue(l > p);
                    ((ITextBlock)defaultTape).Append(input, 0, input.Length);
                });

            defaultTape.AppendTextBlock(input);
            Assert.AreEqual(inputStringLength, GetRealLastLineLength());
            defaultTape.NewParagraph();
            Assert.AreEqual(defaultTape.CurrentFont.Width + defaultTape.CurrentFont.Esc.Length, defaultTape.TotalLength);
            Assert.AreEqual(0, defaultTape.TotalLength - defaultTape.GetLines().Sum(s => s.Length));
            Assert.AreEqual(1, defaultTape.GetLines().Count);

            input = string.Empty;
            defaultTape.NewParagraph();
            Assert.AreEqual(2 * defaultTape.CurrentFont.Width + defaultTape.CurrentFont.Esc.Length, defaultTape.TotalLength);
            Assert.AreEqual(0, defaultTape.TotalLength - defaultTape.GetLines().Sum(s => s.Length));
            Assert.AreEqual(2, defaultTape.GetLines().Count);

            inputStringLength = 12;
            input = Randomizer.GetRandomStringLatin1(inputStringLength);
            defaultTape.AppendTextBlock(input);
            Assert.AreEqual(inputStringLength, GetRealLastLineLength());
            defaultTape.NewParagraph();
            Assert.AreEqual(3 * defaultTape.CurrentFont.Width + defaultTape.CurrentFont.Esc.Length, defaultTape.TotalLength);
            Assert.AreEqual(0, defaultTape.TotalLength - defaultTape.GetLines().Sum(s => s.Length));
            Assert.AreEqual(3, defaultTape.GetLines().Count);

            defaultTape.SetAlign(AlignJustify.Instance);
            Assert.AreEqual(0, defaultTape.TotalLength - defaultTape.GetLines().Sum(s => s.Length));
            Assert.AreEqual(3, defaultTape.GetLines().Count);

            inputStringLength = 5;
            input = Randomizer.GetRandomStringLatin1(inputStringLength) + "  " + Randomizer.GetRandomStringLatin1(inputStringLength);
            var line = new StringBuilder(input);
            AlignLeft.Instance.Format(line, defaultTape.CurrentFont.Width, defaultTape.FillSymbols, defaultCharWidthProvider);
            var leftFormatted = line.ToString();

            defaultTape.AppendTextBlock(input);
            defaultTape.NewParagraph();
            Assert.AreEqual(0, defaultTape.TotalLength - defaultTape.GetLines().Sum(s => s.Length));
            Assert.AreEqual(4, defaultTape.GetLines().Count);
            Assert.AreEqual(leftFormatted, defaultTape.GetLines()[3]);
        }
        
        [TestMethod]
        public void Tape_Print_IEnumerable()
        {
            var tagName1 = Randomizer.GetRandomStringLatin1(3);
            var tagName2 = Randomizer.GetRandomStringLatin1(4);
            var tagName3 = Randomizer.GetRandomStringLatin1(5);
            var tag1 = Mockery.Create<ITag>();
            var tag2 = Mockery.Create<ITag>();
            var tag3 = Mockery.Create<ITag>();

            var doc = new XmlDocument();
            var node1 = doc.CreateElement(tagName1);
            var node2 = doc.CreateElement(tagName2);
            var node3 = doc.CreateElement(tagName3);
            node2.AppendChild(node3);
            node1.AppendChild(node2);
            doc.AppendChild(node1);

            var tags = new[]
                           {
                               tag1.Object,
                               tag2.Object,
                               tag3.Object
                           };

            tag1.ExpectGet(t => t.Name).Returns(tagName1);
            tag2.ExpectGet(t => t.Name).Returns(tagName2);
            tag3.ExpectGet(t => t.Name).Returns(tagName3);

            var tagsDict = tags.ToDictionary(t => t.Name);

            var order = new CallOrder();
            tag1.Expect(t => t.Format(defaultTape, It.Is<XmlNode>(n => n.Name == node1.Name), It.IsAny<Dictionary<string, ITag>>()))
                .InOrder(order, 0)
                .Callback(() => 
                              {
                                  foreach (var kv in tagsDict)
                                  {
                                      Assert.AreEqual(kv.Key, kv.Value.Name);
                                  }
                                  tagsDict[node2.Name].Format(defaultTape, node2, tagsDict);
                              });
            tag2.Expect(t => t.Format(defaultTape, It.Is<XmlNode>(n => n.Name == node2.Name), It.IsAny<Dictionary<string, ITag>>()))
                .InOrder(order, 1)
                .Callback(() => tagsDict[node3.Name].Format(defaultTape, node3, tagsDict));
            tag3.Expect(t => t.Format(defaultTape, It.Is<XmlNode>(n => n.Name == node3.Name), It.IsAny<Dictionary<string, ITag>>()))
                .InOrder(order, 2);

            defaultTape.Print(doc.DocumentElement, tags.ToDictionary(t=>t.Name));
            tag1.VerifyAll();
            tag2.VerifyAll();
            tag3.VerifyAll();
        }

        [TestMethod]
        public void Tape_Print_Dictionary()
        {
            var tagName1 = Randomizer.GetRandomStringLatin1(3);
            var tagName2 = Randomizer.GetRandomStringLatin1(4);
            var tagName3 = Randomizer.GetRandomStringLatin1(5);
            var tag1 = Mockery.Create<ITag>();
            var tag2 = Mockery.Create<ITag>();
            var tag3 = Mockery.Create<ITag>();

            var doc = new XmlDocument();
            var node1 = doc.CreateElement(tagName1);
            var node2 = doc.CreateElement(tagName2);
            var node3 = doc.CreateElement(tagName3);
            node2.AppendChild(node3);
            node1.AppendChild(node2);
            doc.AppendChild(node1);

            var tags = new Dictionary<string, ITag>
                           {
                               { tagName1, tag1.Object },
                               { tagName2, tag2.Object },
                               { tagName3, tag3.Object }
                           };

            var order = new CallOrder();
            tag1.Expect(t => t.Format(defaultTape, It.Is<XmlNode>(n => n.Name == node1.Name), tags))
                .InOrder(order, 0)
                .Callback(() => tags[node2.Name].Format(defaultTape, node2, tags));
            tag2.Expect(t => t.Format(defaultTape, It.Is<XmlNode>(n => n.Name == node2.Name), tags))
                .InOrder(order, 1)
                .Callback(() => tags[node3.Name].Format(defaultTape, node3, tags));
            tag3.Expect(t => t.Format(defaultTape, It.Is<XmlNode>(n => n.Name == node3.Name), tags))
                .InOrder(order, 2);

            defaultTape.Print(doc.DocumentElement, tags);
            tag1.VerifyAll();
            tag2.VerifyAll();
            tag3.VerifyAll();
        }

        [TestMethod]
        public void Tape_SetAlign()
        {
            var inputStringLength = 10;
            var input = Randomizer.GetRandomStringLatin1(inputStringLength);
            var textBlock = (ITextBlock)defaultTape;

            var sb = new StringBuilder(defaultFontPack.Font2.Width + 4, defaultFontPack.Font2.Width + 4);
            Func<IAlign, string, string> getExpected = (align, s) =>
                                                           {
                                                               sb.Remove(0, sb.Length);
                                                               sb.Append(s);
                                                               align.Format(sb, defaultTape.CurrentFont.Width, defaultTape.FillSymbols, defaultCharWidthProvider);
                                                               return sb.ToString();
                                                           };

            defaultTape.SetAlign(AlignJustify.Instance);
            Assert.AreEqual(AlignJustify.Instance, defaultTape.Align);

            textBlock.Append(input, 0, input.Length);
            textBlock.NewLine();
            textBlock.Append(input, 0, input.Length);
            var line0Expected = defaultFont.Esc + getExpected(AlignJustify.Instance, input);
            var line1Expected = getExpected(AlignLeft.Instance, input);

            Assert.AreEqual(input.Length, GetRealLastLineLength());
            Assert.AreEqual(2, defaultTape.GetLines().Count);
            Assert.AreEqual(line0Expected, defaultTape.GetLines()[0]);
            Assert.AreEqual(line1Expected, defaultTape.GetLines()[1]);

            defaultTape.SetAlign(defaultAlignMock.Object);
            Assert.AreEqual(0, defaultTape.GetLines().Sum(s => s.Length) - defaultTape.TotalLength);
            Assert.AreEqual(2, defaultTape.GetLines().Count);
            Assert.AreEqual(line0Expected, defaultTape.GetLines()[0]);
            Assert.AreEqual(line1Expected, defaultTape.GetLines()[1]);
            Assert.AreEqual(defaultAlignMock.Object, defaultTape.Align);

            defaultAlignMock.Expect(a => a.Format(It.IsAny<StringBuilder>(), It.IsAny<int>(), defaultTape.FillSymbols, defaultCharWidthProvider));

            textBlock.Append(input, 0, input.Length);
            var line2Expected = getExpected(defaultAlignMock.Object, input);

            Assert.AreEqual(input.Length, GetRealLastLineLength());
            Assert.AreEqual(3, defaultTape.GetLines().Count);
            Assert.AreEqual(line0Expected, defaultTape.GetLines()[0]);
            Assert.AreEqual(line1Expected, defaultTape.GetLines()[1]);
            Assert.AreEqual(line2Expected, defaultTape.GetLines()[2]);
        }

        [TestMethod]
        public void Tape_SetFont()
        {
            var inputStringLength = 10;
            var input = Randomizer.GetRandomStringLatin1(inputStringLength);
            var textBlock = (ITextBlock)defaultTape;
            defaultTape.SetAlign(AlignJustify.Instance);

            var sb = new StringBuilder(defaultFontPack.Font2.Width + 4, defaultFontPack.Font2.Width + 4);   
            Func<IAlign, string, string> getExpected = (align, s) =>
                                                           {
                                                               sb.Remove(0, sb.Length);
                                                               sb.Append(s);
                                                               align.Format(sb, defaultTape.CurrentFont.Width, defaultTape.FillSymbols, defaultCharWidthProvider);
                                                               return sb.ToString();
                                                           };

            textBlock.Append(input, 0, input.Length);
            textBlock.NewLine();
            textBlock.Append(input, 0, input.Length);
            var line0Expected = defaultFont.Esc + getExpected(AlignJustify.Instance, input);
            var line1Expected = getExpected(AlignLeft.Instance, input);

            Assert.AreEqual(input.Length, GetRealLastLineLength());
            Assert.AreEqual(2, defaultTape.GetLines().Count);
            Assert.AreEqual(line0Expected, defaultTape.GetLines()[0]);
            Assert.AreEqual(line1Expected, defaultTape.GetLines()[1]);

            defaultTape.SetFont(defaultFontPack.Font1);
            Assert.AreEqual(0, defaultTape.GetLines().Sum(s => s.Length) - defaultTape.TotalLength);
            Assert.AreEqual(2, defaultTape.GetLines().Count);
            Assert.AreEqual(line0Expected, defaultTape.GetLines()[0]);
            Assert.AreEqual(line1Expected, defaultTape.GetLines()[1]);
            Assert.AreEqual(defaultFontPack.Font1, defaultTape.CurrentFont);

            textBlock.Append(input, 0, input.Length);
            var line2Expected = defaultFontPack.Font1.Esc + getExpected(AlignLeft.Instance, input);

            Assert.AreEqual(input.Length, GetRealLastLineLength());
            Assert.AreEqual(3, defaultTape.GetLines().Count);
            Assert.AreEqual(line0Expected, defaultTape.GetLines()[0]);
            Assert.AreEqual(line1Expected, defaultTape.GetLines()[1]);
            Assert.AreEqual(line2Expected, defaultTape.GetLines()[2]);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Tape_SetFont_ArgumentOutOfRangeException()
        {
            defaultTape.SetFont(new Font{Esc = Randomizer.GetRandomStringLatin1(5), Width = 50});
        }

        private static FontPack CreateFontPack(int font0Width, int font1Width, int font2Width)
        {
            var font0 = new Font {Esc = "<f0>", Width = font0Width};
            var font1 = new Font {Esc = "<f1>", Width = font1Width};
            var font2 = new Font {Esc = "<f2>", Width = font2Width};
            return new FontPack { Font0 = font0, Font1 = font1, Font2 = font2 };
        }
    }
}