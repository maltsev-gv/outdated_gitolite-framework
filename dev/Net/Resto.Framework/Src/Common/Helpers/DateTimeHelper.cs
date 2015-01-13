using System;
using System.Globalization;

namespace Resto.Framework.Common.Helpers
{
    public static class DateTimeHelper
    {
        public static DateTime StartOfDay(this DateTime a)
        {
            return a.Date;
        }

        public static DateTime EndOfDay(this DateTime a)
        {
            return a.AddDays(1).Date.AddMilliseconds(-1.0);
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

        public static DateTime MonthEnd(this DateTime dateTime)
        {
            return dateTime.MonthBegin().AddMonths(1).NudgeDown();
        }

        public static DateTime MonthBegin(this DateTime dt, Calendar calendar)
        {
            return new DateTime(dt.Year, dt.Month, 1, calendar);
        }

        /// <summary>
        /// Возвращает true, если дата <paramref name="dt"/> попадает во временной интервал от <paramref name="from"/>
        /// до <paramref name="to"/>, причём оба неравенства нестрогие.
        /// </summary>
        /// <param name="dt">Дата</param>
        /// <param name="from">Нижняя граница интервала</param>
        /// <param name="to">Верхняя граница интервала</param>
        public static bool Between(this DateTime dt, DateTime from, DateTime to)
        {
            if (to < from)
            {
                throw new ArgumentException("'From' value should be less or equal than 'to' value.");
            }
            return dt >= from && dt <= to;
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
                throw new ArgumentOutOfRangeException("currentMinutes");

            if (roundValue <= 0)
                throw new ArgumentOutOfRangeException("roundValue");

            return (int)Math.Round((float)currentMinutes / roundValue, MidpointRounding.AwayFromZero) * roundValue - currentMinutes;
        }

        /// <summary>
        /// Округление текущего времени до заданной точности в минутах, 
        /// например, если точность 15 минут и текущее время 1:07, то в результате округления получим 1:00,
        /// а если 1:08, то 1:15
        /// </summary>
        /// <param name="current">Время, которое нужно округлить</param>
        /// <param name="minutesRoundValue">Точность в минутах</param>
        /// <returns>Округленное значение</returns>
        public static DateTime RoundToMinutes(DateTime current, int minutesRoundValue)
        {
            var addMinutes = CalculateMinutesToAddForRound(current.Minute, minutesRoundValue);
            return current.AddMinutes(addMinutes);
        }

        /// <summary>
        /// Округление промежутка времени до заданной точности в минутах, 
        /// например, если точность 15 минут и заданный промежуток 7 минут, то в результате округления получим 0 минут,
        /// а если 8 минут, то получим 15 минут
        /// </summary>
        /// <param name="current">Промежуток времени, который нужно округлить</param>
        /// <param name="minutesRoundValue">Точность в минутах</param>
        /// <returns>Округленное значение</returns>
        public static TimeSpan RoundToMinutes(TimeSpan current, int minutesRoundValue)
        {
            var addMinutes = CalculateMinutesToAddForRound((int)current.TotalMinutes, minutesRoundValue);
            return current.Add(new TimeSpan(0, 0, addMinutes, 0));
        }

        /// <summary>
        /// Получает первый день по номеру недели. Номер недели соответсвует ISO 8601:2000. 
        /// </summary>
        /// <param name="year">Год.</param>
        /// <param name="weekOfYear">Номер недели.</param>
        /// <returns>Первый день недели.</returns>
        public static DateTime FirstDateOfWeek(int year, int weekOfYear)
        {
            var jan1 = new DateTime(year, 1, 1);
            var daysOffset = DayOfWeek.Thursday - jan1.DayOfWeek;

            var firstThursday = jan1.AddDays(daysOffset);
            var cal = CultureInfo.CurrentCulture.Calendar;
            var firstWeek = cal.GetWeekOfYear(firstThursday, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

            var weekNum = weekOfYear;
            if (firstWeek <= 1)
            {
                weekNum -= 1;
            }
            var result = firstThursday.AddDays(weekNum * 7);
            return result.AddDays(-3);
        }

        /// <summary>
        /// Обертка над библиотечным методом DateTime.AddDays для вычитания дней.
        /// Сделана для повышения читаемости кода: SubstractDays(n) эквивалентно AddDays(-n)
        /// </summary>
        /// <param name="dateTime"></param>
        /// <param name="days"></param>
        /// <returns></returns>
        public static DateTime SubstractDays(this DateTime dateTime, int days)
        {
            return dateTime.AddDays(-days);
        }
    }
}