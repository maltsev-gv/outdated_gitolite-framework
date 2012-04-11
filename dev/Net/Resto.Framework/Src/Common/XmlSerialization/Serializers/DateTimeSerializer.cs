using System;
using System.Diagnostics;
using System.Globalization;
using JetBrains.Annotations;

namespace Resto.Framework.Common.XmlSerialization.Serializers
{
    public sealed class DateTimeSerializer : BasePrimitiveValueTypeSerializer<DateTime>
    {
        private static readonly DateTimeFormatInfo WriteFormatInfo = new DateTimeFormatInfo { FullDateTimePattern = "yyyy-MM-dd'T'HH:mm:ss.fffzzz" };
        private static readonly DateTimeFormatInfo ReadFormatInfo = new DateTimeFormatInfo { FullDateTimePattern = "yyyy-MM-dd'T'HH:mm:ss.fff" };

        [NotNull]
        [Pure]
        protected override string ToStringCore(DateTime value, bool forDebug)
        {
            return forDebug ? value.ToString() : value.ToString("F", WriteFormatInfo);
        }

        [Pure]
        protected override DateTime DeserializeFromString([NotNull] string text)
        {
            Debug.Assert(text != null);

            //отрезаем временную зону
            text = text.Substring(0, text.Length - 6);
            return DateTime.Parse(text, ReadFormatInfo, DateTimeStyles.AssumeLocal);
        }
    }
}