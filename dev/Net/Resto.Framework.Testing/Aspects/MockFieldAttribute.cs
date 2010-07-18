using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.Framework.Testing.Aspects
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public sealed class MockFieldAttribute : Attribute
    {
    }
}
