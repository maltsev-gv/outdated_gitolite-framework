namespace Resto.Framework.Xml
{
    public class BooleanConverter : AtomConverter
    {
        private static readonly object TrueValue = true;
        private static readonly object FalseValue = false;

        public override object Parse(string text)
        {
            return bool.Parse(text) ? TrueValue : FalseValue;
        }

        public override string ObjectToString(object value, int depth)
        {
            return Format(value);
        }

        public override string Format(object value)
        {
            if (value == null)
                return null;
            return (bool)value ? "true" : "false";
        }
    }
}