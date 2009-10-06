using System.Collections.Generic;
using System.Linq;

namespace Resto.Framework.Common.Helpers
{
    public static class BooleanHelper
    {
        public static bool And(this IEnumerable<bool> vars)
        {
            if(vars.Count() == 0)
            {
                return true;
            }
            foreach (bool var in vars)
            {
                if (!var)
                {
                    return false;
                }
            }
            return true;
        }

        public static bool Or(this IEnumerable<bool> vars)
        {
            if(vars.Count() == 0)
            {
                return true;
            }
            foreach (bool var in vars)
            {
                if(var)
                {
                    return true;
                }
            }
            return false;
        }
    }
}