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

        /// <summary>
        /// Округление минут до заданной точности в минутах, например, 
        /// если точность 15 минут, то 47 округляется до 45, а 53 до 60
        /// </summary>
        /// <param name="currentMinutes">Значение минут, которое требуется округлить</param>
        /// <param name="roundValue">Точность до которой округляются минуты</param>
        /// <returns>Значение, которое нужно прибавить к currentMinutes, чтобы получить округленное значение</returns>
        public static int CalculateMinutesToAddForRound(int currentMinutes, int roundValue)
        {
            if (currentMinutes < 0)
                throw new ArgumentException("currentValue cannot be less 0");

            if (roundValue <= 0)
                throw new ArgumentException("roundValue cannot be less 0");

            int reminder = currentMinutes % roundValue;
            int center = roundValue / 2;
            return reminder <= center ? -reminder : roundValue - reminder;
        }
    }
}