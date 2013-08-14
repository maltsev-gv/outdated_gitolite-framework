using System;
using Resto.Framework.Properties;

namespace Resto.Framework.Common
{
    public static class TimeConverter
    {
        public static string TimeSpanFormat(TimeSpan time)
        {
            var result = time.Days == 0 ? "" : string.Format("{0} ", string.Format(Resources.ReducedDay, time.Days));
            result += time.Hours == 0 ? "" : string.Format("{0} ", string.Format(Resources.ReducedHour, time.Hours));
            result += time.Minutes == 0 ? "" : string.Format("{0} ", string.Format(Resources.ReducedMinute, time.Minutes));
            return string.IsNullOrEmpty(result) ? string.Format("{0} ", string.Format(Resources.ReducedMinute, 0)) : result.Trim();
        }

        /// <summary>
        /// Преобразует строку из вида H:M в TimeSpan
        /// </summary>
        /// <param name="time">Параметр должен быть в формате: H:M, где первое поле - часы, второе минуты</param>
        /// <returns></returns>
        public static TimeSpan StringToTimeSpanFormat(string time)
        {
            try
            {
                var charPosition = time.LastIndexOf(':');
                var hour = Convert.ToInt32(time.Substring(0, charPosition));
                var minutes = Convert.ToInt32(time.Substring(charPosition + 1, time.Length - charPosition - 1));
                return new TimeSpan(hour, minutes, 0);
            }
            catch (Exception)
            {
                return new TimeSpan();
            }
        }
    }
}
