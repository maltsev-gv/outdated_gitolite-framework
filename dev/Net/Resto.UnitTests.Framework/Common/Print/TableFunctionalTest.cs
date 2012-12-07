using System.Text.RegularExpressions;

using NUnit.Framework;
using Moq;
using Resto.CashServer.Agent.Print.Tags;
using Resto.CashServer.Agent.Print.Tags.Xml;
using Resto.CashServer.Agent.Print.VirtualTape;
using Resto.Framework.Common.Print.VirtualTape;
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
            defaultTape = new Tape(defaultFontPack, defaultCharWidthProvider, string.Empty);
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
            Assert.IsTrue(Regex.IsMatch(lines[0], "^<f1>f1c1 text\\s+f1c2 text\\s+$"));
            Assert.IsTrue(Regex.IsMatch(lines[1], "^<f2>f2c1 text\\s+f2c2 text\\s+$"));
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
            Assert.IsTrue(Regex.IsMatch(lines[1], "^<f2>f2c1 text\\s+f2c2 text\\s+$"));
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
            Assert.AreEqual("<f0>f0c1 text                f0c2 text                ", lines[0]);
            Assert.AreEqual("<f2>f2c1 text bla bf2c2 text bla b", lines[1]);
            Assert.AreEqual("<f2>la bla bla bla la bla bla bla ", lines[2]);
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
            Assert.IsTrue(Regex.IsMatch(lines[2], "^<f2>f2c1 text\\s+f2c2 text\\s+$"));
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
            Assert.IsTrue(Regex.IsMatch(lines[1], "^<f2>f2c1 text\\s+f2c2 text\\s+$"));
            Assert.IsTrue(Regex.IsMatch(lines[2], "^<f0>f0c1 text\\s+f0c2 text\\s+$"));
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
            Assert.IsTrue(Regex.IsMatch(lines[1], "^<f2>f2c1 text\\s+f2c2 text\\s+$"));
            // должен вернутся шрифт по-умолчанию
            Assert.IsTrue(Regex.IsMatch(lines[2], "^<f0>f0c1 text\\s+f0c2 text\\s+f0c3 text\\s+$"));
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
            Assert.IsTrue(Regex.IsMatch(lines[0], "^<f1>\\s+bla bla$"));
            Assert.IsTrue(Regex.IsMatch(lines[4], "^<f1>bla bla\\s+$"));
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

            Assert.IsTrue(Regex.IsMatch(lines[0], "^<f0>some text\\s+some other text\\s+$"));
            Assert.IsTrue(Regex.IsMatch(lines[1], "^<f1>f0c1\\s*f0c2\\s+text in parent table\\s+$"));
            Assert.IsTrue(Regex.IsMatch(lines[2], "^<f1>f2c1\\s*f2c2\\s+$"));
        }

        [Test]
        [Ignore]
        public void Tape_RMS_29269()
        {
            var tape = new Tape(CreateFontPack(42, 30, 30), defaultCharWidthProvider, "--РАЗРЕЗ БУМАГИ--");
            var doc = new Doc(
                new Table(
                    new Columns(
                        new Column(),
                        new Column(AlignAttr.Right, new AutoWidthAttr()),
                        new Column(AlignAttr.Right, new AutoWidthAttr())
                        ),
                    new Cells(
                        new LineCell("-"),
                        new TextCell("Наименование"),
                        new TextCell("Кол-во"),
                        new TextCell("Сумма"),
                        new LineCell("-"),
                        new TextCell("Молочный коктейль", FontAttr.F2),
                        new TextCell("1", FontAttr.F2),
                        new TextCell("25,00", FontAttr.F2)
                    )
                )
            );
            tape.Print(doc, TagSets.Full);
            var lines = tape.GetLines();

            Assert.AreEqual(4, lines.Count);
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