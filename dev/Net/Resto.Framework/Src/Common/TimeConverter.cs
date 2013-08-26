using System;
using Resto.Framework.Properties;

namespace Resto.Framework.Common
{
    public static class TimeConverter
    {
        public static string TimeSpanFormat(TimeSpan time)
        {
            var result = string.Empty;
            if (time.Days != 0)
            {
                result += string.Format(Resources.ReducedDay, time.Days);
            }
            if (time.Hours != 0)
            {
                result += string.Format(Resources.ReducedHour, time.Hours);
            }
            if (time.Minutes != 0)
            {
                result += string.Format(Resources.ReducedMinute, time.Minutes);
            }

            return !result.IsNullOrEmpty() 
                ? result.Trim()
                : string.Format(Resources.ReducedMinute, 0);
        }
    }
}
