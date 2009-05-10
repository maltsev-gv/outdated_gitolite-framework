using Resto.CashServer.Agent.Print.Tags;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.CashServer.Agent.Print.VirtualTape;
using System.Xml;
using System.Collections.Generic;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Tags
{
    [TestClass]
    public class TagFillTest : TestBase
    {
        [TestMethod]
        public void TagFill_Format()
        {
            var tapeMock = Mockery.Create<ITape>();
            var oldFillSymbols = Randomizer.GetRandomStringLatin1(3);
            var newFillSymbols = Randomizer.GetRandomStringLatin1(4);
            var currentSymbols = oldFillSymbols;

            tapeMock.ExpectGet(t => t.FillSymbols).Returns(currentSymbols);
            tapeMock.ExpectSet(t => t.FillSymbols).Callback(s => currentSymbols = s);

            var doc = new XmlDocument();
            doc.LoadXml("<doc></doc>");

            var childNode = doc.CreateElement("testTag");
            var childNodeTagMock = Mockery.Create<ITag>();
            var tags = new Dictionary<string, ITag>
                           {
                               { TagBr.Instance.Name, TagBr.Instance },
                               { childNode.Name, childNodeTagMock.Object }
                           };

            childNodeTagMock
                .Expect(t => t.Format(tapeMock.Object, childNode, tags))
                .Callback(() => Assert.AreSame(currentSymbols, newFillSymbols));

            var node = doc.DocumentElement.AppendChild(doc.CreateElement(TagFill.Instance.Name));
            var attr = doc.CreateAttribute("symbols");
            attr.Value = newFillSymbols;
            node.Attributes.Append(attr);

            TagFill.Instance.Format(tapeMock.Object, node, tags);

            Assert.AreSame(currentSymbols, oldFillSymbols);
            tapeMock.VerifyAll();
        }
    }
}