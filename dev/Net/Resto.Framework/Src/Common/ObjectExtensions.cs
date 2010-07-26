using System.Linq;

namespace Resto.Framework.Common
{
    public static class ObjectExtensions
    {
        public static bool In(this object objectToCompare, params object[] objects)
        {
            return objects.Any(e => e.Equals(objectToCompare));
        }

        public static bool NotIn(this object objectToCompare, params object[] objects)
        {
            return !objectToCompare.In(objects);
        }
    }
}
