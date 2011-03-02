using System;
using JetBrains.Annotations;

namespace Resto.Framework.Data
{
    public class Transient : Attribute
    {
    }

    public class EnumClass : Attribute
    {
    }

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
    {
    }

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