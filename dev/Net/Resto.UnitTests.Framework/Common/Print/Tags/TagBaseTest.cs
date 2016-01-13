using System.Collections.Generic;
using System.Xml;
using NUnit.Framework;
using Moq;
using Resto.Framework.Common.Print.Tags;
using Resto.Framework.Common.Print.VirtualTape;
using Resto.Framework.Common.Print.VirtualTape.Fonts;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Tags
{
    [TestFixture]
    public class TagBaseTest : TestFixtureBase
    {

        private Tape tape;
        private FontPack fontPack;

        protected override void SetUp()
        {
            fontPack = new FontPack(
                new Font {Width = 60, ReplaceUnsupportedChars = ReplaceAtoB},
                new Font {Width = 60},
                new Font {Width = 60, ReplaceUnsupportedChars = ReplaceBtoA});

            tape = new Tape(fontPack, CharWidthProviderFactory.DefaultCharWidthProvider, string.Empty);
        }

        [Test]
        public void TagBase_Format() {
            var tapeMock = Mockery.Create<ITape>();

            var tagBaseName = Rand.GetRandomStringLatin1(5);
            var tagBaseMock = new Mock<TagBase>(MockBehavior.Default, tagBaseName) {CallBase = true};

            var innerTag1Name = Rand.GetRandomStringLatin1(5);
            var innerTag1Mock = Mockery.Create<ITag>();
            

            var innerTag2Name = Rand.GetRandomStringLatin1(5);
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
            var innerText1Node = doc.CreateTextNode(Rand.GetRandomStringLatin1(15));
            var innerTag1Node = doc.CreateElement(innerTag1Name);
            var innerText2Node = doc.CreateTextNode(Rand.GetRandomStringLatin1(20));
            var innerTag2Node = doc.CreateElement(innerTag2Name);
            var innerText3Node = doc.CreateTextNode(Rand.GetRandomStringLatin1(25));

            // ReSharper disable PossibleNullReferenceException
            doc.DocumentElement.AppendChild(tagBaseNode);
            // ReSharper restore PossibleNullReferenceException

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
            tapeMock.ExpectGet(t => t.CurrentFont).Returns((Font) null);

            tagBaseMock.Object.Format(tapeMock.Object, tagBaseNode, tags);

            tapeMock.VerifyAll();
            tagBaseMock.VerifyAll();
            innerTag1Mock.VerifyAll();
            innerTag2Mock.VerifyAll();
        }

        [Test]
        public void TagBase_Format_ReplaceUnsupportedChars()
        {
            var doc = new XmlDocument();
            doc.LoadXml("<doc></doc>");

            var f0Text = Rand.GetRandomStringLatin1(55) + "A";
            var f1Text = Rand.GetRandomStringLatin1(55) + "AB";
            var f2Text = Rand.GetRandomStringLatin1(55) + "B";
            var f0 = doc.CreateElement(TagFont.F0.Name);
            f0.InnerText = f0Text;
            var f1 = doc.CreateElement(TagFont.F1.Name);
            f1.InnerText = f1Text;
            var f2 = doc.CreateElement(TagFont.F2.Name);
            f2.InnerText = f2Text;


            var tags = new Dictionary<string, ITag>
                {
                    {TagDoc.Instance.Name, TagDoc.Instance},
                    {TagFont.F0.Name, TagFont.F0},
                    {TagFont.F1.Name, TagFont.F1},
                    {TagFont.F2.Name, TagFont.F2}
                };

            // ReSharper disable PossibleNullReferenceException
            doc.DocumentElement.AppendChild(f0);
            doc.DocumentElement.AppendChild(f1);
            doc.DocumentElement.AppendChild(f2);
            // ReSharper restore PossibleNullReferenceException

            TagDoc.Instance.Format(tape, doc.DocumentElement, tags);

            var lines = tape.GetLines();
            Assert.AreEqual(lines.Count, 3);
            Assert.AreEqual(lines[0].First.Trim(), ReplaceAtoB(f0Text));
            Assert.AreEqual(lines[1].First.Trim(), f1Text);
            Assert.AreEqual(lines[2].First.Trim(), ReplaceBtoA(f2Text));
        }

        private static string ReplaceAtoB(string st)
        {
            return st.Replace("A", "B");
        }

        private static string ReplaceBtoA(string st)
        {
            return st.Replace("B", "A");
        }

    }
}