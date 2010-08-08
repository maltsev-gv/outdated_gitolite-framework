using System;

namespace Resto.Framework.Testing.Aspects
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    public abstract class CustomActionsMockAttribute : Attribute
    {
        protected internal abstract void BeforeSetup();
        protected internal abstract void AfterTeardown();

        public sealed override bool Equals(object obj)
        {
            return obj != null && obj.GetType().Equals(GetType());
        }

        public sealed override int GetHashCode()
        {
            return GetType().GetHashCode();
        }
    }
}
