using System.Collections.Generic;
using System.Xml;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Resto.CashServer.Agent.Print.Tags;
using Resto.CashServer.Agent.Print.VirtualTape;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Tags
{
    [TestClass]
    public class TagBaseTest : TestBase
    {
        [TestMethod]
        public void TagBase_Format() {
            var tapeMock = Mockery.Create<ITape>();

            var tagBaseName = Randomizer.GetRandomStringLatin1(5);
            var tagBaseMock = new Mock<TagBase>(MockBehavior.Default, tagBaseName) {CallBase = true};

            var innerTag1Name = Randomizer.GetRandomStringLatin1(5);
            var innerTag1Mock = Mockery.Create<ITag>();
            

            var innerTag2Name = Randomizer.GetRandomStringLatin1(5);
            var innerTag2Mock = Mockery.Create<ITag>();
            

            var doc = new XmlDocument();
            doc.LoadXml("<doc></doc>");

            var tags = new Dictionary<string, ITag>
                           {
                               { tagBaseName, tagBaseMock.Object },
                               { innerTag1Name, innerTag1Mock.Object },
                               { innerTag2Name, innerTag2Mock.Object }
                           };

            var tagBaseNode = doc.CreateElement(tagBaseName);
            var innerText1Node = doc.CreateTextNode(Randomizer.GetRandomStringLatin1(15));
            var innerTag1Node = doc.CreateElement(innerTag1Name);
            var innerText2Node = doc.CreateTextNode(Randomizer.GetRandomStringLatin1(20));
            var innerTag2Node = doc.CreateElement(innerTag2Name);
            var innerText3Node = doc.CreateTextNode(Randomizer.GetRandomStringLatin1(25));

            doc.DocumentElement.AppendChild(tagBaseNode);
            tagBaseNode.AppendChild(innerText1Node);
            tagBaseNode.AppendChild(innerTag1Node);
            tagBaseNode.AppendChild(innerText2Node);
            tagBaseNode.AppendChild(innerTag2Node);
            tagBaseNode.AppendChild(innerText3Node);

            var callOrder = new CallOrder();
            tapeMock.Expect(t => t.AppendTextBlock(innerText1Node.Value)).InOrder(callOrder, 0);
            innerTag1Mock.Expect(t => t.Format(tapeMock.Object, innerTag1Node, tags)).InOrder(callOrder, 1);
            tapeMock.Expect(t => t.AppendTextBlock(innerText2Node.Value)).InOrder(callOrder, 2);
            innerTag2Mock.Expect(t => t.Format(tapeMock.Object, innerTag2Node, tags)).InOrder(callOrder, 3);
            tapeMock.Expect(t => t.AppendTextBlock(innerText3Node.Value)).InOrder(callOrder, 4);

            tagBaseMock.Object.Format(tapeMock.Object, tagBaseNode, tags);

            tapeMock.VerifyAll();
            tagBaseMock.VerifyAll();
            innerTag1Mock.VerifyAll();
            innerTag2Mock.VerifyAll();
        }
    }
}