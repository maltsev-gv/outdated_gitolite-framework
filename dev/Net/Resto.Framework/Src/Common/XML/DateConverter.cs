using System;
using System.Globalization;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class DateConverter : AtomConverter
    {
        private static readonly DateTimeFormatInfo writeFormatInfo = new DateTimeFormatInfo { FullDateTimePattern = "yyyy-MM-dd'T'HH:mm:ss.fffzzz" };
        private static readonly DateTimeFormatInfo readFormatInfo = new DateTimeFormatInfo { FullDateTimePattern = "yyyy-MM-dd'T'HH:mm:ss.fff" };

        protected override object Parse(string text)
        {
            //отрезаем временную зону
            text = text.Substring(0, text.Length - 6);
            return DateTime.Parse(text, readFormatInfo, DateTimeStyles.AssumeLocal);
        }

        protected override string Format(object value)
        {
            var dateTime = (DateTime)value;
            return dateTime.ToString("F", writeFormatInfo);
        }

        public override string ObjectToString(object value, int depth)
        {
            return value.ToString();
        }
    }
}