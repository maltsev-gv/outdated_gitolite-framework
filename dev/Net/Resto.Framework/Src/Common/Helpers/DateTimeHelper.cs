using System;
using System.Globalization;

namespace Resto.Framework.Common.Helpers
{
    public static class DateTimeHelper
    {
        public static DateTime EndOfDay(this DateTime a)
        {
            return a.AddDays(1).AddMilliseconds(-1.0);
        }

        public static bool MonthEquals(this DateTime a, DateTime b)
        {
            return a.Month == b.Month && a.Year == b.Year;
        }

        public static DateTime RoundToMinutes(this DateTime a, bool down)
        {
            return down
                ? new DateTime(a.Year, a.Month, a.Day, a.Hour, a.Minute, 0)
                : new DateTime(a.Year, a.Month, a.Day, a.Hour, a.Minute, 0).AddMinutes(1);
        }

        public static DateTime? RoundToMinutes(this DateTime? dateTime, bool down)
        {
            return dateTime.HasValue ? (DateTime?)dateTime.Value.RoundToMinutes(down) : null;
        }

        public static DateTime NudgeDown(this DateTime a)
        {
            return a.AddMilliseconds(-1);
        }

        public static DateTime MonthBegin(this DateTime dt)
        {
            return new DateTime(dt.Year, dt.Month, 1);
        }

        public static DateTime MonthBegin(this DateTime dt, Calendar calendar)
        {
            return new DateTime(dt.Year, dt.Month, 1, calendar);
        }
    }
}