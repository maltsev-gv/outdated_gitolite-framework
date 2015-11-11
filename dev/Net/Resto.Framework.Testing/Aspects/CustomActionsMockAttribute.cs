using System;

namespace Resto.Framework.Testing.Aspects
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public abstract class CustomActionsMockAttribute : TestActionAttribute
    {}
}