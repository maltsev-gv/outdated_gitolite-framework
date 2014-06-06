using Moq;

using NUnit.Framework;

using System.Xml;
using System.Collections.Generic;

using Resto.Framework.Common.Print.Tags;
using Resto.Framework.Common.Print.VirtualTape;
using Resto.Framework.Common.Print.VirtualTape.Fonts;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Tags
{
    [TestFixture]
    public class TagFontTest : TestFixtureBase
    {
        private Dictionary<string, ITag> tags;
        private FontPack fontPack;
        private Mock<ITag> childNodeTagMock;
        private Mock<ITape> tapeMock;
        private XmlElement childNode;
        private XmlDocument doc;

        protected override void SetUp()
        {
            base.SetUp();
            tapeMock = Mockery.Create<ITape>();

            var font0 = new Font { Esc = Rand.GetRandomString(4), Width = Rand.GetRandomInt32(10, 20) };
            var font1 = new Font { Esc = Rand.GetRandomString(4), Width = Rand.GetRandomInt32(20, 30) };
            var font2 = new Font { Esc = Rand.GetRandomString(4), Width = Rand.GetRandomInt32(30, 40) };
            fontPack = new FontPack(font0, font1, font2);
            tapeMock.ExpectGet(t => t.Fonts).Returns(fontPack);

            doc = new XmlDocument();
            doc.LoadXml("<doc></doc>");
            childNode = doc.CreateElement("testTag");

            childNodeTagMock = Mockery.Create<ITag>();
            tags = new Dictionary<string, ITag> { { childNode.Name, childNodeTagMock.Object } };
        }


        [Test]
        public void TagFont_F0Format()
        {
            TagFont_Format(fontPack.Font0, Rand.GetRandomObject(fontPack.Font1, fontPack.Font2), TagFont.F0);
        }

        [Test]
        public void TagFont_F1Format()
        {
            TagFont_Format(fontPack.Font1, Rand.GetRandomObject(fontPack.Font0, fontPack.Font2), TagFont.F1);
        }

        [Test]
        public void TagFont_F2Format()
        {
            TagFont_Format(fontPack.Font2, Rand.GetRandomObject(fontPack.Font0, fontPack.Font1), TagFont.F2);
        }

        private void TagFont_Format(Font font, Font oldFont, ITag tag)
        {
            var currentFont = oldFont;
            tapeMock.ExpectGet(t => t.CurrentFont).Returns(currentFont);
            tapeMock.Expect(t => t.SetFont(font)).Callback(() => currentFont = font);
            tapeMock.Expect(t => t.SetFont(oldFont)).Callback(() => currentFont = oldFont);

            childNodeTagMock.Expect(t => t.Format(tapeMock.Object, childNode, tags)).Callback(
                () => Assert.AreSame(currentFont, font));

            var node = doc.DocumentElement.AppendChild(doc.CreateElement(tag.Name));
            node.AppendChild(childNode);
            tags.Add(tag.Name, tag);

            tag.Format(tapeMock.Object, node, tags);
            Assert.AreSame(currentFont, oldFont);

            tapeMock.VerifyAll();
            childNodeTagMock.VerifyAll();
        }
    }
}