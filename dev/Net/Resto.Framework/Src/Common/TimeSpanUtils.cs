using System;

namespace Resto.Framework.Common
{
    public static class TimeSpanUtils
    {
        public static TimeSpan Min(TimeSpan left, TimeSpan right)
        {
            return left < right ? left : right;
        }

        public static TimeSpan Max(TimeSpan left, TimeSpan right)
        {
            return left > right ? left : right;
        }
    }
}
