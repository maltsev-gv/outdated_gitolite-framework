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
            return timeSpan.Hours < 12 ? new TimeSpan(timeSpan.Days, 0, 0, 0) : new TimeSpan(timeSpan.Days + 1, 0, 0, 0);
        }

        public static TimeSpan RoundToHours(this TimeSpan timeSpan)
        {
            var days = timeSpan.Days;
            var hours = timeSpan.Hours;

            if (timeSpan.Minutes >= 30)
            {
                hours++;
                if (hours == 24)
                {
                    hours = 0;
                    days++;
                }
            }

            return new TimeSpan(days, hours, 0, 0);
        }

        public static TimeSpan RoundToMinutes(this TimeSpan timeSpan)
        {
            var days = timeSpan.Days;
            var hours = timeSpan.Hours;
            var minutes = timeSpan.Minutes;

            if (timeSpan.Seconds >= 30)
            {
                minutes++;
                if (minutes == 60)
                {
                    minutes = 0;
                    hours++;
                    if (hours == 24)
                    {
                        hours = 0;
                        days++;
                    }
                }
            }

            return new TimeSpan(days, hours, minutes, 0);
        }

        public static TimeSpan RoundToSeconds(this TimeSpan timeSpan)
        {
            var days = timeSpan.Days;
            var hours = timeSpan.Hours;
            var minutes = timeSpan.Minutes;
            var seconds = timeSpan.Seconds;

            if (timeSpan.Milliseconds >= 500)
            {
                seconds++;
                if (seconds == 60)
                {
                    seconds = 0;
                    minutes++;
                    if (minutes == 60)
                    {
                        minutes = 0;
                        hours++;
                        if (hours == 24)
                        {
                            hours = 0;
                            days++;
                        }
                    }
                }
            }

            return new TimeSpan(days, hours, minutes, seconds);
        }
    }
}