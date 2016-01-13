using System;
using System.Diagnostics;
using Moq;
using NUnit.Framework;

using System.Xml;
using System.Collections.Generic;

using Resto.Framework.Common.Print.Tags;
using Resto.Framework.Common.Print.Tags.Xml;
using Resto.Framework.Common.Print.VirtualTape;
using Resto.Framework.Common.Print.VirtualTape.Fonts;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Print.Tags
{
    [TestFixture]
    public class TagPulseTest : TestFixtureBase
    {
        [Test]
        public void TagPulse_Format()
        {
            TagPulse_TestFormat(ConvertToPulse);
            TagPulse_TestFormat(null);
        }

        private string ConvertToPulse()
        {
            return "abcdef";
        }

        private void TagPulse_TestFormat(PulseFont.ConvertToPulseDelegate convertToPulseHandler)
        {
            var fontPack = new FontPack(new Font(), new Font(), new Font())
                {
                    Pulse = new PulseFont {ConvertToPulse = convertToPulseHandler}
                };
            var tape = new Tape(fontPack, CharWidthProviderFactory.DefaultCharWidthProvider, string.Empty);

            var doc = new XmlDocument();
            doc.LoadXml("<doc></doc>");
            var node = doc.DocumentElement.AppendChild(doc.CreateElement(TagPulse.Instance.Name));

            var tags = new Dictionary<string, ITag> {{TagPulse.Instance.Name, TagPulse.Instance}};

            TagPulse.Instance.Format(tape, node, tags);

            var lines = tape.GetLines();

            if (convertToPulseHandler != null)
            {
                Assert.AreEqual(lines.Count, 1);
                Assert.AreEqual(lines[0].First, string.Empty);
                Assert.AreEqual(lines[0].Second, convertToPulseHandler());
            }
            else
                Assert.AreEqual(lines.Count, 0);
        }
    }
}