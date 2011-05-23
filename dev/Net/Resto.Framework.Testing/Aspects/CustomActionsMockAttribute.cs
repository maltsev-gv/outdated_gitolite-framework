using System;
using Moq;

namespace Resto.Framework.Testing.Aspects
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    public abstract class CustomActionsMockAttribute : Attribute
    {
        protected internal abstract void BeforeSetup(MockFactory mockery);
        protected internal abstract void AfterTeardown(MockFactory mockery);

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
