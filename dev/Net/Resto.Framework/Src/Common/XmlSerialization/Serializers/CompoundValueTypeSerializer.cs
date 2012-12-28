using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Xml;
using JetBrains.Annotations;
using Resto.Framework.Common.XmlSerialization.DeserializationContexts;
using Resto.Framework.Common.XmlSerialization.SerializationContexts;
using Resto.Framework.Common.XmlSerialization.Serializers.Wrappers;
using Resto.Framework.Data;
using log4net.Core;

namespace Resto.Framework.Common.XmlSerialization.Serializers
{
    public sealed class CompoundValueTypeSerializer<T> : BaseSerializer<T> where T : struct
    {
        #region Fields
        [NotNull]
        private readonly FieldWrapper<T>[] fieldWrappers;
        [NotNull]
        private readonly Dictionary<string, FieldWrapper<T>> fieldWrappersByName;
        #endregion

        #region Ctor
        public CompoundValueTypeSerializer()
        {
            Debug.Assert(typeof(T).IsValueType);

            var type = typeof(T);

            fieldWrappers = type
                .GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(field => !field.FieldType.IsSubclassOf(typeof(Delegate)) &&
                                !field.IsDefined(typeof(Transient), false))
                .Select(field => FieldWrapper<T>.CreateFieldWrapper(field))
                .ToArray();

            fieldWrappersByName = fieldWrappers.ToDictionary(fieldWrapper => fieldWrapper.Name);
        }
        #endregion

        #region Methods
        public override T DeepClone(T value, bool byValue, [NotNull] IDeserializationContext context)
        {
            return value;
        }

        public override void WriteElement([NotNull] string name, [NotNull] XmlWriter writer, [NotNull] Type type, T value, bool byValue,
            [NotNull] ISerializationContext context, [NotNull] SerializationMetadata metadata)
        {
            if (name == null)
                throw new ArgumentNullException("name");
            if (writer == null)
                throw new ArgumentNullException("writer");
            if (type == null)
                throw new ArgumentNullException("type");
            if (context == null)
                throw new ArgumentNullException("context");


            writer.WriteStartElement(name);
            if (type != value.GetType())
                WriteTypeAttribute(writer, value.GetType());
            WriteElementContent(writer, value, byValue, context, SerializationMetadata.Empty);
            writer.WriteEndElement();
        }

        public override void WriteElementContent([NotNull] XmlWriter writer, T value, bool byValue,
            [NotNull] ISerializationContext context, [NotNull] SerializationMetadata metadata)
        {
            if (writer == null)
                throw new ArgumentNullException("writer");
            if (context == null)
                throw new ArgumentNullException("context");


            // ReSharper disable ForCanBeConvertedToForeach
            for (var i = 0; i < fieldWrappers.Length; i++)
            // ReSharper restore ForCanBeConvertedToForeach
            {
                fieldWrappers[i].SerializeField(value, writer, context);
            }
        }

        public override T ReadElement([NotNull] XmlReader reader, bool byValue, [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata)
        {
            if (reader == null)
                throw new ArgumentNullException("reader");
            if (context == null)
                throw new ArgumentNullException("context");


            return ReadElementContent(reader, byValue, context, SerializationMetadata.Empty);
        }

        public override T ReadElementContent([NotNull] XmlReader reader, bool byValue, [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata)
        {
            if (reader == null)
                throw new ArgumentNullException("reader");
            if (context == null)
                throw new ArgumentNullException("context");


            var result = new T();
            ReadFields(reader, result, context);
            return result;
        }

        private void ReadFields([NotNull] XmlReader reader, T value, [NotNull] IDeserializationContext context)
        {
            if (reader == null)
                throw new ArgumentNullException("reader");
            if (context == null)
                throw new ArgumentNullException("context");


            if (reader.IsEmptyElement)
                return;

            reader.Read();
            while (reader.NodeType != XmlNodeType.None)
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        //parsing field value
                        var elementName = reader.Name;
                        FieldWrapper<T> fieldWrapper;
                        if (!fieldWrappersByName.TryGetValue(elementName, out fieldWrapper))
                        {
                            //Для обратной совместимости игнорируем незнакомые поля
                            if (LogWrapper.Log.Logger.IsEnabledFor(Level.Trace))
                                LogWrapper.Log.Logger.Log(typeof(Serializer), Level.Trace, "Unknown field " + elementName + ". " + typeof(T), null);

                            reader.Skip();
                            continue;
                        }

                        fieldWrapper.DeserializeField(value, reader, context);
                        reader.Read();
                        break;

                    case XmlNodeType.EndElement:
                        return;

                    default:
                        reader.Read();
                        break;
                }
            }
            throw new SerializerException("Unexpected end of data. " + typeof(T));
        }

        public override string ToDebugString(T value, int depth)
        {
            if (depth == 0)
                return value.GetType().Name + "@" + value.GetHashCode();

            var result = fieldWrappers
                .Select(fieldWrapper => fieldWrapper.Name + ": " + fieldWrapper.GetFieldValueDebugString(value, depth - 1))
                .Join(", ");

            return "{" + result + "}";
        }
        #endregion
    }
}