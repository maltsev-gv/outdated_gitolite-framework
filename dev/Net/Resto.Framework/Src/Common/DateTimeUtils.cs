using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;

using Resto.Framework.Properties;

// ReSharper disable CheckNamespace
namespace Resto.Framework.Common
// ReSharper restore CheckNamespace
{
    /// <summary>
    /// Утилитный класс для работы с датой и временем.
    /// </summary>
    public static class DateTimeUtils
    {
        #region Fields

        private static readonly DateTime unixBaseTime = new DateTime(1970, 1, 1);

        #endregion

        #region Methods

        /// <summary>
        /// Получить словарь с переводом дней недели.
        /// </summary>
        /// <returns>Cловарь с переводом дней недели.</returns>
        public static IDictionary<DayOfWeek, string> GetDaysNames()
        {
            return GetWeekDays().ToDictionary(dayOfWeek => dayOfWeek, CultureInfo.CurrentUICulture.DateTimeFormat.GetDayName);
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

        /// <summary>
        /// Преобразует номер дня недели (в серверном формате) в день недели
        /// </summary>
        /// <param name="weekDayNumber">Номер дня недели в серверном формарте</param>
        /// <returns>День недели</returns>
        public static DayOfWeek GetDayOfWeek(int weekDayNumber)
        {
            switch (weekDayNumber)
            {
                case 0:
                    return DayOfWeek.Monday;
                case 1:
                    return DayOfWeek.Tuesday;
                case 2:
                    return DayOfWeek.Wednesday;
                case 3:
                    return DayOfWeek.Thursday;
                case 4:
                    return DayOfWeek.Friday;
                case 5:
                    return DayOfWeek.Saturday;
                case 6:
                    return DayOfWeek.Sunday;
                default:
                    throw new ArgumentOutOfRangeException("weekDayNumber", weekDayNumber, "weekDayNumber must be value between 0 and 6");
            }
        }

        /// <summary>
        /// Нахождение минимального значения
        /// </summary>
        public static DateTime Min(this DateTime d1, DateTime d2)
        {
            return d1 < d2 ? d1 : d2;
        }

        /// <summary>
        /// Нахождение максимального значения
        /// </summary>
        public static DateTime Max(this DateTime d1, DateTime d2)
        {
            return d1 > d2 ? d1 : d2;
        }

        /// <summary>
        /// Корректировка значения при проверке вхождения значения в пределы
        /// </summary>
        public static DateTime MinMax(this DateTime d, DateTime min, DateTime max)
        {
            return d.Min(max).Max(min);
        }

        /// <summary>
        /// Преобразовать DateTime в Unix-based формат (кол-во секунд с 1970.01.01)
        /// </summary>
        public static long ToUnixTime(this DateTime utcDateTime)
        {
            return (long)utcDateTime.Subtract(unixBaseTime).TotalSeconds;
        }

        /// <summary>
        /// Преобразовать Unix-время в DateTime
        /// </summary>
        public static DateTime FromUnixTime(this long unixTime)
        {
            return unixBaseTime.AddSeconds(unixTime).ToLocalTime();
        }

        /// <summary>
        /// Временный метод, для получения строки, описывающей количество дней.
        /// </summary>
        /// <param name="days">количество дней</param>
        public static string GetStringRepresentationOfDaysCount(int days)
        {
            if (days >= 10 && days <= 20)
            {
                return Resources.DayForm3;
            }
            var lastDigit = days % 10;
            if (lastDigit == 0
                || lastDigit > 4)
            {
                return Resources.DayForm3;
            }
            if (lastDigit == 1)
            {
                return Resources.DayForm1;
            }
            return Resources.DayForm2;
        }

        /// <summary>
        /// Возраст (в годах) на текущую дату
        /// </summary>
        /// <param name="birthday">Дата рождения</param>
        /// <returns>Возраст</returns>
        public static int GetAgeForNow(this DateTime birthday)
        {
            var now = DateTime.Today;
            var age = now.Year - birthday.Year;
            if (birthday.AddYears(age) > now)
            {
                age--;
            }
            return age < 0 ? 0 : age;
        }

        /// <summary>
        /// Является ли дата "високосной" (29 февраля)?
        /// </summary>
        /// <param name="date">Дата</param>
        /// <returns>true/false</returns>
        public static bool IsLeapDate(this DateTime date)
        {
            return (date.Month == 2) && (date.Day == 29);
        }

        /// <summary>
        /// Получить дату для указанного года. Нормализация високосных дат (29.02) выполняется в сторону уменьшения (28.02)
        /// </summary>
        /// <param name="date">Дата</param>
        /// <param name="year">Год</param>
        /// <returns>Дата у указанном году</returns>
        public static DateTime GetForYear(this DateTime date, int year)
        {
            if (IsLeapDate(date) && (!DateTime.IsLeapYear(year)))
            {
                date = date.AddDays(-1);
            }
            return new DateTime(year, date.Month, date.Day);
        }

        /// <summary>
        /// Первый день недели (понедельник) для указанной даты
        /// </summary>
        public static DateTime FirstDayOfWeek(this DateTime day)
        {
            int delta = CultureInfo.CurrentUICulture.DateTimeFormat.FirstDayOfWeek - day.DayOfWeek;
            return day.AddDays(delta).Date;
        }

        /// <summary>
        /// Последний день недели (воскресенье) для указанной даты
        /// </summary>
        public static DateTime LastDayOfWeek(this DateTime day)
        {
            return day.FirstDayOfWeek().AddDays(7).AddSeconds(-1);
        }

        /// <summary>
        /// Первый день месяца
        /// </summary>
        public static DateTime FirstDayOfMonth(this DateTime day)
        {
            return new DateTime(day.Year, day.Month, 1);
        }

        /// <summary>
        /// Последний день месяца
        /// </summary>
        public static DateTime LastDayOfMonth(this DateTime day)
        {
            return new DateTime(day.Year, day.Month, 1).AddMonths(1).AddSeconds(-1);
        }

        /// <summary>
        /// Получить дни недели в порядке, определяемом текущей локалью (в РФ неделя 
        /// начинается с понедельника, у наших западных партнёров - с воскресенья)
        /// </summary>
        public static IEnumerable<DayOfWeek> GetWeekDays()
        {
            var result = new List<DayOfWeek>();
            var firstDayFound = false;
            var prevGoingDays = new List<DayOfWeek>();
            foreach (var day in EnumUtils.GetValues<DayOfWeek>())
            {
                if (day == CultureInfo.CurrentUICulture.DateTimeFormat.FirstDayOfWeek)
                {
                    firstDayFound = true;
                }
                if (firstDayFound)
                {
                    result.Add(day);
                }
                else
                {
                    prevGoingDays.Add(day);
                }
            }
            result.AddRange(prevGoingDays);
            return result;
        }

        #endregion
    }
}