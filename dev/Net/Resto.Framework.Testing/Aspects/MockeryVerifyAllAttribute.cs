using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.Framework.Testing.Aspects
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    public sealed class MockeryVerifyAllAttribute : Attribute
    {
    }
}
