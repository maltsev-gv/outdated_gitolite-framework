using NUnit.Framework;
using System.Xml;
using System.Collections.Generic;

using Resto.Framework.Common.Print.Tags;
using Resto.Framework.Common.Print.VirtualTape;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Tags
{
    [TestFixture]
    public class TagBrTest : TestFixtureBase
    {
        [Test]
        public void TagBr_Format()
        {
            var tapeMock = Mockery.Create<ITape>();
            tapeMock.Expect(t => t.NewLine());

            var doc = new XmlDocument();
            doc.LoadXml("<doc></doc>");

            var node = doc.DocumentElement.AppendChild(doc.CreateElement(TagBr.Instance.Name));
            var tags = new Dictionary<string, ITag> { { TagBr.Instance.Name, TagBr.Instance } };

            TagBr.Instance.Format(tapeMock.Object, node, tags);

            tapeMock.VerifyAll();
        }
    }
}