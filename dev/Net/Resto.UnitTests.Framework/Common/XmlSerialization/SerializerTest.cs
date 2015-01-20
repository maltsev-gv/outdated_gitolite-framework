using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using JetBrains.Annotations;
using NUnit.Framework;
using Resto.Framework.Common;
using Resto.Framework.Common.XmlSerialization;
using Resto.Framework.Common.XmlSerialization.DeserializationContexts;

namespace Resto.UnitTests.Framework.Common.XmlSerialization
{
    [TestFixture]
    public sealed class SerializerTest
    {
        [Test]
        public void ReadOnlyCollectionSerialization()
        {
            CheckCollectionSupport(new[] { 2, 17, 42 }.AsReadOnly());
        }

        [Test]
        public void ArraySerialization()
        {
            CheckCollectionSupport(new[] { 2, 17, 42 });
        }

        private static void CheckCollectionSupport<T>([NotNull] T values)
           where T : IEnumerable<int>
        {
            var originalEntity = new RootEntity { Values = values };
            var xml = ToXml(originalEntity);
            var deserializedEntity = FromXml<RootEntity>(xml);

            CollectionAssert.AreEqual(originalEntity.Values, deserializedEntity.Values);
        }

        private sealed class RootEntity
        {
            public IEnumerable<int> Values;
        }

        private static string ToXml<T>([NotNull] T instance) where T : class
        {
            if (instance == null)
                throw new ArgumentNullException("instance");

            var sb = new StringBuilder();
            var settings = new XmlWriterSettings
            {
                Indent = false,
                CheckCharacters = false,
                OmitXmlDeclaration = true
            };
            using (var xmlTextWriter = XmlWriter.Create(sb, settings))
            {
                Serializer.SerializeToDocument(instance, xmlTextWriter, instance.GetType().Name);
                xmlTextWriter.Flush();
            }
            return sb.ToString();
        }

        private static T FromXml<T>([NotNull] string serializedEntity) where T : class
        {
            using (var sr = new StringReader(serializedEntity))
            using (var reader = XmlReader.Create(sr, new XmlReaderSettings { CheckCharacters = false }))
            {
                return (T)Serializer.Deserialize(typeof(T), reader, new StandaloneDeserializationContext(), true);
            }
        }
    }
}
