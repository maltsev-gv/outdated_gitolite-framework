using System;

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

    public class NotNull : Attribute
    {
    }

    public class DataClass : Attribute
    {
        private readonly string name;

        public DataClass(string name)
        {
            this.name = name;
        }

        public string Name
        {
            get { return name; }
        }
    }


}