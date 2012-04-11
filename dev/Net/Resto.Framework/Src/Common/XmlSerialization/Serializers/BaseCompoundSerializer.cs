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
    public abstract class BaseCompoundSerializer<T> : BaseReferenceTypeSerializer<T>, IShallowCopySerializer where T : class
    {
        #region Fields
        [NotNull]
        protected readonly Func<T> CreateInstance;

        [NotNull]
        private readonly FieldWrapper<T>[] fieldWrappers;
        [NotNull]
        private readonly Dictionary<string, FieldWrapper<T>> fieldWrappersByName;
        #endregion

        #region Ctor
        protected BaseCompoundSerializer()
        {
            var type = typeof(T);

            var ctorInfo = type.GetConstructor(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, new ParameterModifier[0]);
            if (ctorInfo == null)
                throw new SerializerException(string.Format("Type {0} doesn't contains ctor without parameters", type));

            CreateInstance = ExpressionHelper.GetParameterlessCtorCall<T>(ctorInfo);

            HashSet<FieldInfo> ignoredFields;
            if (!TypesWithIgnoredFields.TryGetValue(type, out ignoredFields))
                ignoredFields = new HashSet<FieldInfo>();

            fieldWrappers = EnumerateFields(type)
                .Where(field => !ignoredFields.Contains(field))
                .Select(field => FieldWrapper<T>.CreateFieldWrapper(field))
                .ToArray();

            fieldWrappersByName = fieldWrappers.ToDictionary(fieldWrapper => fieldWrapper.Name);
        }

        private static IEnumerable<FieldInfo> EnumerateFields([NotNull] Type type)
        {
            Debug.Assert(type != null);

            return EnumerableEx
                .Generate(type, t => t != typeof(object), t => t.BaseType, t => t.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                .SelectMany(fields => fields)
                .Where(field => !field.FieldType.IsSubclassOf(typeof(Delegate)) &&
                                !field.IsDefined(typeof(Transient), false));
        }
        #endregion

        #region Methods
        protected void WriteFields([NotNull] XmlWriter writer, [NotNull] T value, [NotNull] ISerializationContext context)
        {
            if (writer == null)
                throw new ArgumentNullException("writer");
            if (value == null)
                throw new ArgumentNullException("value");
            if (context == null)
                throw new ArgumentNullException("context");


            // ReSharper disable ForCanBeConvertedToForeach
            for (var i = 0; i < fieldWrappers.Length; i++)
            // ReSharper restore ForCanBeConvertedToForeach
            {
                fieldWrappers[i].SerializeField(value, writer, context);
            }
        }

        protected void ReadFields([NotNull] XmlReader reader, [NotNull] T value, [NotNull] IDeserializationContext context)
        {
            if (reader == null)
                throw new ArgumentNullException("reader");
            if (value == null)
                throw new ArgumentNullException("value");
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

        public sealed override string ToDebugString([NotNull] T value, int depth)
        {
            if (value == null)
                throw new ArgumentNullException("value");

            if (depth == 0)
            {
                var entity = value as Entity;
                if (entity != null)
                    return GuidGenerator.FormatGuid((entity).Id);

                return value.GetType().Name + "@" + value.GetHashCode();
            }

            var result = fieldWrappers
                .Select(fieldWrapper => fieldWrapper.Name + ": " + fieldWrapper.GetFieldValueDebugString(value, depth - 1))
                .Join(", ");

            return "{" + result + "}";
        }

        protected void DeepCopyFields([NotNull] T from, [NotNull] T to, [NotNull] IDeserializationContext context)
        {
            if (from == null)
                throw new ArgumentNullException("from");
            if (to == null)
                throw new ArgumentNullException("to");
            if (context == null)
                throw new ArgumentNullException("context");


            // ReSharper disable ForCanBeConvertedToForeach
            for (var i = 0; i < fieldWrappers.Length; i++)
            // ReSharper restore ForCanBeConvertedToForeach
            {
                fieldWrappers[i].DeepCopy(from, to, context);
            }
        }

        void IShallowCopySerializer.ShallowCopy([NotNull] object from, [NotNull] object to)
        {
            if (from == null)
                throw new ArgumentNullException("from");
            if (to == null)
                throw new ArgumentNullException("to");

            var type = typeof(T);
            if (from.GetType() != type)
                throw new SerializerException("Invalid object type: " + from.GetType() + ". Expected: " + type);
            if (!(to is T))
                throw new SerializerException(string.Format("Invalid object type: {0}. Expected: {1} or it inheritor.", to.GetType(), type));

            var source = (T)from;
            var target = (T)to;

            // ReSharper disable ForCanBeConvertedToForeach
            for (var i = 0; i < fieldWrappers.Length; i++)
            // ReSharper restore ForCanBeConvertedToForeach
            {
                fieldWrappers[i].ShallowCopy(source, target);
            }
        }
        #endregion
    }
}