using System;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class BooleanConverter : AtomConverter
    {
        private static readonly object TrueValue = true;
        private static readonly object FalseValue = false;

        protected override object Parse(string text)
        {
            return bool.Parse(text) ? TrueValue : FalseValue;
        }

        protected override string Format(object value)
        {
            if (value == null)
                return null;

            return (bool)value ? "true" : "false";
        }
    }
}