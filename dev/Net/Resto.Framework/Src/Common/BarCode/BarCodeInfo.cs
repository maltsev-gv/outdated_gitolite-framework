namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Известные данные о всевозможных штрихкодах
    /// </summary>
    public static class BarCodeInfo
    {
        /// <summary>
        /// Длина кода UPC-A
        /// </summary>
        public const int UPCALength = 12;

        /// <summary>
        /// Длина кода EAN-13
        /// </summary>
        public const int EAN13Length = 13;

        /// <summary>
        /// Длина кода EAN-8
        /// </summary>
        public const int EAN8Length = 8;

        /// <summary>
        /// Длина кода Code 11
        /// </summary>
        public const int Code11Length = 11;

        /// <summary>
        /// 1-я цифра для штрихкодов внутреннего использования (EAN13)
        /// </summary>
        public static char InnerEAN13Prefix
        {
            get { return '2'; }
        }
    }
}
