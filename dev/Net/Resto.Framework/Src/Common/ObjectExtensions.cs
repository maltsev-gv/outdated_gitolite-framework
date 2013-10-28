using System;
using System.Linq;

using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static class ObjectExtensions
    {
        public static bool In<T>([NotNull] this T objectToCompare, params T[] objects)
        {
            if (objects == null)
                throw new ArgumentNullException("objects");

            return objects.Contains(objectToCompare);
        }

        public static bool NotIn<T>([NotNull] this T objectToCompare, params T[] objects)
        {
            if (objects == null)
                throw new ArgumentNullException("objects");

            return !objectToCompare.In(objects);
        }

        public static string NullSafeToString(this object obj)
        {
            return obj != null ? obj.ToString() : string.Empty;
        }
    }
}