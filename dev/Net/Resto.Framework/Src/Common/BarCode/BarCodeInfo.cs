namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Известные данные о всевозможных штрихкодах
    /// </summary>
    internal static class BarCodeInfo
    {
        /// <summary>
        /// Длина кода EAN-13
        /// </summary>
        public const int EAN13Length = 13;

        /// <summary>
        /// 1-я цифра для штрихкодов внутреннего использования (EAN13)
        /// </summary>
        public const int InnerEAN13Prefix = 2;
    }
}
