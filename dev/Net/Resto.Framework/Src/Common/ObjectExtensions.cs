using System;
using System.Linq;

namespace Resto.Framework.Common
{
    public static class ObjectExtensions
    {
        public static bool In(this object objectToCompare, params object[] objects)
        {
            if (objects == null)
                throw new ArgumentNullException("objects");
            return objects.Any(objectToCompare.Equals);
        }

        public static bool NotIn(this object objectToCompare, params object[] objects)
        {
            if (objects == null)
                throw new ArgumentNullException("objects");
            return !objectToCompare.In(objects);
        }
    }
}
