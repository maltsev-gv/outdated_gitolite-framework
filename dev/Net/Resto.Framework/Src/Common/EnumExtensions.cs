using System;
using System.Linq;

namespace Resto.Framework.Src.Common
{
    public static class EnumExtensions
    {
        public static bool EqualToAny(this Enum enumToCompare, params Enum[] enums)
        {
            return enums.Any(e => e.Equals(enumToCompare));
        }
    }
}
