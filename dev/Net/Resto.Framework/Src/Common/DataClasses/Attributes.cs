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

    public class Transient : Attribute
    {}

    public class EnumClass : Attribute
    {}

    public class RootEntity : Attribute
    {
        private readonly bool cached;

        public RootEntity()
        {
            cached = true;
        }

        public RootEntity(bool cached)
        {
            this.cached = cached;
        }

        public bool Cached
        {
            get { return cached; }
        }
    }

    public class HasDefaultValue : Attribute
    {}

    public class DataClassAttribute : Attribute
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