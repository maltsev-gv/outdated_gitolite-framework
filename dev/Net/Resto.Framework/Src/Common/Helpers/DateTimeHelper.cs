using System;

namespace Resto.Framework.Common
{
    public static class DateTimeHelper
    {
        public static DateTime EndOfDay(this DateTime self)
        {
            return self.AddDays(1).AddMilliseconds(-1.0);
        }
    }
}
