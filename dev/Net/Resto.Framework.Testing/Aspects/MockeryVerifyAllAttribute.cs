using System;

namespace Resto.Framework.Testing.Aspects
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    public sealed class MockeryVerifyAllAttribute : Attribute
    {
    }
}
