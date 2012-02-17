using System;
using System.Linq;
using NUnit.Framework;

namespace Resto.Framework.Testing
{
    /// <summary>
    /// EnumValuesAttribute is used to provide enum values for an individual parameter of a test. 
    /// </summary>
    /// <remarks>http://dotnetgeek.tumblr.com/post/2893620033/exploiting-nunit-attributes-valuesattribute</remarks>
    public sealed class EnumValuesAttribute : ValuesAttribute
    {
        public EnumValuesAttribute(Type enumType)
        {
            if (enumType.IsEnum == false)
                throw new ArgumentException(string.Format("{0} must be an enum type", enumType.Name));

            data = Enum.GetValues(enumType).Cast<object>().ToArray();
        }
    }
}
