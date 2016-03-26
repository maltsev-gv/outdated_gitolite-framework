namespace Resto.Framework.WpfCommon.Converters
{
    public static class ValueConvertersExtensions
    {
        private static readonly object TrueValue = true;
        private static readonly object FalseValue = false;

        public static object ToBoxedBool(this bool value)
        {
            return value ? TrueValue : FalseValue;
        }
    }
}
