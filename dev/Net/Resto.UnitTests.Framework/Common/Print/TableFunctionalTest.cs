using System.Text.RegularExpressions;
using System.Xml.Linq;
using NUnit.Framework;
using Moq;
using Resto.Framework.Common.Print.Tags;
using Resto.Framework.Common.Print.Tags.Xml;
using Resto.Framework.Common.Print.VirtualTape;
using Resto.Framework.Common.Print.VirtualTape.Fonts;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print
{
    [TestFixture]
    public sealed class TableFunctionalTest : TestFixtureBase
    {
        private FontPack defaultFontPack;
        private ICharWidthProvider defaultCharWidthProvider;
        private Tape defaultTape;

        protected override void SetUp()
        {
            defaultFontPack = CreateFontPack(50, 40, 30);
            defaultCharWidthProvider = Mockery.Create<ICharWidthProvider>().Object;
            defaultCharWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(1);
            defaultTape = new Tape(defaultFontPack, defaultCharWidthProvider, string.Empty, true);
        }

        [Test]
        public void Tape_Table_CellsContentWiderThanTape()
        {
            var doc = new Doc(new Table(
                                  new Columns(
                                      new Column(new AutoWidthAttr()),
                                      new Column(),
                                      new Column()),
                                  new Cells(
                                      new TextCell(new string('0', 99)),
                                      new Cell(""),
                                      new Cell(""))));
            defaultTape.Print(doc, TagSets.Full);
        }

        [Test]
        public void Tape_DefaultFont_Redefinition_InTableWithCellSpacing0()
        {
            var doc = new Doc(new Table(
                                  new Columns(
                                      new Column(),
                                      new Column()
                                      ),
                                  new Cells(
                                      new Cell("f1c1 text"),
                                      new Cell("f1c2 text"),
                                      new Cell("f2c1 text", FontAttr.F2),
                                      new Cell("f2c2 text")
                                      ),
                                  new CellSpacingAttr(0)
                                  ),
                                  FontAttr.F1
                );
            defaultTape.Print(doc, TagSets.Full);
            var lines = defaultTape.GetLines();
            Assert.AreEqual(2, lines.Count);
            Assert.IsTrue(Regex.IsMatch(lines[0].First, "^<f1>\\u200E*f1c1 text\\s+\\u200E*f1c2 text\\s+$"));
            Assert.IsTrue(Regex.IsMatch(lines[1].First, "^<f2>\\u200E*f2c1 text\\s+\\u200E*f2c2 text\\s+$"));
            Assert.IsTrue(string.IsNullOrEmpty(lines[0].Second));
            Assert.IsTrue(string.IsNullOrEmpty(lines[1].Second));
        }

        [Test]
        public void Tape_NonDefaultFont_OnEachCellInRow_InTableWithCellSpacing0()
        {
            var doc = new Doc(new Table(
                new Columns(
                    new Column(),
                    new Column()
                ),
                new Cells(
                    new Cell("f0c1 text"),
                    new Cell("f0c2 text"),
                    new Cell("f2c1 text", FontAttr.F2),
                    new Cell("f2c2 text")
                ),
                new CellSpacingAttr(0))
            );
            defaultTape.Print(doc, TagSets.Full);
            var lines = defaultTape.GetLines();
            Assert.AreEqual(2, lines.Count);
            Assert.IsTrue(Regex.IsMatch(lines[1].First, "^<f2>\\u200E*f2c1 text\\s+\\u200E*f2c2 text\\s+$"));
            Assert.IsTrue(string.IsNullOrEmpty(lines[1].Second));
        }

        [Test]
        public void Tape_NonDefaultFont_OnEachCellInRow_InTableWithCellSpacing0_WithCellOverflow()
        {
            var doc = new Doc(new Table(
                new Columns(
                    new Column(),
                    new Column()
                ),
                new Cells(
                    new Cell("f0c1 text"),
                    new Cell("f0c2 text"),
                    new Cell("f2c1 text bla bla bla bla bla", FontAttr.F2),
                    new Cell("f2c2 text bla bla bla bla bla")
                ),
                new CellSpacingAttr(0))
            );
            defaultTape.Print(doc, TagSets.Full);
            var lines = defaultTape.GetLines();
            Assert.AreEqual(3, lines.Count);
            Assert.AreEqual("<f0>\u200Ef0c1 text                \u200Ef0c2 text                ", lines[0].First);
            Assert.AreEqual("<f2>\u200Ef2c1 text bla b\u200Ef2c2 text bla b", lines[1].First);
            Assert.AreEqual("<f2>\u200Ela bla bla bla \u200Ela bla bla bla ", lines[2].First);
        }

        [Test]
        public void Tape_NonDefaultFont_OnEachCellInRow_InTableWithCellSpacing0_WithinOtherTable()
        {
            var innerTable = new Table(
                new Columns(
                    new Column(),
                    new Column()
                    ),
                new Cells(
                    new Cell("f0c1 text"),
                    new Cell("f0c2 text"),
                    new Cell("f2c1 text", FontAttr.F2),
                    new Cell("f2c2 text")
                    ),
                new CellSpacingAttr(0)
                );

            var doc = new Doc(
                new Table(
                    new Columns(
                        new Column(new WidthAttr(10)),
                        new Column()
                        ),
                    new Cells(
                        new Cell("some text"),
                        new Cell("some other text"),
                        new Cell(new ColSpanAttr(0), innerTable)
                        )
                    )
                );
            defaultTape.Print(doc, TagSets.Full);
            var lines = defaultTape.GetLines();
            Assert.AreEqual(3, lines.Count);
            Assert.IsTrue(Regex.IsMatch(lines[2].First, "^<f2>\\u200E*f2c1 text\\s+\\u200E*f2c2 text\\s+$"));
            Assert.IsTrue(string.IsNullOrEmpty(lines[0].Second));
            Assert.IsTrue(string.IsNullOrEmpty(lines[1].Second));
            Assert.IsTrue(string.IsNullOrEmpty(lines[2].Second));
        }

        [Test]
        public void Tape_NonDefaultFont_OnEachCellInRow_InTableWithCellSpacing1()
        {
            var doc = new Doc(new Table(
                new Columns(
                    new Column(),
                    new Column()
                ),
                new Cells(
                    new Cell("f0c1 text"),
                    new Cell("f0c2 text"),
                    new Cell("f2c1 text", FontAttr.F2),
                    new Cell("f2c2 text"),
                    new Cell("f0c1 text"),
                    new Cell("f0c2 text")
                ),
                new CellSpacingAttr(1))
            );
            defaultTape.Print(doc, TagSets.Full);
            var lines = defaultTape.GetLines();
            Assert.AreEqual(3, lines.Count);
            Assert.IsTrue(Regex.IsMatch(lines[1].First, "^<f2>\\u200E*f2c1 text[\\s\\u200E]*f2c2 text\\s+$"));
            Assert.IsTrue(Regex.IsMatch(lines[2].First, "^<f0>\\u200E*f0c1 text[\\s\\u200E]*f0c2 text\\s+$"));
            Assert.IsTrue(string.IsNullOrEmpty(lines[0].Second));
            Assert.IsTrue(string.IsNullOrEmpty(lines[1].Second));
            Assert.IsTrue(string.IsNullOrEmpty(lines[2].Second));
        }

        [Test]
        public void Tape_NonDefaultFont_InRowWithFirstColspanCell()
        {
            var doc = new Doc(new Table(
                new Columns(
                    new Column(),
                    new Column(),
                    new Column()
                ),
                new Cells(
                    new Cell("f0c1 text"),
                    new Cell("f0c2 text"),
                    new Cell("f0c3 text"),
                    new Cell("f2c1 text", new ColSpanAttr(2), FontAttr.F2),
                    new Cell("f2c2 text"),
                    new Cell("f0c1 text"),
                    new Cell("f0c2 text"),
                    new Cell("f0c3 text")
                ),
                new CellSpacingAttr(1))
            );
            defaultTape.Print(doc, TagSets.Full);
            var lines = defaultTape.GetLines();
            Assert.AreEqual(3, lines.Count);
            Assert.IsTrue(Regex.IsMatch(lines[1].First, "^<f2>\\u200E*f2c1 text\\s+.*?f2c2 text\\s+.*$"));
            // должен вернутся шрифт по-умолчанию
            Assert.IsTrue(Regex.IsMatch(lines[2].First, "^<f0>\\u200E*f0c1 text\\s+.*?f0c2 text\\s+.*?f0c3 text\\s+$"));
            Assert.IsTrue(string.IsNullOrEmpty(lines[0].Second));
            Assert.IsTrue(string.IsNullOrEmpty(lines[1].Second));
            Assert.IsTrue(string.IsNullOrEmpty(lines[2].Second));
        }

        [Test]
        public void Tape_NonDefaultFont_AfterTable()
        {
            var doc = new Doc(
                new Right("bla bla"),
                new Table(
                    new Columns(
                        new Column(),
                        new Column()
                        ),
                    new Cells(
                        new Cell("f0c1 text", FontAttr.F2),
                        new Cell("f0c2 text"),
                        new Cell("f2c1 text"),
                        new Cell("f2c2 text"),
                        new Cell("f0c1 text", FontAttr.F0),
                        new Cell("f0c2 text")
                        ),
                    new CellSpacingAttr(1)),
                new Left("bla bla"),
                FontAttr.F1
                );
            defaultTape.Print(doc, TagSets.Full);
            var lines = defaultTape.GetLines();
            Assert.AreEqual(5, lines.Count);
            Assert.IsTrue(Regex.IsMatch(lines[0].First, "^<f1>\\u200E*\\s+bla bla$"));
            Assert.IsTrue(Regex.IsMatch(lines[4].First, "^<f1>\\u200E*bla bla\\s+$"));
            Assert.IsTrue(string.IsNullOrEmpty(lines[0].Second));
            Assert.IsTrue(string.IsNullOrEmpty(lines[1].Second));
            Assert.IsTrue(string.IsNullOrEmpty(lines[2].Second));
            Assert.IsTrue(string.IsNullOrEmpty(lines[3].Second));
            Assert.IsTrue(string.IsNullOrEmpty(lines[4].Second));
        }

        [Test]
        public void Tape_Table_WithinCellOfOtherTable()
        {
            var innerTable = new Table(
                new Columns(
                    new Column(),
                    new Column(VAlignAttr.Bottom)
                    ),
                new Cells(
                    new Cell("f0c1"),
                    new Cell("f0c2"),
                    new Cell("f2c1", FontAttr.F2),
                    new Cell("f2c2")
                    ),
                new CellSpacingAttr(0)
                );

            var doc = new Doc(
                new Table(
                    new Columns(
                        new Column(new WidthAttr(10)),
                        new Column()
                        ),
                    new Cells(
                        new Cell("some text"),
                        new Cell("some other text"),
                        new Cell(innerTable, FontAttr.F1),
                        new Cell("text in parent table")
                        )
                    )
                );
            defaultTape.Print(doc, TagSets.Full);
            var lines = defaultTape.GetLines();
            Assert.AreEqual(3, lines.Count);

            Assert.IsTrue(Regex.IsMatch(lines[0].First, "^<f0>.*?some text.*?some other text\\s+$"));
            Assert.IsTrue(Regex.IsMatch(lines[1].First, "^<f1>\\u200E*f0c1.*?f0c2.*?text in parent table\\s+$"));
            Assert.IsTrue(Regex.IsMatch(lines[2].First, "^<f1>\\u200E*f2c1.*?f2c2.*$"));
            Assert.IsTrue(string.IsNullOrEmpty(lines[0].Second));
            Assert.IsTrue(string.IsNullOrEmpty(lines[1].Second));
            Assert.IsTrue(string.IsNullOrEmpty(lines[2].Second));
        }

        [Test(Description = "SPRT-5850")]
        public void Tape_Table_AllColumnsAutoWidthBug()
        {
            const string paperCutText = "-=РАЗРЕЗ БУМАГИ=-";
            var doc = XDocument.Parse("<doc bell=\"\" formatter=\"split\">16 Thg1 21:36 order: 160 #2 Sup<np /><np /><np /><f0><split /></f0><np /><np /><np /><f0>GHI CHЪ!\r\nMУN AN РГ B? XУA!\r\nWithout write-off (efd)\r\nKHФNG CHU?N B?!</f0><np /><np /><f0><np /></f0><f0>"
                + "<table><columns><column autowidth=\"\" minwidth=\"4\" width=\"4\" /><column autowidth=\"\" width=\"0\" /><column autowidth=\"\" width=\"1\" /></columns><cells><ct /><ct>Jasmine Green Milk Tea (R)</ct><ct>1</ct></cells></table></f0><f0>"
                + "<table><columns><column autowidth=\"\" minwidth=\"4\" /><column autowidth=\"\" /><column autowidth=\"\" /></columns><cells><ct /><ct>Matcha Red Bean Milk Tea (R)</ct><ct>1</ct></cells></table></f0><f0>"
                + "<table><columns><column autowidth=\"\" minwidth=\"4\" /><column autowidth=\"\" /><column autowidth=\"\" /></columns><cells><ct /><ct>Pearl Milk Tea (R)</ct><ct>1</ct></cells></table></f0><np /><np /><np /><np /></doc>");
            defaultFontPack = CreateFontPack(60, 60, 60);
            
            var tape = new Tape(defaultFontPack, CharWidthProviderFactory.DefaultCharWidthProvider, paperCutText);
            tape.Print(doc.Root, TagSets.Full);
            var lines = tape.GetLines();

            Assert.AreEqual("<f0>                   Jasmine Green Milk Tea (R)              1", lines[13].First);
            Assert.AreEqual("<f0>                  Matcha Red Bean Milk Tea (R)             1", lines[14].First);
            Assert.AreEqual("<f0>                       Pearl Milk Tea (R)                  1", lines[15].First);

        }

        private static FontPack CreateFontPack(int font0Width, int font1Width, int font2Width)
        {
            var font0 = new Font { Esc = "<f0>", Width = font0Width };
            var font1 = new Font { Esc = "<f1>", Width = font1Width };
            var font2 = new Font { Esc = "<f2>", Width = font2Width };
            var barcodeFont = new BarCodeFont { Esc = "<barcode>", IsSupported = true };
            var logoFont = new LogoFont { Esc = "<logo>", IsSupported = true };
            return new FontPack(font0, font1, font2) { BarCode = barcodeFont, Logo = logoFont};
        }
    }
}