using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Xml;
using JetBrains.Annotations;
using Resto.Framework.Common.XmlSerialization.DeserializationContexts;
using Resto.Framework.Common.XmlSerialization.SerializationContexts;
using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization.Serializers.Wrappers
{
    internal static class DefaultValueChecker
    {
        private static readonly Dictionary<Type, Delegate> TypeToDefaultValueChecker;

        static DefaultValueChecker()
        {
            TypeToDefaultValueChecker = new Dictionary<Type, Delegate>(7)
                                            {
                                                { typeof(bool), (Func<bool, bool>)(value => value == default(bool)) },
                                                { typeof(DateTime), (Func<DateTime, bool>)(value => value == default(DateTime)) },
                                                { typeof(decimal), (Func<decimal, bool>)(value => value == default(decimal)) },
                                                { typeof(Guid), (Func<Guid, bool>)(value => value == default(Guid)) },
                                                { typeof(int), (Func<int, bool>)(value => value == default(int)) },
                                                { typeof(TimeSpan), (Func<TimeSpan, bool>)(value => value == default(TimeSpan)) },
                                                // ReSharper disable CompareOfFloatsByEqualityOperator
                                                { typeof(double), (Func<double, bool>)(value => value == default(double)) }
                                                // ReSharper restore CompareOfFloatsByEqualityOperator
                                            };
        }

        [CanBeNull]
        internal static Func<T, bool> GetIsDefaultValueChecker<T>()
        {
            var type = typeof(T);

            Delegate checker;
            if (TypeToDefaultValueChecker.TryGetValue(type, out checker))
                return (Func<T, bool>)checker;

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ImmutableSingleValueOptimizedList<>))
            {
                var isEmptyMethod = typeof(DefaultValueChecker).GetMethod("IsEmpty", BindingFlags.NonPublic | BindingFlags.Static);
                return (Func<T, bool>)Delegate.CreateDelegate(typeof(Func<T, bool>), isEmptyMethod.MakeGenericMethod(type.GetGenericArguments()));
            }

            return null;
        }

        [UsedImplicitly]
        private static bool IsEmpty<TItem>(ImmutableSingleValueOptimizedList<TItem> list) where TItem : class
        {
            return list.Count == 0;
        }
    }

    internal abstract class FieldWrapper<T>
    {
        #region Inner Types
        private abstract class BaseGenericFieldWrapper<TField> : FieldWrapper<T>
        {
            [NotNull]
            protected readonly Func<T, TField> GetValue;
            [NotNull]
            protected readonly Action<T, TField> SetValue;

            protected readonly SerializationMetadata SerializationMetadata;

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


                var defaultCollectionItemTypeAttribute = fieldInfo
                    .GetCustomAttributes(typeof(DefaultCollectionItemTypeAttribute), false)
                    .Cast<DefaultCollectionItemTypeAttribute>()
                    .FirstOrDefault();

                SerializationMetadata = defaultCollectionItemTypeAttribute != null
                    ? new SerializationMetadata(defaultCollectionItemTypeAttribute.DefaultCollectionItemType)
                    : SerializationMetadata.Empty;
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
            [CanBeNull]
            private readonly Func<TField, bool> isDefaultValue;

            public FieldWrapperForNotNullSealedTypeField([NotNull] FieldInfo fieldInfo)
                : base(fieldInfo)
            {
                // ReSharper disable CompareNonConstrainedGenericWithNull
                Debug.Assert(default(TField) != null);
                // ReSharper restore CompareNonConstrainedGenericWithNull
                Debug.Assert(fieldInfo.FieldType.IsSealed);

                if (fieldInfo.IsDefined(typeof(DontSerializeIfDefaultValueAttribute), false))
                    isDefaultValue = DefaultValueChecker.GetIsDefaultValueChecker<TField>();
            }

            internal override void SerializeField([NotNull] T obj, [NotNull] XmlWriter writer, [NotNull] ISerializationContext context)
            {
                Debug.Assert(obj != null);
                Debug.Assert(writer != null);
                Debug.Assert(context != null);

                var value = GetValue(obj);

                if (isDefaultValue != null && isDefaultValue(value))
                    return;

                Serializer.WriteElement(Name, writer, value, false, context, SerializationMetadata);
            }

            internal override void DeserializeField([NotNull] T obj, [NotNull] XmlReader reader, [NotNull] IDeserializationContext context)
            {
                Debug.Assert(obj != null);
                Debug.Assert(reader != null);
                Debug.Assert(context != null);

                var value = Serializer.ReadElement(reader, false, context, SerializationMetadata);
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
            private readonly bool dontSerializeNullValue;

            [NotNull]
            private readonly Type defaultType;

            public FieldWrapperForCanBeNullField([NotNull] FieldInfo fieldInfo)
                : base(fieldInfo)
            {
                // ReSharper disable CompareNonConstrainedGenericWithNull
                Debug.Assert(default(TField) == null);
                // ReSharper restore CompareNonConstrainedGenericWithNull

                withHasDefaultValueAttribute = fieldInfo.IsDefined(typeof(HasDefaultValueAttribute), false);
                withNotNullAttribute = fieldInfo.IsDefined(typeof(NotNullAttribute), false);
                dontSerializeNullValue = fieldInfo.IsDefined(typeof(DontSerializeIfDefaultValueAttribute), false);

                var defaultTypeAttribute = fieldInfo
                    .GetCustomAttributes(typeof(DefaultTypeAttribute), false)
                    .Cast<DefaultTypeAttribute>()
                    .FirstOrDefault();

                if (defaultTypeAttribute == null)
                {
                    defaultType = typeof(TField);
                }
                else
                {
                    if (!typeof(TField).IsAssignableFrom(defaultTypeAttribute.DefaultType))
                        throw new ArgumentException(string.Format("Type of fieldInfo ('{0}') is not assignable from default type ('{1}')", typeof(TField), defaultTypeAttribute.DefaultType), "fieldInfo");

                    defaultType = defaultTypeAttribute.DefaultType;
                }
            }

            internal override void SerializeField([NotNull] T obj, [NotNull] XmlWriter writer, [NotNull] ISerializationContext context)
            {
                Debug.Assert(obj != null);
                Debug.Assert(writer != null);
                Debug.Assert(context != null);

                var value = GetValue(obj);
                if (value == null && dontSerializeNullValue)
                    return;

                Serializer.WriteElement(Name, writer, defaultType, value, false, context, SerializationMetadata);
            }

            internal override void DeserializeField([NotNull] T obj, [NotNull] XmlReader reader, [NotNull] IDeserializationContext context)
            {
                Debug.Assert(obj != null);
                Debug.Assert(reader != null);
                Debug.Assert(context != null);

                var value = Serializer.ReadElement(reader, defaultType, false, context, SerializationMetadata);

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