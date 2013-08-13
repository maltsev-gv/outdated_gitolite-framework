using System;
using Resto.Framework.Properties;

namespace Resto.Framework.Src.Common
{
    public static class TimeConverter
    {
        public static string TimeSpanFormat(TimeSpan time)
        {
            var result = time.Days == 0 ? "" : string.Format("{0} {1} ", time.Days, Resources.ReducedDay);
            result += time.Hours == 0 ? "" : string.Format("{0} {1} ", time.Hours, Resources.ReducedHour);
            result += time.Minutes == 0 ? "" : string.Format("{0} {1} ", time.Minutes, Resources.ReducedMinute);
            return string.IsNullOrEmpty(result) ? string.Format("0 {0} ", Resources.ReducedMinute) : result;
        }
    }
}
