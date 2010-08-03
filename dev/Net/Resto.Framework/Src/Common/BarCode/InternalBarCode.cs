using System;
using System.Text.RegularExpressions;
using JetBrains.Annotations;

namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Штрихкод для внутренних задач
    /// </summary>
    public class InternalBarCode : BarCode
    {
        internal InternalBarCode(string data)
            : base(data)
        {
        }

        /// <summary>
        /// Проверяем данные штрихкода
        /// </summary>
        internal static bool Validate([NotNull] string data)
        {
            if (data == null)
                throw new ArgumentNullException("data");
            
            const string regex = @"^\d{13}$";
            return data[0] == Prefix && Regex.IsMatch(data, regex);
        }

        /// <summary>
        /// 1-я цифра для штрихкодов внутреннего использования (EAN13)
        /// </summary>
        public const int Prefix = 2;
    }
}
