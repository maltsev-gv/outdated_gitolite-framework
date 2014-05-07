using Moq;
using NUnit.Framework;

using System.Xml;
using System.Collections.Generic;

using Resto.Framework.Common.Print.Alignment;
using Resto.Framework.Common.Print.Tags;
using Resto.Framework.Common.Print.TextBlockFormatters;
using Resto.Framework.Common.Print.VirtualTape;
using Resto.Framework.Common.Print.VirtualTape.Fonts;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Tags
{
    [TestFixture]
    public class TagDocTest : TestFixtureBase
    {
        private Dictionary<string, ITag> tags;
        private Mock<ITag> childNodeTagMock;
        private Mock<ITape> tapeMock;
        private XmlElement childNode;
        private XmlDocument doc;

        protected override void SetUp()
        {
            base.SetUp();
            tapeMock = Mockery.Create<ITape>();

            doc = new XmlDocument();
            doc.LoadXml("<doc></doc>");
            childNode = doc.CreateElement("testTag");

            childNodeTagMock = Mockery.Create<ITag>();
            tags = new Dictionary<string, ITag> { { childNode.Name, childNodeTagMock.Object } };
        }

        [Test]
        public void TagDoc_Format_Simple()
        {
            TagDoc_Format();
        }

        [Test]
        public void TagDoc_Format_NoChildNodes()
        {
            TagDoc.Instance.Format(tapeMock.Object, doc.DocumentElement, tags);
            tapeMock.VerifyAll();
        }

        [Test]
        public void TagDoc_Format_AlignCenter()
        {
            tapeMock.Expect(t => t.SetAlign(AlignCenter.Instance));
            TagDoc_Format("align", TagAlign.Center.Name);
        }

        [Test]
        public void TagDoc_Format_AlignJustify()
        {
            tapeMock.Expect(t => t.SetAlign(AlignJustify.Instance));
            TagDoc_Format("align", TagAlign.Justify.Name);
        }

        [Test]
        public void TagDoc_Format_AlignLeft()
        {
            tapeMock.Expect(t => t.SetAlign(AlignLeft.Instance));
            TagDoc_Format("align", TagAlign.Left.Name);
        }

        [Test]
        public void TagDoc_Format_AlignRight()
        {
            tapeMock.Expect(t => t.SetAlign(AlignRight.Instance));
            TagDoc_Format("align", TagAlign.Right.Name);
        }

        [Test]
        public void TagDoc_Format_FontF0()
        {
            var fonts = CreateFontPack(20, 30, 40);
            tapeMock.Expect(t => t.SetFont(fonts.Font0));
            tapeMock.ExpectGet(t => t.Fonts).Returns(fonts);
            TagDoc_Format("font", TagFont.F0.Name);
        }

        [Test]
        public void TagDoc_Format_FontF1()
        {
            var fonts = CreateFontPack(20, 30, 40);
            tapeMock.Expect(t => t.SetFont(fonts.Font1));
            tapeMock.ExpectGet(t => t.Fonts).Returns(fonts);
            TagDoc_Format("font", TagFont.F1.Name);
        }

        [Test]
        public void TagDoc_Format_FontF2()
        {
            var fonts = CreateFontPack(20, 30, 40);
            tapeMock.Expect(t => t.SetFont(fonts.Font2));
            tapeMock.ExpectGet(t => t.Fonts).Returns(fonts);
            TagDoc_Format("font", TagFont.F2.Name);
        }

        [Test]
        public void TagDoc_Format_FormatterCut()
        {
            tapeMock
                .ExpectSet(t => t.TextBlockFormatter)
                .Callback(f => Assert.AreEqual(typeof(CutFormatter), f.GetType()));
            TagDoc_Format("formatter", TagFormatter.Cut.Name);
        }

        [Test]
        public void TagDoc_Format_FormatterSplit()
        {
            tapeMock
                .ExpectSet(t => t.TextBlockFormatter)
                .Callback(f => Assert.AreEqual(typeof(SplitFormatter), f.GetType()));
            TagDoc_Format("formatter", TagFormatter.Split.Name);
        }

        [Test]
        public void TagDoc_Format_FormatterWrap()
        {
            tapeMock
                .ExpectSet(t => t.TextBlockFormatter)
                .Callback(f => Assert.AreEqual(typeof(WrapFormatter), f.GetType()));
            TagDoc_Format("formatter", TagFormatter.Wrap.Name);
        }

        private void TagDoc_Format(string attrName, string attrValue)
        {
            var attr = doc.CreateAttribute(attrName);
            attr.Value = attrValue;
            doc.DocumentElement.Attributes.Append(attr);
            TagDoc_Format();
        }

        private void TagDoc_Format()
        {
            childNodeTagMock.Expect(t => t.Format(tapeMock.Object, childNode, tags));
            doc.DocumentElement.AppendChild(childNode);
            TagDoc.Instance.Format(tapeMock.Object, doc.DocumentElement, tags);
            tapeMock.VerifyAll();
            childNodeTagMock.VerifyAll();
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