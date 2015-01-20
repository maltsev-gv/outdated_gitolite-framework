using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;

using JetBrains.Annotations;
using Resto.Framework.Common.XmlSerialization.Serializers;
using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization
{
    public static class SerializersManager
    {
        [NotNull]
        private static readonly object gate = new object();
        [NotNull]
        private static readonly Dictionary<Type, ISerializer> serializers = new Dictionary<Type, ISerializer>();
        [NotNull]
        private static readonly HashSet<Type> rootEntityTypes = new HashSet<Type>();

        static SerializersManager()
        {
            AddSerializer(new BooleanSerializer());
            AddSerializer(new ByteSerializer());
            AddSerializer(new DateTimeSerializer());
            AddSerializer(new DecimalSerializer());
            AddSerializer(new DoubleSerializer());
            AddSerializer(new FloatSerializer());
            AddSerializer(new GuidSerializer());
            AddSerializer(new IntSerializer());
            AddSerializer(new LongSerializer());
            AddSerializer(new RMSColorSerializer());
            AddSerializer(new TimeSpanSerializer());

            serializers.Add(typeof(string), new StringSerializer());
            serializers.Add(typeof(XElement), new XElementSerializer());
            serializers.Add(typeof(Type), new TypeByNameSerializer());
            serializers.Add(typeof(FieldInfo), new FieldByNameSerializer());

            RegisterRootEntityType<PersistedEntity>();
        }

        private static void AddSerializer<T>(BasePrimitiveValueTypeSerializer<T> serializer) where T : struct
        {
            serializers.Add(typeof(T), serializer);
            serializers.Add(typeof(T?), new NullableValueTypeSerializer<T>(serializer));
        }

        public static void AddSerializer<T>([NotNull] ISerializer<T> serializer)
        {
            if (serializer == null)
                throw new ArgumentNullException("serializer");

            lock (gate)
            {
                serializers[typeof(T)] = serializer;
            }
        }

        public static void RegisterRootEntityType<TRootEntityBaseType>() where TRootEntityBaseType : Entity, IRootEntity
        {
            lock (gate)
            {
                rootEntityTypes.Add(typeof(TRootEntityBaseType));
            }
        }

        [NotNull]
        public static ISerializer<T> GetSerializer<T>()
        {
            return (ISerializer<T>)GetSerializer(typeof(T));
        }

        [NotNull]
        public static ISerializer GetSerializer([NotNull] Type type)
        {
            if (type == null)
                throw new ArgumentNullException("type");

            lock (gate)
            {
                ISerializer result;
                if (serializers.TryGetValue(type, out result))
                    return result;

                if (typeof(Type).IsAssignableFrom(type))
                    return serializers[typeof(Type)];

                if (typeof(FieldInfo).IsAssignableFrom(type))
                    return serializers[typeof(FieldInfo)];

                result = CreateSerializer(type);
                serializers[type] = result;
                return result;
            }
        }

        [NotNull]
        private static ISerializer CreateSerializer([NotNull] Type type)
        {
            Debug.Assert(type != null);
            if (type.Namespace == null)
                throw new RestoException(string.Format("Please, don't use classes without namespace. Type - {0}", type));
            if (type.IsPrimitive)
                throw new ArgumentOutOfRangeException("type", type, "Converters for primitive types should be created manually");


            if (type.IsEnum)
                return CreateGenericTypeSerializer(typeof(EnumSerializer<>), type);

            if (type.IsDefined(typeof(EnumClassAttribute), false))
                return CreateGenericTypeSerializer(typeof(EnumClassSerializer<>), type);

            if (typeof(IDictionary).IsAssignableFrom(type))
                return CreateDictionarySerializer(type);

            if (typeof(Entity).IsAssignableFrom(type))
            {
                if (typeof(IRootEntity).IsAssignableFrom(type))
                {
                    foreach (var rootEntityType in rootEntityTypes)
                    {
                        if (rootEntityType.IsAssignableFrom(type))
                            return CreateGenericTypeSerializer(typeof(RootEntitySerializer<,>), type, rootEntityType);
                    }

                    throw new ArgumentOutOfRangeException("type", type, "Unknown root entity type");
                }

                return CreateGenericTypeSerializer(typeof(ChildEntitySerializer<>), type);
            }

            if (type.IsArray)
                return (ISerializer)Activator.CreateInstance(typeof(ArraySerializer<>).MakeGenericType(type.GetElementType()));

            var isGenericType = type.IsGenericType;
            var genericArguments = type.GetGenericArguments();

            if (isGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                var valueSerializer = GetSerializer(genericArguments[0]);
                return (ISerializer)Activator.CreateInstance(typeof(NullableValueTypeSerializer<>).MakeGenericType(genericArguments[0]), valueSerializer);
            }

            if (isGenericType && type.GetGenericTypeDefinition() == typeof(ByValueList<>))
                return CreateGenericTypeSerializer(typeof(ByValueListSerializer<>), genericArguments[0]);

            if (isGenericType && type.GetGenericTypeDefinition() == typeof(Set<>))
                return CreateGenericTypeSerializer(typeof(SetSerializer<>), genericArguments[0]);

            if (isGenericType && type.GetGenericTypeDefinition() == typeof(ICollection<>))
                return CreateGenericTypeSerializer(typeof(GenericICollectionSerializer<>), genericArguments[0]);

            if (isGenericType && type.GetGenericTypeDefinition() == typeof(ImmutableSingleValueOptimizedList<>))
                return CreateGenericTypeSerializer(typeof(ImmutableSingleValueOptimizedListSerializer<>), genericArguments[0]);

            if (isGenericType && type.GetGenericTypeDefinition() == typeof(ReadOnlyCollection<>))
                return (ISerializer)Activator.CreateInstance(typeof(ReadOnlyCollectionSerializer<>).MakeGenericType(genericArguments));

            if (IsCollection(type))
                return CreateCollectionSerializer(type);

            if (isGenericType && type.GetGenericTypeDefinition() == typeof(ByValue<>))
                return CreateGenericTypeSerializer(typeof(ByValueSerializer<>), genericArguments[0]);

            if (!type.Namespace.StartsWith("System"))
            {
                if (type.IsValueType)
                    throw new ArgumentOutOfRangeException("type", type, "Serialization of custom value types not supported");

                return CreateGenericTypeSerializer(typeof(NonEntitySerializer<>), type);
            }

            throw new ArgumentException("Cannot create converter for " + type, "type");
        }

        private static ISerializer CreateDictionarySerializer([NotNull] Type type)
        {
            Debug.Assert(type != null);
            Debug.Assert(typeof(IDictionary).IsAssignableFrom(type));

            var genericType = type;
            while (!genericType.IsGenericType && genericType.BaseType != null)
                genericType = genericType.BaseType;

            if (!genericType.IsGenericType)
                throw new ArgumentException(string.Format("Dictionary must be generic. Actual type: {0}", type), "type");

            var genericArgs = genericType.GetGenericArguments();
            if (genericArgs.Length != 2)
                throw new ArgumentException(string.Format("Wrong number of type arguments in dictionary type {0}", type), "type");

            return CreateGenericTypeSerializer(typeof(DictionarySerializer<,,>), type, genericArgs[0], genericArgs[1]);
        }

        private static bool IsCollection([NotNull] Type type)
        {
            Debug.Assert(type != null);
            Debug.Assert(!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(ICollection<>));
            Debug.Assert(!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(ByValueList<>));
            Debug.Assert(!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(Set<>));
            Debug.Assert(!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(ImmutableSingleValueOptimizedListSerializer<>));

            return typeof(ICollection).IsAssignableFrom(type)
                || type.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICollection<>));
        }

        [NotNull]
        private static ISerializer CreateCollectionSerializer([NotNull] Type type)
        {
            Debug.Assert(type != null);
            Debug.Assert(!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(ICollection<>));
            Debug.Assert(!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(ByValueList<>));
            Debug.Assert(!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(Set<>));
            Debug.Assert(!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(ImmutableSingleValueOptimizedListSerializer<>));


            var genericType = type;
            while (!genericType.IsGenericType && genericType.BaseType != null)
                genericType = genericType.BaseType;

            if (!genericType.IsGenericType)
                throw new ArgumentException(string.Format("Collection must be generic. Actual type: {0}", type), "type");

            var genericArgs = genericType.GetGenericArguments();
            if (genericArgs.Length != 1)
                throw new ArgumentException(string.Format("Wrong number of type arguments in collection type {0}", type), "type");

            return CreateGenericTypeSerializer(typeof(ArbitraryGenericCollectionSerializer<,>), type, genericArgs[0]);
        }

        [NotNull]
        private static ISerializer CreateGenericTypeSerializer(Type serializerGenericType, params Type[] genericArguments)
        {
            Debug.Assert(serializerGenericType != null);
            Debug.Assert(serializerGenericType.IsGenericTypeDefinition);

            return (ISerializer)Activator.CreateInstance(serializerGenericType.MakeGenericType(genericArguments));
        }
    }
}