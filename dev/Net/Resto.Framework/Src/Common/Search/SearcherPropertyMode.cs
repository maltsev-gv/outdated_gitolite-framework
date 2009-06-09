using System;

namespace Resto.Framework.Common.Search
{
    [Flags]
    public enum SearcherPropertyMode
    {
        /// <summary>Вхождение подстроки в строку(например, фамилия, имя, адрес).</summary>
        StringInclude = 1 << 0,
        /// <summary>Вхождение подстроки в строку, от которой оставлены только цифры (например, телефон).</summary>
        StringDigitsInclude = 1 << 1,
        /// <summary>Точное равенство чисел (например, количество).</summary>
        DecimalEquals = 1 << 2,
        /// <summary>Точное равенство целой части чисел, дробная проверяется со введённой точностью (например, сумма).</summary>
        DecimalStartsWith = 1 << 3,

        StringOptions = StringInclude | StringDigitsInclude,
        DecimalOptions = DecimalEquals | DecimalStartsWith,
    }

    internal static class SearcherModePropertyExtensions
    {
        public static bool Contains(this SearcherPropertyMode a, SearcherPropertyMode b)
        {
            return (a & b) > 0;
        }
    }
}
