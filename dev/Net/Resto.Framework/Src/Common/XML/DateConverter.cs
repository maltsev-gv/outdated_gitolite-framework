using System;

namespace Resto.Framework.Xml
{
    public class DateConverter : AtomConverter
    {
        private readonly LongConverter longConverter = new LongConverter();
        private const long SHIFT = 621355968000000000;

        public override object Parse(string text)
        {
            long ms = (long)longConverter.Parse(text);
            long ticks = (ms * TimeSpan.TicksPerMillisecond) + SHIFT;
            return new DateTime(ticks, DateTimeKind.Utc).ToLocalTime();
        }

        public override string Format(object value)
        {
            long ticks = ((DateTime)value).ToUniversalTime().Ticks;
            long ms = (ticks - SHIFT) / TimeSpan.TicksPerMillisecond;
            return longConverter.Format(ms);
        }


        public override string ObjectToString(object value, int depth)
        {
            return value.ToString();
        }
    }


}