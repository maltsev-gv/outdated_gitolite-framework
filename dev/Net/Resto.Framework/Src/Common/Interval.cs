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
            return !(Compare(Start, interval.End) >= 0 || Compare(End, interval.Start) <= 0);
        }

        public bool Includes(Interval<T> interval)
        {
            return !(Compare(Start, interval.Start) <= 0 || Compare(End, interval.End) >= 0);
        }
    }
}
