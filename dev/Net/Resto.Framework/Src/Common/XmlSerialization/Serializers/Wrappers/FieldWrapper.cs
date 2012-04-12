using System;
using System.Diagnostics;
using System.Reflection;
using System.Xml;
using JetBrains.Annotations;
using Resto.Framework.Common.XmlSerialization.DeserializationContexts;
using Resto.Framework.Common.XmlSerialization.SerializationContexts;
using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization.Serializers.Wrappers
{
    internal abstract class FieldWrapper<T>
    {
        #region Inner Types
        private abstract class BaseGenericFieldWrapper<TField> : FieldWrapper<T>
        {
            [NotNull]
            protected readonly Func<T, TField> GetValue;
            [NotNull]
            protected readonly Action<T, TField> SetValue;

            [NotNull]
            protected SerializerWrapper<TField> Serializer
            {
                get { return SerializerWrapper<TField>.Instance; }
            }

            protected BaseGenericFieldWrapper([NotNull] FieldInfo fieldInfo)
                : base(fieldInfo)
            {
                GetValue = ExpressionHelper.GetFieldGetter<T, TField>(fieldInfo);
                SetValue = ExpressionHelper.GetFieldSetter<T, TField>(fieldInfo);
            }

            internal sealed override void ShallowCopy([NotNull] T from, [NotNull] T to)
            {
                Debug.Assert(from != null);
                Debug.Assert(to != null);

                SetValue(to, GetValue(from));
            }

            internal sealed override void DeepCopy([NotNull] T @from, [NotNull] T to, [NotNull] IDeserializationContext context)
            {
                Debug.Assert(from != null);
                Debug.Assert(to != null);
                Debug.Assert(context != null);

                SetValue(to, Serializer.DeepClone(GetValue(from), false, context));
            }
        }

        private sealed class FieldWrapperForNotNullSealedTypeField<TField> : BaseGenericFieldWrapper<TField>
        {
            public FieldWrapperForNotNullSealedTypeField([NotNull] FieldInfo fieldInfo)
                : base(fieldInfo)
            {
                // ReSharper disable CompareNonConstrainedGenericWithNull
                Debug.Assert(default(TField) != null);
                // ReSharper restore CompareNonConstrainedGenericWithNull
                Debug.Assert(fieldInfo.FieldType.IsSealed);
            }

            internal override void SerializeField([NotNull] T obj, [NotNull] XmlWriter writer, [NotNull] ISerializationContext context)
            {
                Debug.Assert(obj != null);
                Debug.Assert(writer != null);
                Debug.Assert(context != null);

                Serializer.WriteElement(Name, writer, GetValue(obj), false, context);
            }

            internal override void DeserializeField([NotNull] T obj, [NotNull] XmlReader reader, [NotNull] IDeserializationContext context)
            {
                Debug.Assert(obj != null);
                Debug.Assert(reader != null);
                Debug.Assert(context != null);

                var value = Serializer.ReadElement(reader, false, context);
                SetValue(obj, value);
            }

            internal override string GetFieldValueDebugString([NotNull] T obj, int depth)
            {
                Debug.Assert(obj != null);

                return Serializer.ToDebugString(GetValue(obj), depth);
            }
        }

        private sealed class FieldWrapperForCanBeNullField<TField> : BaseGenericFieldWrapper<TField>
        {
            private readonly bool withHasDefaultValueAttribute;
            private readonly bool withNotNullAttribute;

            public FieldWrapperForCanBeNullField([NotNull] FieldInfo fieldInfo)
                : base(fieldInfo)
            {
                // ReSharper disable CompareNonConstrainedGenericWithNull
                Debug.Assert(default(TField) == null);
                // ReSharper restore CompareNonConstrainedGenericWithNull

                withHasDefaultValueAttribute = fieldInfo.IsDefined(typeof(HasDefaultValue), true);
                withNotNullAttribute = fieldInfo.IsDefined(typeof(NotNullAttribute), true);
            }

            internal override void SerializeField([NotNull] T obj, [NotNull] XmlWriter writer, [NotNull] ISerializationContext context)
            {
                Debug.Assert(obj != null);
                Debug.Assert(writer != null);
                Debug.Assert(context != null);

                var value = GetValue(obj);
                if (value == null)
                    return;

                Serializer.WriteElement(Name, writer, value, false, context);
            }

            internal override void DeserializeField([NotNull] T obj, [NotNull] XmlReader reader, [NotNull] IDeserializationContext context)
            {
                Debug.Assert(obj != null);
                Debug.Assert(reader != null);
                Debug.Assert(context != null);

                var value = Serializer.ReadElement(reader, false, context);

                // ReSharper disable CompareNonConstrainedGenericWithNull
                if (value == null)
                // ReSharper restore CompareNonConstrainedGenericWithNull
                {
                    if (!withNotNullAttribute)
                    {
                        SetValue(obj, default(TField));
                    }
                    else if (!withHasDefaultValueAttribute)
                    {
                        //Should be exception here, but current DB has some incorrect data
                        XmlSerialization.Serializer.LogWrapper.Log.WarnFormat("Null value in not-null field '{0}' in type '{1}'", Name, typeof(T));
                    }
                }
                else
                {
                    SetValue(obj, value);
                }
            }

            internal override string GetFieldValueDebugString([NotNull] T obj, int depth)
            {
                Debug.Assert(obj != null);

                var value = GetValue(obj);
                // ReSharper disable CompareNonConstrainedGenericWithNull
                if (value == null)
                    // ReSharper restore CompareNonConstrainedGenericWithNull
                    return "null";

                var entity = value as Entity;
                return entity != null ? GuidGenerator.FormatGuid(entity.Id) : Serializer.ToDebugString(value, depth);
            }
        }
        #endregion

        #region Factory
        [NotNull]
        internal static FieldWrapper<T> CreateFieldWrapper([NotNull] FieldInfo fieldInfo)
        {
            Debug.Assert(fieldInfo != null);

            var fieldType = fieldInfo.FieldType;
            var sealedType = fieldType.IsSealed;
            var notNullType = IsNotNull(fieldType);

            Type fieldWrapperType;
            if (notNullType)
            {
                // Все типы, для которых недопустимо значение null, являются sealed-типами.
                // Типы System.Enum и System.ValueType в рассчёт не берём.
                Debug.Assert(sealedType);
                fieldWrapperType = typeof(FieldWrapperForNotNullSealedTypeField<>);
            }
            else
            {
                fieldWrapperType = typeof(FieldWrapperForCanBeNullField<>);
            }

            return (FieldWrapper<T>)Activator.CreateInstance(fieldWrapperType.MakeGenericType(typeof(T), fieldType), fieldInfo);
        }

        private static bool IsNotNull([NotNull] Type type)
        {
            // Суть проверки — default(T) != null
            if (type == null)
                throw new ArgumentNullException("type");


            if (!type.IsValueType)
                return false; // ref-type
            if (Nullable.GetUnderlyingType(type) != null)
                return false; // Nullable<T>
            return true; // value-type
        }
        #endregion

        #region Fields
        [NotNull]
        private readonly string name;
        #endregion

        #region Ctor
        private FieldWrapper([NotNull] FieldInfo fieldInfo)
        {
            Debug.Assert(fieldInfo != null);

            name = fieldInfo.Name;
        }
        #endregion

        #region Props
        [NotNull]
        internal string Name
        {
            get { return name; }
        }
        #endregion

        #region Methods
        internal abstract void SerializeField([NotNull] T obj, [NotNull] XmlWriter writer, [NotNull] ISerializationContext context);
        internal abstract void DeserializeField([NotNull] T obj, [NotNull] XmlReader reader, [NotNull] IDeserializationContext context);
        internal abstract void ShallowCopy([NotNull] T from, [NotNull] T to);
        internal abstract void DeepCopy([NotNull] T @from, [NotNull] T to, [NotNull] IDeserializationContext context);

        [NotNull]
        [Pure]
        internal abstract string GetFieldValueDebugString([NotNull] T obj, int depth);
        #endregion
    }
}