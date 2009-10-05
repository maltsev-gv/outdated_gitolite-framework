using System.Collections.Generic;

namespace Resto.Framework.Common
{
    public struct Interval<T>
    {
        public readonly T Start;
        public readonly T End;

        public Interval(T start, T end)
        {
            Start = start;
            End = end;
        }

        private static int Compare(T x, T y)
        {
            return Comparer<T>.Default.Compare(x, y);
        }

        public Interval<T>[] Subtract(Interval<T> interval)
        {
            if (Compare(Start, interval.Start) <= 0 && Compare(End, interval.End) >= 0)
                return new[] { new Interval<T>(Start, interval.Start), new Interval<T>(interval.End, End) };
            if (Compare(Start, interval.Start) > 0 && Compare(End, interval.End) >= 0)
                return new[] { new Interval<T>(interval.End, End) };
            if (Compare(Start, interval.Start) <= 0 && Compare(End, interval.End) < 0)
                return new[] { new Interval<T>(Start, interval.Start) };
            return new Interval<T>[0];
        }

        public bool Intersects(Interval<T> interval)
        {
            return Intersects(interval.Start, interval.End);
        }

        public bool Intersects(T start, T end)
        {
            return Compare(Start, end) < 0 && Compare(End, start) > 0;
        }

        public bool Includes(Interval<T> interval)
        {
            return Includes(interval.Start, interval.End);
        }

        public bool Includes(T start, T end)
        {
            return Compare(Start, start) <= 0 && Compare(end, End) < 0;
        }

        public bool Includes(T point)
        {
            return Includes(point, point);
        }
    }
}
