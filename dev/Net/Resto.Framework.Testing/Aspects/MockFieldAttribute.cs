using System;
using JetBrains.Annotations;

namespace Resto.Framework.Testing.Aspects
{
    [AttributeUsage(AttributeTargets.Field), MeansImplicitUse]
    public sealed class MockFieldAttribute : Attribute
    {}
}