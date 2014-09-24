using System;

using JetBrains.Annotations;

namespace Resto.Framework.Data
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    public sealed class DefaultTypeAttribute : Attribute
    {
        private readonly Type defaultType;

        public DefaultTypeAttribute([NotNull] Type defaultType)
        {
            if (defaultType == null)
                throw new ArgumentNullException("defaultType");

            this.defaultType = defaultType;
        }

        [NotNull]
        public Type DefaultType
        {
            get { return defaultType; }
        }
    }

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    public sealed class DefaultCollectionItemTypeAttribute : Attribute
    {
        private readonly Type defaultItemType;

        public DefaultCollectionItemTypeAttribute([NotNull] Type defaultItemType)
        {
            if (defaultItemType == null)
                throw new ArgumentNullException("defaultItemType");

            this.defaultItemType = defaultItemType;
        }

        [NotNull]
        public Type DefaultCollectionItemType
        {
            get { return defaultItemType; }
        }
    }

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    public sealed class DontSerializeIfDefaultValueAttribute : Attribute
    {}

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    public sealed class TransientAttribute : Attribute
    {}

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class EnumClassAttribute : Attribute
    {}

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    [BaseTypeRequired(typeof(Entity))]
    public sealed class RootEntityAttribute : Attribute
    {}

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    public sealed class HasDefaultValueAttribute : Attribute
    {}

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface | AttributeTargets.Enum, AllowMultiple = false)]
    public sealed class DataClassAttribute : Attribute
    {
        private readonly string name;

        public DataClassAttribute([NotNull] string name)
        {
            this.name = name;
        }

        [NotNull]
        public string Name
        {
            get { return name; }
        }
    }
}