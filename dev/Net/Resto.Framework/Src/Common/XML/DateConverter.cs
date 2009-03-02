using System;
using System.Globalization;

namespace Resto.Framework.Xml
{
    public class DateConverter : AtomConverter
    {
        private readonly DateTimeFormatInfo writeFormatInfo;
        private readonly DateTimeFormatInfo readFormatInfo;

        public DateConverter()
        {
            writeFormatInfo = new DateTimeFormatInfo();
            writeFormatInfo.FullDateTimePattern = "yyyy-MM-dd'T'HH:mm:ss.fffzzz";
            readFormatInfo = new DateTimeFormatInfo();
            readFormatInfo.FullDateTimePattern = "yyyy-MM-dd'T'HH:mm:ss.fff";
        }

        public override object Parse(string text)
        {
            //отрезаем временную зону
            text = text.Substring(0, text.Length - 6);
            return DateTime.Parse(text, readFormatInfo, DateTimeStyles.AssumeLocal);
        }

        public override string Format(object value)
        {
            DateTime dateTime = (DateTime)value;
            return dateTime.ToString("F", writeFormatInfo);
        }

        public override string ObjectToString(object value, int depth)
        {
            return value.ToString();
        }
    }
}