using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Xml;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Resto.CashServer.Agent.Print.Alignment;
using Resto.CashServer.Agent.Print.Tags;
using Resto.CashServer.Agent.Print.TextBlockFormatters;
using Resto.CashServer.Agent.Print.VirtualTape;
using Resto.Framework.Common.Print.VirtualTape;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Tags
{
    [TestClass]
    public class TagTableTest : TestBase
    {
        private XmlDocument doc;
        private XmlNode table;
        private XmlNode columns;
        private XmlNode cells;
        private XmlAttribute cellSpacingAttr;
        private Mock<ITape> tapeMock;
        private Dictionary<string, ITag> tags;
        private FontPack fonts;
        private ICharWidthProvider charWidthProvider;
        private IAlign parentTapeAlign;
        private Font parentTapeFont;
        private ITextBlockFormatter parentTapeFormatter;

        protected override void TestInitialize()
        {
            base.TestInitialize();
            doc = new XmlDocument();
            doc.LoadXml("<doc></doc>");

            table = doc.CreateElement("table");
            // ReSharper disable PossibleNullReferenceException
            doc.DocumentElement.AppendChild(table);
            // ReSharper restore PossibleNullReferenceException

            columns = doc.CreateElement("columns");
            table.AppendChild(columns);

            cells = doc.CreateElement("cells");
            table.AppendChild(cells);

            cellSpacingAttr = doc.CreateAttribute("cellspacing");
            cellSpacingAttr.Value = "0";
            table.Attributes.Append(cellSpacingAttr);

            tags = new Dictionary<string, ITag> 
            {
                {doc.DocumentElement.Name, TagDoc.Instance},
                {table.Name, TagTable.Instance}
            };

            tapeMock = Mockery.Create<ITape>();

            fonts = CreateFontPack(40, 30, 20);
            tapeMock.ExpectGet(t => t.Fonts).Returns(fonts);

            charWidthProvider = Mockery.Create<ICharWidthProvider>().Object;
            charWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(1);
            tapeMock.ExpectGet(t => t.CharWidthProvider).Returns(charWidthProvider);

            parentTapeAlign = null;
            parentTapeFont = null;
            parentTapeFormatter = null;
        }

        [TestMethod]
        public void TagTable_Format_NoChildNodes()
        {
            var mock = Mockery.Create<ITape>();
            TagTable.Instance.Format(mock.Object, doc.DocumentElement, tags);
            mock.VerifyAll();
        }

        [TestMethod]
        public void TagTable_Format_ManyCells()
        {
            parentTapeFont = fonts.Font1;
            parentTapeAlign = AlignRight.Instance;
            parentTapeFormatter = new CutFormatter();
            SetParentTapeGetters();

            AppendColumn("10");
            AppendColumn("20%");
            AppendColumn();

            var lines = new List<string>();

            tapeMock
                .Expect(t => t.AppendLineWithoutFormatting(It.IsAny<string>()))
                .Callback<string>(lines.Add);

            var sb0 = new StringBuilder();
            var sb1 = new StringBuilder();
            var sb2 = new StringBuilder();

            var cell00Input = Randomizer.GetRandomStringLatin1(10);
            var cell01Input = Randomizer.GetRandomStringLatin1(6);
            var cell02Input = Randomizer.GetRandomStringLatin1(14);
            var cell10Input = Randomizer.GetRandomStringLatin1(10);
            var cell11Input = Randomizer.GetRandomStringLatin1(6);
            var cell12Input = Randomizer.GetRandomStringLatin1(14);
            var cell20Input = Randomizer.GetRandomStringLatin1(10);
            var cell21Input = Randomizer.GetRandomStringLatin1(6);

            Action<ITape, string, StringBuilder> cellAction =
                (tape, input, sb) =>
                {
                    Assert.AreEqual(parentTapeAlign, tape.Align);
                    Assert.AreEqual(string.Empty, tape.CurrentFont.Esc);
                    Assert.AreEqual(parentTapeFormatter, tape.TextBlockFormatter);
                    AppendTextBlock(input, tape, sb);
                };
            var cell00 = AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                                             (tape, node, tagsDict) => cellAction(tape, cell00Input, sb0));
            var cell01 = AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                                             (tape, node, tagsDict) => cellAction(tape, cell01Input, sb0));
            var cell02 = AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                                             (tape, node, tagsDict) => cellAction(tape, cell02Input, sb0));
            var cell10 = AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                                             (tape, node, tagsDict) => cellAction(tape, cell10Input, sb1));
            var cell11 = AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                                             (tape, node, tagsDict) => cellAction(tape, cell11Input, sb1));
            var cell12 = AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                                             (tape, node, tagsDict) => cellAction(tape, cell12Input, sb1));
            var cell20 = AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                                             (tape, node, tagsDict) => cellAction(tape, cell20Input, sb2));
            var cell21 = AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                                             (tape, node, tagsDict) => cellAction(tape, cell21Input, sb2));

            TagTable.Instance.Format(tapeMock.Object, table, tags);
            // <ap> Видимых причин добавлять пробелы в конце строки нет, кроме того это случай исключительный, потому что
            // количество ячеек должно быть кратно количеству колонок. В текущей реализации подобное требование неоправданно
            // усложняет код. Если данное поведение потребуется восстановить, см. метод TagTable.AppendLines.
            //sb2.Append(new string(' ', 14));

            Assert.AreEqual(parentTapeAlign, tapeMock.Object.Align);
            Assert.AreEqual(parentTapeFont, tapeMock.Object.CurrentFont);
            Assert.AreEqual(parentTapeFormatter, tapeMock.Object.TextBlockFormatter);
            Assert.AreEqual(sb0.ToString(), lines[0]);
            Assert.AreEqual(sb1.ToString(), lines[1]);
            Assert.AreEqual(sb2.ToString(), lines[2]);

            tapeMock.VerifyAll();
            cell00.VerifyAll();
            cell01.VerifyAll();
            cell02.VerifyAll();
            cell10.VerifyAll();
            cell11.VerifyAll();
            cell12.VerifyAll();
            cell20.VerifyAll();
            cell21.VerifyAll();
        }

        [TestMethod]
        public void TagTable_Format_AlignCenter()
        {
            parentTapeAlign = Randomizer.GetRandomObject<IAlign>(
                AlignJustify.Instance, AlignLeft.Instance, AlignRight.Instance);
            FormatWithAttribute("align", TagAlign.Center.Name,
                                (t, n, d) => Assert.AreEqual(AlignCenter.Instance, t.Align),
                                (t, n, d) => Assert.AreEqual(parentTapeAlign, t.Align),
                                (t, n, d) => Assert.AreEqual(parentTapeAlign, t.Align));
        }

        [TestMethod]
        public void TagTable_Format_AlignJustify()
        {
            parentTapeAlign = Randomizer.GetRandomObject<IAlign>(
                AlignCenter.Instance, AlignLeft.Instance, AlignRight.Instance);
            FormatWithAttribute("align", TagAlign.Justify.Name,
                                (t, n, d) => Assert.AreEqual(AlignJustify.Instance, t.Align),
                                (t, n, d) => Assert.AreEqual(parentTapeAlign, t.Align),
                                (t, n, d) => Assert.AreEqual(parentTapeAlign, t.Align));

            Assert.AreEqual(parentTapeAlign, tapeMock.Object.Align);
        }

        [TestMethod]
        public void TagTable_Format_AlignLeft()
        {
            parentTapeAlign = Randomizer.GetRandomObject<IAlign>(
                AlignJustify.Instance, AlignCenter.Instance, AlignRight.Instance);
            FormatWithAttribute("align", TagAlign.Left.Name,
                                (t, n, d) => Assert.AreEqual(AlignLeft.Instance, t.Align),
                                (t, n, d) => Assert.AreEqual(parentTapeAlign, t.Align),
                                (t, n, d) => Assert.AreEqual(parentTapeAlign, t.Align));
        }

        [TestMethod]
        public void TagTable_Format_AlignRight()
        {
            parentTapeAlign = Randomizer.GetRandomObject<IAlign>(
                AlignJustify.Instance, AlignLeft.Instance, AlignCenter.Instance);
            FormatWithAttribute("align", TagAlign.Right.Name,
                                (t, n, d) => Assert.AreEqual(AlignRight.Instance, t.Align),
                                (t, n, d) => Assert.AreEqual(parentTapeAlign, t.Align),
                                (t, n, d) => Assert.AreEqual(parentTapeAlign, t.Align));
        }

        [TestMethod]
        public void TagTable_Format_FontF0()
        {
            parentTapeFont = Randomizer.GetRandomObject(fonts.Font1, fonts.Font2);
            TagTable_Format_Font(TagFont.F0, fonts.Font0);
        }


        [TestMethod]
        public void TagTable_Format_FontF1()
        {
            parentTapeFont = Randomizer.GetRandomObject(fonts.Font0, fonts.Font2);
            TagTable_Format_Font(TagFont.F1, fonts.Font1);
        }

        [TestMethod]
        public void TagTable_Format_FontF2()
        {
            parentTapeFont = Randomizer.GetRandomObject(fonts.Font0, fonts.Font1);
            TagTable_Format_Font(TagFont.F2, fonts.Font2);
        }

        private void TagTable_Format_Font(ITag fontTag, Font font)
        {
            SetParentTapeGetters();

            var attr = doc.CreateAttribute("font");
            attr.Value = fontTag.Name;

            AppendColumn("10").Attributes.Append(attr);
            AppendColumn("20%");
            AppendColumn();

            var sb0 = new StringBuilder(parentTapeFont.Width);
            var sb1 = new StringBuilder(parentTapeFont.Width);

            var lines = new List<string>();

            tapeMock
                .Expect(t => t.AppendLineWithoutFormatting(It.IsAny<string>()))
                .Callback<string>(lines.Add);

            var cell00 = AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                                             (t, n, d) =>
                                             {
                                                 sb0.Append(font.Esc);
                                                 AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb0);
                                                 sb1.Append(font.Esc);
                                                 AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb1);
                                             });
            var cell01 = AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                                             (t, n, d) =>
                                             {
                                                 sb0.Append(parentTapeFont.Esc);
                                                 AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb0);
                                                 sb1.Append(parentTapeFont.Esc);
                                                 AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb1);
                                             });
            var cell02 = AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                                             (t, n, d) =>
                                             {
                                                 AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb0);
                                                 AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb1);
                                             });

            TagTable.Instance.Format(tapeMock.Object, table, tags);

            Assert.AreEqual(2, lines.Count);
            Assert.AreEqual(sb0.ToString(), lines[0]);
            Assert.AreEqual(sb1.ToString(), lines[1]);

            tapeMock.VerifyAll();
            cell00.VerifyAll();
            cell01.VerifyAll();
            cell02.VerifyAll();
        }

        [TestMethod]
        public void TagTable_Format_FormatterCut()
        {
            parentTapeFormatter = Randomizer.GetRandomObject<ITextBlockFormatter>(
                new SplitFormatter(), new WrapFormatter());
            FormatWithAttribute("formatter", TagFormatter.Cut.Name,
                                (t, n, d) => Assert.AreEqual(typeof(CutFormatter), t.TextBlockFormatter.GetType()),
                                (t, n, d) => Assert.AreEqual(parentTapeFormatter, t.TextBlockFormatter),
                                (t, n, d) => Assert.AreEqual(parentTapeFormatter, t.TextBlockFormatter));
        }

        [TestMethod]
        public void TagTable_Format_FormatterSplit()
        {
            parentTapeFormatter = Randomizer.GetRandomObject<ITextBlockFormatter>(
                new CutFormatter(), new WrapFormatter());
            FormatWithAttribute("formatter", TagFormatter.Split.Name,
                                (t, n, d) => Assert.AreEqual(typeof(SplitFormatter), t.TextBlockFormatter.GetType()),
                                (t, n, d) => Assert.AreEqual(parentTapeFormatter, t.TextBlockFormatter),
                                (t, n, d) => Assert.AreEqual(parentTapeFormatter, t.TextBlockFormatter));
        }

        [TestMethod]
        public void TagTable_Format_FormatterWrap()
        {
            parentTapeFormatter = Randomizer.GetRandomObject<ITextBlockFormatter>(
                new CutFormatter(), new SplitFormatter());
            FormatWithAttribute("formatter", TagFormatter.Wrap.Name,
                                (t, n, d) => Assert.AreEqual(typeof(WrapFormatter), t.TextBlockFormatter.GetType()),
                                (t, n, d) => Assert.AreEqual(parentTapeFormatter, t.TextBlockFormatter),
                                (t, n, d) => Assert.AreEqual(parentTapeFormatter, t.TextBlockFormatter));
        }

        [TestMethod]
        public void TagTable_Format_VAlignTop()
        {
            parentTapeAlign = GetRandomAlign();
            parentTapeFont = GetRandomFont();
            parentTapeFormatter = GetRandomFormatter();

            var sb0 = new StringBuilder(parentTapeFont.Width);
            var sb1 = new StringBuilder(parentTapeFont.Width);
            var sb2 = new StringBuilder(parentTapeFont.Width);
            var sb3 = new StringBuilder(parentTapeFont.Width);

            var lines = new List<string>();

            tapeMock
                .Expect(t => t.AppendLineWithoutFormatting(It.IsAny<string>()))
                .Callback<string>(lines.Add);

            FormatWithAttribute("valign", "top",
                                (t, n, d) =>
                                {
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb0);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb1);
                                    sb2.Append(new string(' ', t.CurrentFont.Width));
                                    sb3.Append(new string(' ', t.CurrentFont.Width));
                                },
                                (t, n, d) =>
                                {
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb0);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb1);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb2);
                                    sb3.Append(new string(' ', t.CurrentFont.Width));
                                },
                                (t, n, d) =>
                                {
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb0);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb1);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb2);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb3);
                                });

            Assert.AreEqual(4, lines.Count);
            Assert.AreEqual(sb0.ToString(), lines[0]);
            Assert.AreEqual(sb1.ToString(), lines[1]);
            Assert.AreEqual(sb2.ToString(), lines[2]);
            Assert.AreEqual(sb3.ToString(), lines[3]);
        }

        [TestMethod]
        public void TagTable_Format_VAlignCenter()
        {
            parentTapeAlign = GetRandomAlign();
            parentTapeFont = GetRandomFont();
            parentTapeFormatter = GetRandomFormatter();

            var sb0 = new StringBuilder(parentTapeFont.Width);
            var sb1 = new StringBuilder(parentTapeFont.Width);
            var sb2 = new StringBuilder(parentTapeFont.Width);
            var sb3 = new StringBuilder(parentTapeFont.Width);
            var sb4 = new StringBuilder(parentTapeFont.Width);

            var lines = new List<string>();

            tapeMock
                .Expect(t => t.AppendLineWithoutFormatting(It.IsAny<string>()))
                .Callback<string>(lines.Add);

            FormatWithAttribute("valign", "center",
                                (t, n, d) =>
                                {
                                    sb0.Append(new string(' ', t.CurrentFont.Width));
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb1);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb2);
                                    sb3.Append(new string(' ', t.CurrentFont.Width));
                                    sb4.Append(new string(' ', t.CurrentFont.Width));
                                },
                                (t, n, d) =>
                                {
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb0);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb1);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb2);
                                    sb3.Append(new string(' ', t.CurrentFont.Width));
                                    sb4.Append(new string(' ', t.CurrentFont.Width));
                                },
                                (t, n, d) =>
                                {
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb0);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb1);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb2);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb3);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb4);
                                });

            Assert.AreEqual(5, lines.Count);
            Assert.AreEqual(sb0.ToString(), lines[0]);
            Assert.AreEqual(sb1.ToString(), lines[1]);
            Assert.AreEqual(sb2.ToString(), lines[2]);
            Assert.AreEqual(sb3.ToString(), lines[3]);
            Assert.AreEqual(sb4.ToString(), lines[4]);
        }

        [TestMethod]
        public void TagTable_Format_VAlignBottom()
        {
            parentTapeAlign = GetRandomAlign();
            parentTapeFont = GetRandomFont();
            parentTapeFormatter = GetRandomFormatter();

            var sb0 = new StringBuilder(parentTapeFont.Width);
            var sb1 = new StringBuilder(parentTapeFont.Width);
            var sb2 = new StringBuilder(parentTapeFont.Width);
            var sb3 = new StringBuilder(parentTapeFont.Width);

            var lines = new List<string>();

            tapeMock
                .Expect(t => t.AppendLineWithoutFormatting(It.IsAny<string>()))
                .Callback<string>(lines.Add);

            FormatWithAttribute("valign", "bottom",
                                (t, n, d) =>
                                {
                                    sb0.Append(new string(' ', t.CurrentFont.Width));
                                    sb1.Append(new string(' ', t.CurrentFont.Width));
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb2);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb3);
                                },
                                (t, n, d) =>
                                {
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb0);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb1);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb2);
                                    sb3.Append(new string(' ', t.CurrentFont.Width));
                                },
                                (t, n, d) =>
                                {
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb0);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb1);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb2);
                                    AppendTextBlock(Randomizer.GetRandomStringLatin1(t.CurrentFont.Width), t, sb3);
                                });

            Assert.AreEqual(4, lines.Count);
            Assert.AreEqual(sb0.ToString(), lines[0]);
            Assert.AreEqual(sb1.ToString(), lines[1]);
            Assert.AreEqual(sb2.ToString(), lines[2]);
            Assert.AreEqual(sb3.ToString(), lines[3]);
        }

        [TestMethod]
        public void TagTable_Format_ColSpan()
        {
            SetParentTapeGetters();

            var sbs = Enumerable.Repeat(0, 6).Select(i => new StringBuilder(parentTapeFont.Width)).ToList();
            var lines = new List<string>();
            tapeMock.Expect(t => t.AppendLineWithoutFormatting(It.IsAny<string>())).Callback<string>(lines.Add);

            for (int i = 0; i < 4; ++i)
                AppendColumn("10");

            var tagMocks = new[] {
                // spans 1, 1, 1, 1
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(10), t, sbs[0])),
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(10), t, sbs[0])),
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(10), t, sbs[0])),
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(10), t, sbs[0])),
                // spans 2, 1, 1
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10), 2,
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(20), t, sbs[1])),
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(10), t, sbs[1])),
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(10), t, sbs[1])),
                // spans 1, 2, 1
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(10), t, sbs[2])),
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10), 2,
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(20), t, sbs[2])),
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(10), t, sbs[2])),
                // spans 1, 1, 2
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(10), t, sbs[3])),
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10),
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(10), t, sbs[3])),
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10), 2,
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(20), t, sbs[3])),
                // spans 2, 2
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10), 2,
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(20), t, sbs[4])),
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10), 2,
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(20), t, sbs[4])),
                // spans 4
                AppendCellWithChild(Randomizer.GetRandomStringLatin1(10), 4,
                    (t, n, d) => AppendTextBlock(Randomizer.GetRandomStringLatin1(40), t, sbs[5])),
            };

            TagTable.Instance.Format(tapeMock.Object, table, tags);

            foreach (var tagMock in tagMocks)
                tagMock.VerifyAll();
            Assert.AreEqual(sbs.Count, lines.Count);
            for (int i = 0; i < sbs.Count; ++i)
                Assert.AreEqual(sbs[i].ToString(), lines[i]);
        }

        private void FormatWithAttribute(string attrName, string attrValue,
                                         Action<ITape, XmlNode, Dictionary<string, ITag>> callback0,
                                         Action<ITape, XmlNode, Dictionary<string, ITag>> callback1,
                                         Action<ITape, XmlNode, Dictionary<string, ITag>> callback2)
        {
            var cols = new[] { AppendColumn("10"), AppendColumn("20%"), AppendColumn() };
            var names = new[] { Randomizer.GetRandomStringLatin1(3), Randomizer.GetRandomStringLatin1(4), Randomizer.GetRandomStringLatin1(5) };
            var appendCellActions = new Func<Mock<ITag>>[] 
                                        {
                                            () => AppendCellWithChild(names[0], callback0),
                                            () => AppendCellWithChild(names[1], callback1),
                                            () => AppendCellWithChild(names[2], callback2)
                                        };

            var nums = new[] { 0, 1, 2 };
            var reverse = new int[3];

            Randomizer.Shuffle(nums);
            Array.ForEach(nums, i => reverse[nums[i]] = i);

            var attr = doc.CreateAttribute(attrName);
            attr.Value = attrValue;
            cols[nums[0]].Attributes.Append(attr);
            var tag0 = appendCellActions[reverse[0]]();
            var tag1 = appendCellActions[reverse[1]]();
            var tag2 = appendCellActions[reverse[2]]();

            SetParentTapeGetters();
            TagTable.Instance.Format(tapeMock.Object, table, tags);

            Assert.AreEqual(parentTapeAlign, tapeMock.Object.Align);
            Assert.AreEqual(parentTapeFont, tapeMock.Object.CurrentFont);
            Assert.AreEqual(parentTapeFormatter, tapeMock.Object.TextBlockFormatter);

            tapeMock.VerifyAll();
            tag0.VerifyAll();
            tag1.VerifyAll();
            tag2.VerifyAll();
        }

        private XmlNode AppendColumn(string width)
        {
            var column = AppendColumn();
            var attr = doc.CreateAttribute("width");
            attr.Value = width;
            column.Attributes.Append(attr);

            return column;
        }

        private XmlNode AppendColumn()
        {
            var column = doc.CreateElement("column");
            columns.AppendChild(column);
            return column;
        }

        private Mock<ITag> AppendCellWithChild(string name,
                                               Action<ITape, XmlNode, Dictionary<string, ITag>> callback)
        {
            var cell = doc.CreateElement("c");
            var child = doc.CreateElement(name);

            cells.AppendChild(cell);
            cell.AppendChild(child);

            var mock = Mockery.Create<ITag>();
            mock.Expect(t => t.Format(It.IsAny<ITape>(), child, tags)).Callback(callback);
            tags.Add(name, mock.Object);

            return mock;
        }


        private Mock<ITag> AppendCellWithChild(string name, int colSpan,
                                               Action<ITape, XmlNode, Dictionary<string, ITag>> callback)
        {
            var cell = doc.CreateElement("c");
            var child = doc.CreateElement(name);
            var colAttr = doc.CreateAttribute("colspan");

            cells.AppendChild(cell);
            cell.AppendChild(child);
            colAttr.Value = colSpan.ToString();
            cell.Attributes.Append(colAttr);

            var mock = Mockery.Create<ITag>();
            mock.Expect(t => t.Format(It.IsAny<ITape>(), child, tags)).Callback(callback);
            tags.Add(name, mock.Object);

            return mock;
        }


        private static void AppendTextBlock(string s, ITape t, StringBuilder sb)
        {
            t.AppendTextBlock(s);
            t.NewParagraph();
            sb.Append(s);
        }

        private static FontPack CreateFontPack(int font0Width, int font1Width, int font2Width)
        {
            var font0 = new Font { Esc = "<f0>", Width = font0Width };
            var font1 = new Font { Esc = "<f1>", Width = font1Width };
            var font2 = new Font { Esc = "<f2>", Width = font2Width };
            return new FontPack { Font0 = font0, Font1 = font1, Font2 = font2 };
        }

        private static IAlign GetRandomAlign()
        {
            return Randomizer.GetRandomObject<IAlign>(
                AlignCenter.Instance, AlignJustify.Instance, AlignLeft.Instance, AlignRight.Instance);
        }

        private Font GetRandomFont()
        {
            return Randomizer.GetRandomObject(fonts.Font0, fonts.Font1, fonts.Font2);
        }

        private static ITextBlockFormatter GetRandomFormatter()
        {
            return Randomizer.GetRandomObject<ITextBlockFormatter>(
                new CutFormatter(), new SplitFormatter(), new WrapFormatter());
        }

        private void SetParentTapeGetters()
        {
            if (parentTapeAlign == null) { parentTapeAlign = GetRandomAlign(); }
            if (parentTapeFont == null) { parentTapeFont = GetRandomFont(); }
            if (parentTapeFormatter == null) { parentTapeFormatter = GetRandomFormatter(); }

            tapeMock.ExpectGet(t => t.Align).Returns(() => parentTapeAlign);
            tapeMock.ExpectGet(t => t.CurrentFont).Returns(() => parentTapeFont);
            tapeMock.ExpectGet(t => t.TextBlockFormatter).Returns(() => parentTapeFormatter);
        }
    }
}