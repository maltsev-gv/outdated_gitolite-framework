using System;

namespace Resto.Framework.Common
{
    public static class TimeSpanExtensions
    {
        public static TimeSpan TruncateToDays(this TimeSpan timeSpan)
        {
            return new TimeSpan(timeSpan.Days, 0, 0, 0);
        }

        public static TimeSpan TruncateToHours(this TimeSpan timeSpan)
        {
            return new TimeSpan(timeSpan.Days, timeSpan.Hours, 0, 0);
        }

        public static TimeSpan TruncateToMinutes(this TimeSpan timeSpan)
        {
            return new TimeSpan(timeSpan.Days, timeSpan.Hours, timeSpan.Minutes, 0);
        }

        public static TimeSpan TruncateToSeconds(this TimeSpan timeSpan)
        {
            return new TimeSpan(timeSpan.Days, timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
        }

        public static TimeSpan RoundToDays(this TimeSpan timeSpan)
        {
            return new TimeSpan(Convert.ToInt32(Math.Round(timeSpan.TotalDays, MidpointRounding.AwayFromZero)), 0, 0, 0);
        }

        public static TimeSpan RoundToHours(this TimeSpan timeSpan)
        {
            return new TimeSpan(Convert.ToInt32(Math.Round(timeSpan.TotalHours, MidpointRounding.AwayFromZero)), 0, 0);
        }

        public static TimeSpan RoundToMinutes(this TimeSpan timeSpan)
        {
            return new TimeSpan(0, Convert.ToInt32(Math.Round(timeSpan.TotalMinutes, MidpointRounding.AwayFromZero)), 0);
        }

        public static TimeSpan RoundToSeconds(this TimeSpan timeSpan)
        {
            return new TimeSpan(0, 0, Convert.ToInt32(Math.Round(timeSpan.TotalSeconds, MidpointRounding.AwayFromZero)));
        }
    }
}