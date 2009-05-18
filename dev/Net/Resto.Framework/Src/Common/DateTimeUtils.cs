using System;
using System.Collections.Generic;
using System.Globalization;

namespace Resto.Framework.Common
{
    public static class DateTimeUtils
    {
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

    }
}