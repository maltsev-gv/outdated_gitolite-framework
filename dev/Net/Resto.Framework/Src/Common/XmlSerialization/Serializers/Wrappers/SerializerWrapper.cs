using System;
using System.Diagnostics;
using System.Xml;
using JetBrains.Annotations;
using Resto.Framework.Common.XmlSerialization.DeserializationContexts;
using Resto.Framework.Common.XmlSerialization.SerializationContexts;
using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization.Serializers.Wrappers
{
    internal abstract class SerializerWrapper<T>
    {
        #region Inner Types
        private sealed class SerializerWrapperForSealedType : SerializerWrapper<T>
        {
            [NotNull]
            private readonly ISerializer<T> serializer;

            internal SerializerWrapperForSealedType()
            {
                Debug.Assert(typeof(T).IsSealed);
                serializer = SerializersManager.GetSerializer<T>();
            }

            internal override T DeepClone(T value, bool byValue, [NotNull] IDeserializationContext context)
            {
                return serializer.DeepClone(value, byValue, context);
            }

            internal override void WriteElement([NotNull] string name, [NotNull] XmlWriter writer, T value, bool byValue,
                [NotNull] ISerializationContext context, [NotNull] SerializationMetadata metadata)
            {
                Debug.Assert(name != null);
                Debug.Assert(writer != null);
                Debug.Assert(context != null);

                serializer.WriteElement(name, writer, typeof(T), value, byValue, context, metadata);
            }

            internal override T ReadElement([NotNull] XmlReader reader, bool byValue, [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata)
            {
                Debug.Assert(reader != null);
                Debug.Assert(context != null);

                return serializer.ReadElement(reader, byValue, context, metadata);
            }

            internal override string ToDebugString(T value, int depth)
            {
                // ReSharper disable CompareNonConstrainedGenericWithNull
                return value == null ? "null" : serializer.ToDebugString(value, depth);
                // ReSharper restore CompareNonConstrainedGenericWithNull
            }

            internal override void WriteElement([NotNull] string name, [NotNull] XmlWriter writer, [NotNull] Type defaultType, [CanBeNull] T value, bool byValue,
                [NotNull] ISerializationContext context, [NotNull] SerializationMetadata metadata)
            {
                WriteElement(name, writer, value, byValue, context, metadata);
            }

            internal override T ReadElement([NotNull] XmlReader reader, [NotNull] Type defaultType, bool byValue,
                [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata)
            {
                return ReadElement(reader, byValue, context, metadata);
            }
        }

        private sealed class SerializerWrapperForCanBeNullNonSealedType : SerializerWrapper<T>
        {
            [NotNull]
            private readonly Lazy<ISerializer<T>> serializer =
                new Lazy<ISerializer<T>>(SerializersManager.GetSerializer<T>);

            private readonly bool isTypeGenericAndInterface;
            [CanBeNull]
            private readonly Type[] genericArguments;

            internal SerializerWrapperForCanBeNullNonSealedType()
            {
                var type = typeof(T);
                isTypeGenericAndInterface = type.IsInterface && type.IsGenericType;
                if (isTypeGenericAndInterface)
                    genericArguments = type.GetGenericArguments();
            }

            internal override T DeepClone(T value, bool byValue, [NotNull] IDeserializationContext context)
            {
                // ReSharper disable CompareNonConstrainedGenericWithNull
                if (value == null)
                    // ReSharper restore CompareNonConstrainedGenericWithNull
                    return default(T);

                var typeOfValue = value.GetType();
                return typeOfValue == typeof(T)
                    ? serializer.Value.DeepClone(value, byValue, context)
                    : (T)SerializersManager.GetSerializer(typeOfValue).DeepClone(value, byValue, context);
            }

            internal override void WriteElement([NotNull] string name, [NotNull] XmlWriter writer, [CanBeNull] T value, bool byValue,
                [NotNull] ISerializationContext context, [NotNull] SerializationMetadata metadata)
            {
                WriteElement(name, writer, typeof(T), value, byValue, context, metadata);
            }

            internal override void WriteElement([NotNull] string name, [NotNull] XmlWriter writer, [NotNull] Type defaultType, [CanBeNull] T value, bool byValue,
                [NotNull] ISerializationContext context, [NotNull] SerializationMetadata metadata)
            {
                Debug.Assert(name != null);
                Debug.Assert(writer != null);
                Debug.Assert(defaultType != null);
                Debug.Assert(context != null);


                // ReSharper disable CompareNonConstrainedGenericWithNull
                if (value == null)
                // ReSharper restore CompareNonConstrainedGenericWithNull
                {
                    writer.WriteStartElement(name);
                    Serializer.WriteNullValue(writer);
                    writer.WriteEndElement();
                    return;
                }

                var typeOfValue = value.GetType();
                var serializerType = typeof(T);
                if (typeOfValue == serializerType)
                    serializer.Value.WriteElement(name, writer, serializerType, value, byValue, context, metadata);
                else
                    SerializersManager.GetSerializer(typeOfValue).WriteObjectToElement(name, writer, typeOfValue == defaultType ? defaultType : serializerType, value, byValue, context, metadata);
            }

            internal override T ReadElement([NotNull] XmlReader reader, bool byValue, [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata)
            {
                return ReadElement(reader, typeof(T), byValue, context, metadata);
            }

            internal override T ReadElement([NotNull] XmlReader reader, [NotNull] Type defaultType, bool byValue,
                [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata)
            {
                Debug.Assert(reader != null);
                Debug.Assert(defaultType != null);
                Debug.Assert(context != null);
                Debug.Assert(typeof(T).IsAssignableFrom(defaultType));

                if (Serializer.IsNullValue(reader))
                    return default(T);

                var typeName = Serializer.ReadTypeAttribute(reader);
                if (typeName == null)
                {
                    return typeof(T) == defaultType
                               ? serializer.Value.ReadElementContent(reader, byValue, context, metadata)
                               : (T)SerializersManager.GetSerializer(defaultType).ReadObjectContentFromElement(reader, byValue, context, metadata);
                }

                var actualType = EntitiesRegistryBase.GetType(typeName);
                if (actualType.IsGenericTypeDefinition && isTypeGenericAndInterface)
                {
                    Debug.Assert(genericArguments != null);
                    actualType = actualType.MakeGenericType(genericArguments);
                }
                else if (!typeof(T).IsAssignableFrom(actualType))
                {
                    throw new SerializerException("Type " + actualType + " is not a subtype of " + typeof(T));
                }

                return (T)SerializersManager.GetSerializer(actualType).ReadObjectContentFromElement(reader, byValue, context, metadata);
            }

            internal override string ToDebugString(T value, int depth)
            {
                // ReSharper disable CompareNonConstrainedGenericWithNull
                if (value == null)
                    return "null";
                // ReSharper restore CompareNonConstrainedGenericWithNull

                var typeOfValue = value.GetType();
                return typeOfValue == typeof(T)
                    ? serializer.Value.ToDebugString(value, depth)
                    : SerializersManager.GetSerializer(typeOfValue).ObjectToDebugString(value, depth);
            }
        }
        #endregion

        #region Factory
        [NotNull]
        private static readonly Lazy<SerializerWrapper<T>> LazyInstance = new Lazy<SerializerWrapper<T>>(Create);

        [NotNull]
        internal static SerializerWrapper<T> Instance
        {
            get { return LazyInstance.Value; }
        }

        private static SerializerWrapper<T> Create()
        {
            var type = typeof(T);
            var sealedType = type.IsSealed;

            if (sealedType)
                return new SerializerWrapperForSealedType();

            return new SerializerWrapperForCanBeNullNonSealedType();
        }
        #endregion

        #region Methods
        [NotNull]
        [Pure]
        internal abstract string ToDebugString(T value, int depth);

        internal abstract void WriteElement([NotNull] string name, [NotNull] XmlWriter writer, [CanBeNull] T value, bool byValue,
            [NotNull] ISerializationContext context, [NotNull] SerializationMetadata metadata);
        internal abstract void WriteElement([NotNull] string name, [NotNull] XmlWriter writer, [NotNull] Type defaultType, [CanBeNull] T value, bool byValue,
            [NotNull] ISerializationContext context, [NotNull] SerializationMetadata metadata);
        [CanBeNull]
        internal abstract T ReadElement([NotNull] XmlReader reader, bool byValue, [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata);
        [CanBeNull]
        internal abstract T ReadElement([NotNull] XmlReader reader, [NotNull] Type defaultType, bool byValue,
            [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata);

        internal abstract T DeepClone(T value, bool byValue, [NotNull] IDeserializationContext context);
        #endregion
    }
}