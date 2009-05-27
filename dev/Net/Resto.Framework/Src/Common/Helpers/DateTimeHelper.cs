using System;

namespace Resto.Framework.Common
{
    public static class DateTimeHelper
    {
        public static DateTime EndOfDay(this DateTime self)
        {
            return self.AddDays(1).AddMilliseconds(-1.0);
        }

        public static bool MonthEquals(this DateTime a, DateTime b)
        {
            return a.Month == b.Month && a.Year == b.Year;
        }
    }
}
