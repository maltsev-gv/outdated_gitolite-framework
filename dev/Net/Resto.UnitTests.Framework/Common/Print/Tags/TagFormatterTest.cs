using Moq;
using Resto.CashServer.Agent.Print.Tags;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.CashServer.Agent.Print.TextBlockFormatters;
using Resto.CashServer.Agent.Print.VirtualTape;
using System.Xml;
using System.Collections.Generic;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Tags
{
    [TestClass]
    public class TagFormatterTest : TestBase
    {
        private Dictionary<string, ITag> tags;
        private Mock<ITextBlockFormatter> defaultFormatterMock;
        private Mock<ITag> childNodeTagMock;
        private Mock<ITape> tapeMock;
        private XmlElement childNode;
        private XmlDocument doc;

        protected override void TestInitialize()
        {
            base.TestInitialize();
            tapeMock = Mockery.Create<ITape>();
            defaultFormatterMock = Mockery.Create<ITextBlockFormatter>();

            doc = new XmlDocument();
            doc.LoadXml("<doc></doc>");
            childNode = doc.CreateElement("testTag");

            childNodeTagMock = Mockery.Create<ITag>();
            tags = new Dictionary<string, ITag> { { childNode.Name, childNodeTagMock.Object } };
        }

        [TestMethod]
        public void TagFormatter_CutFormat()
        {
            TagFormatter_Format(new CutFormatter(), TagFormatter.Cut);
        }

        [TestMethod]
        public void TagFormatter_SplitFormat()
        {
            TagFormatter_Format(new SplitFormatter(), TagFormatter.Split);
        }

        [TestMethod]
        public void TagFormatter_WrapFormat()
        {
            TagFormatter_Format(new WrapFormatter(), TagFormatter.Wrap);
        }

        private void TagFormatter_Format(ITextBlockFormatter formatter, ITag tag)
        {
            var currentFormatter = defaultFormatterMock.Object;
            tapeMock.ExpectGet(t => t.TextBlockFormatter).Returns(currentFormatter);
            tapeMock.ExpectSet(t => t.TextBlockFormatter).Callback(f => currentFormatter = f);

            childNodeTagMock.Expect(t => t.Format(tapeMock.Object, childNode, tags)).Callback(
                () => Assert.AreSame(currentFormatter.GetType(), formatter.GetType()));

            var node = doc.DocumentElement.AppendChild(doc.CreateElement(tag.Name));
            node.AppendChild(childNode);
            tags.Add(tag.Name, tag);

            tag.Format(tapeMock.Object, node, tags);
            Assert.AreSame(currentFormatter, defaultFormatterMock.Object);

            tapeMock.VerifyAll();
            childNodeTagMock.VerifyAll();
            defaultFormatterMock.VerifyAll();
        }
    }
}