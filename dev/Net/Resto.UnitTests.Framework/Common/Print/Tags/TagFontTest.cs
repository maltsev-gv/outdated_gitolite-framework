using Moq;
using Resto.CashServer.Agent.Print.Tags;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.CashServer.Agent.Print.VirtualTape;
using System.Xml;
using System.Collections.Generic;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Tags
{
    [TestClass]
    public class TagFontTest : TestBase
    {
        private Dictionary<string, ITag> tags;
        private FontPack fontPack;
        private Mock<ITag> childNodeTagMock;
        private Mock<ITape> tapeMock;
        private XmlElement childNode;
        private XmlDocument doc;

        protected override void TestInitialize()
        {
            base.TestInitialize();
            tapeMock = Mockery.Create<ITape>();
            
            var font0 = new Font { Esc = Randomizer.GetRandomString(4), Width = Randomizer.GetRandomInt32(10, 20) };
            var font1 = new Font { Esc = Randomizer.GetRandomString(4), Width = Randomizer.GetRandomInt32(20, 30) };
            var font2 = new Font { Esc = Randomizer.GetRandomString(4), Width = Randomizer.GetRandomInt32(30, 40) };
            fontPack = new FontPack{ Font0 = font0, Font1 = font1, Font2 = font2 };
            tapeMock.ExpectGet(t => t.Fonts).Returns(fontPack);

            doc = new XmlDocument();
            doc.LoadXml("<doc></doc>");
            childNode = doc.CreateElement("testTag");

            childNodeTagMock = Mockery.Create<ITag>();
            tags = new Dictionary<string, ITag> { { childNode.Name, childNodeTagMock.Object } };
        }


        [TestMethod]
        public void TagFont_F0Format()
        {
            TagFont_Format(fontPack.Font0, Randomizer.GetRandomObject(fontPack.Font1, fontPack.Font2), TagFont.F0);
        }

        [TestMethod]
        public void TagFont_F1Format()
        {
            TagFont_Format(fontPack.Font1, Randomizer.GetRandomObject(fontPack.Font0, fontPack.Font2), TagFont.F1);
        }

        [TestMethod]
        public void TagFont_F2Format()
        {
            TagFont_Format(fontPack.Font2, Randomizer.GetRandomObject(fontPack.Font0, fontPack.Font1), TagFont.F2);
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