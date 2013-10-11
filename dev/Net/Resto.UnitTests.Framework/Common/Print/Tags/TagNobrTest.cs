using Moq;
using Resto.CashServer.Agent.Print.Tags;
using NUnit.Framework;
using Resto.CashServer.Agent.Print.TextBlockFormatters;
using Resto.CashServer.Agent.Print.VirtualTape;
using System.Xml;
using System.Collections.Generic;
using Resto.Framework.Common.Print.VirtualTape;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Tags
{
    [TestFixture]
    public sealed class TagNobrTest : TestFixtureBase
    {
        [Test]
        public void TagNobr_Format()
        {
            var charWidthProvider = Mockery.Create<ICharWidthProvider>().Object;
            charWidthProvider.MoqExpect(cwp => cwp.GetCharWidth(It.IsAny<char>())).Returns(1);

            var tape = new Tape(CreateFontPack(20, 20, 20), charWidthProvider, AutoReplaceProviderFactory.DefaultAutoReplaceProvider, string.Empty)
            {
                TextBlockFormatter = new SplitFormatter()
            };

            var doc = new XmlDocument();
            doc.LoadXml("<doc></doc>");

            var line1 = Rand.GetRandomStringLatin1(15);
            var line2 = Rand.GetRandomStringLatin1(14);

            doc.DocumentElement.AppendChild(doc.CreateTextNode(line1));
            doc.DocumentElement.AppendChild(doc.CreateElement(TagNobr.Instance.Name));
            doc.DocumentElement.AppendChild(doc.CreateTextNode(line2));
            var tags = new Dictionary<string, ITag>
                           {
                               { TagDoc.Instance.Name, TagDoc.Instance },
                               { TagNobr.Instance.Name, TagNobr.Instance }
                           };

            tape.Print(doc.DocumentElement, tags);
            var lines = tape.GetLines();
            Assert.AreEqual(2, lines.Count);
            Assert.AreEqual(tape.CurrentFont.Esc + line1 + "\u00A0" + line2.Substring(0, 4), lines[0]);
            Assert.AreEqual(line2.Substring(4) + new string(' ', 10), lines[1]);
        }

        private static FontPack CreateFontPack(int font0Width, int font1Width, int font2Width)
        {
            var font0 = new Font { Esc = "<f0>", Width = font0Width };
            var font1 = new Font { Esc = "<f1>", Width = font1Width };
            var font2 = new Font { Esc = "<f2>", Width = font2Width };
            return new FontPack(font0, font1, font2);
        }
    }
}