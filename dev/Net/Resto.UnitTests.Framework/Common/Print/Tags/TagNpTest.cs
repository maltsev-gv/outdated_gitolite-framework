using Resto.CashServer.Agent.Print.Tags;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.CashServer.Agent.Print.VirtualTape;
using System.Xml;
using System.Collections.Generic;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Tags
{
    [TestClass]
    public class TagNpTest : TestBase
    {
        [TestMethod]
        public void TagNp_Format()
        {
            var tapeMock = Mockery.Create<ITape>();
            tapeMock.Expect(t => t.NewParagraph());

            var doc = new XmlDocument();
            doc.LoadXml("<doc></doc>");

            var node = doc.DocumentElement.AppendChild(doc.CreateElement(TagNp.Instance.Name));
            var tags = new Dictionary<string, ITag> { { TagNp.Instance.Name, TagNp.Instance } };

            TagNp.Instance.Format(tapeMock.Object, node, tags);

            tapeMock.VerifyAll();
        }
    }
}