using System;
using JetBrains.Annotations;

namespace Resto.Framework.Testing.Aspects
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false), MeansImplicitUse]
    public sealed class MockFieldAttribute : Attribute
    {
    }
}
