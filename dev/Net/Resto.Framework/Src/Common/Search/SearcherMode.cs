using System;

namespace Resto.Framework.Common.Search
{
    [Flags]
    public enum SearcherMode
    {
        /// <summary>Не искать вхождение чисел в строковые свойства (например, числа в списке блюд закрытого заказа).</summary>
        IgnoreStringPropertiesOnDecimalSearch = 1 << 0,
    }

    internal static class SearcherModeExtensions
    {
        public static bool Contains(this SearcherMode a, SearcherMode b)
        {
            return (a & b) > 0;
        }
    }
}
