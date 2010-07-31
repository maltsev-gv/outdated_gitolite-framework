using System;
using System.Text.RegularExpressions;
using JetBrains.Annotations;

namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Штрихкод EAN-13
    /// </summary>
    public class Ean13BarCode : BarCode
    {
        public readonly string DataWithoutControlSum;
        public readonly bool IsInternal;

        internal Ean13BarCode(string data)
            : base(data)
        {
            DataWithoutControlSum = Data.Substring(0, Data.Length - 1);
            IsInternal = DataWithoutControlSum[0] == BarCodeInfo.InnerEAN13Prefix;
        }

        /// <summary>
        /// Проверяем данные штрихкода
        /// </summary>
        internal static bool Validate([NotNull] string data)
        {
            if (data == null)
                throw new ArgumentNullException("data");
            
            const string regex = @"^\d{13}$";
            return Regex.IsMatch(data, regex);
        }
    }
}
