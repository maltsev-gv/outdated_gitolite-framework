using NUnit.Framework;

using System.Xml;
using System.Collections.Generic;

using Resto.Framework.Common.Print.Tags;
using Resto.Framework.Common.Print.VirtualTape;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Tags
{
    [TestFixture]
    public class TagFLineTest : TestFixtureBase
    {
        [Test]
        public void TagFLine_Format()
        {
            var tapeMock = Mockery.Create<ITape>();
            var oldFillSymbols = Rand.GetRandomStringLatin1(3);
            var newFillSymbols = Rand.GetRandomStringLatin1(4);
            var currentSymbols = oldFillSymbols;

            var callOrder = new CallOrder();
            tapeMock.ExpectGet(t => t.FillSymbols).Returns(currentSymbols);
            tapeMock.ExpectSet(t => t.FillSymbols).InOrder(callOrder, 1, 3).Callback(s => currentSymbols = s);
            tapeMock.Expect(t => t.NewParagraph()).InOrder(callOrder, 0, 2);

            var doc = new XmlDocument();
            doc.LoadXml("<doc></doc>");

            var tags = new Dictionary<string, ITag>
                           {
                               { TagBr.Instance.Name, TagBr.Instance },
                           };

            var node = doc.DocumentElement.AppendChild(doc.CreateElement(TagFill.Fill.Name));

            var attr = doc.CreateAttribute("symbols");
            attr.Value = newFillSymbols;
            node.Attributes.Append(attr);

            TagFLine.Instance.Format(tapeMock.Object, node, tags);

            Assert.AreSame(currentSymbols, oldFillSymbols);
            tapeMock.VerifyAll();
        }
    }
}