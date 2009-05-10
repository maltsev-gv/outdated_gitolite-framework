using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.Framework.Testing
{
    [AttributeUsage(AttributeTargets.Method)]
    internal abstract class ExtendedTestMethodAttribute : Attribute
    {
    }
}
