using Moq;
using Resto.CashServer.Agent.Print.Tags;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.CashServer.Agent.Print.Alignment;
using Resto.CashServer.Agent.Print.VirtualTape;
using System.Xml;
using System.Collections.Generic;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Tags
{
    [TestClass]
    public class TagAlignTest : TestBase
    {
        private Dictionary<string, ITag> tags;
        private Mock<IAlign> defaultAlignMock;
        private Mock<ITag> childNodeTagMock;
        private Mock<ITape> tapeMock;
        private XmlElement childNode;
        private XmlDocument doc;

        protected override void TestInitialize()
        {
            base.TestInitialize();
            tapeMock = Mockery.Create<ITape>();
            defaultAlignMock = Mockery.Create<IAlign>();

            doc = new XmlDocument();
            doc.LoadXml("<doc></doc>");
            childNode = doc.CreateElement("testTag");

            childNodeTagMock = Mockery.Create<ITag>();
            tags = new Dictionary<string, ITag> {{childNode.Name, childNodeTagMock.Object}};
        }

        [TestMethod]
        public void TagAlign_CenterFormat()
        {
            TagAlign_Format(AlignCenter.Instance, TagAlign.Center);
        }

        [TestMethod]
        public void TagAlign_JustifyFormat()
        {
            TagAlign_Format(AlignJustify.Instance, TagAlign.Justify);
        }

        [TestMethod]
        public void TagAlign_LeftFormat()
        {
            TagAlign_Format(AlignLeft.Instance, TagAlign.Left);
        }

        [TestMethod]
        public void TagAlign_RightFormat()
        {
            TagAlign_Format(AlignRight.Instance, TagAlign.Right);
        }

        private void TagAlign_Format(IAlign tagAlign, ITag tag)
        {
            var currentAlign = defaultAlignMock.Object;
            tapeMock.ExpectGet(t => t.Align).Returns(currentAlign);
            tapeMock.Expect(t => t.SetAlign(tagAlign)).Callback(() => currentAlign = tagAlign);
            tapeMock
                .Expect(t => t.SetAlign(defaultAlignMock.Object))
                .Callback(() => currentAlign = defaultAlignMock.Object);

            childNodeTagMock
                .Expect(t => t.Format(tapeMock.Object, childNode, tags))
                .Callback(() => Assert.AreSame(currentAlign, tagAlign));
            
            var node = doc.DocumentElement.AppendChild(doc.CreateElement(tag.Name));
            node.AppendChild(childNode);
            tags.Add(tag.Name, tag);

            tag.Format(tapeMock.Object, node, tags);
            Assert.AreSame(currentAlign, defaultAlignMock.Object);

            tapeMock.VerifyAll();
            childNodeTagMock.VerifyAll();
            defaultAlignMock.VerifyAll();
        }
    }
}