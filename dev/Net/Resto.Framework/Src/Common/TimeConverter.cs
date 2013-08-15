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
    }
}
