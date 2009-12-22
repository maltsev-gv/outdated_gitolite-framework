using System;
using System.Collections.Generic;
using System.Globalization;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Утилитный класс для работы с датой и временем.
    /// </summary>
    public static class DateTimeUtils
    {
        /// <summary>
        /// Получить словарь с переводом дней недели.
        /// </summary>
        /// <returns>Cловарь с переводом дней недели./returns>
        public static IDictionary<DayOfWeek, string> GetDaysNames()
        {
            IDictionary<DayOfWeek, string> names = new Dictionary<DayOfWeek, string>();
            bool firstDayFound = false;
            var prevGoingDays = new List<DayOfWeek>();
            foreach (DayOfWeek day in Enum.GetValues(typeof(DayOfWeek)))
            {
                if (day == CultureInfo.CurrentUICulture.DateTimeFormat.FirstDayOfWeek)
                    firstDayFound = true;
                if (firstDayFound)
                    names.Add(day, CultureInfo.CurrentUICulture.DateTimeFormat.GetDayName(day));
                else
                    prevGoingDays.Add(day);
            }
            foreach (var day in prevGoingDays)
                names.Add(day, CultureInfo.CurrentUICulture.DateTimeFormat.GetDayName(day));
            return names;
        }

        /// <summary>
        /// Получить номер дня недели, принятый "у нас".
        /// </summary>
        /// <param name="day">День недели.</param>
        /// <returns>Номер дня недели, принятый "у нас".</returns>
        public static int GetDayOfWeekNumber(DayOfWeek day)
        {
            switch (day)
            {
                case DayOfWeek.Monday:
                    return 0;
                case DayOfWeek.Tuesday:
                    return 1;
                case DayOfWeek.Wednesday:
                    return 2;
                case DayOfWeek.Thursday:
                    return 3;
                case DayOfWeek.Friday:
                    return 4;
                case DayOfWeek.Saturday:
                    return 5;
                case DayOfWeek.Sunday:
                    return 6;
            }
            return 0;
        }

        private static DateTime Min(this DateTime d1, DateTime d2)
        {
            return d1 < d2 ? d1 : d2;
        }

        private static DateTime Max(this DateTime d1, DateTime d2)
        {
            return d1 > d2 ? d1 : d2;
        }

        public static DateTime MinMax(this DateTime d, DateTime min, DateTime max)
        {
            return d.Min(max).Max(min);
        }
    }
}