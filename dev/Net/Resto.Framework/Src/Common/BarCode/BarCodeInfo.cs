namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Известные данные о всевозможных штрих-кодах
    /// </summary>
    public static class BarCodeInfo
    {
        /// <summary>
        /// Длина кода UPC-A
        /// </summary>
        public static int UPCALength
        {
            get { return 12; }
        }

        /// <summary>
        /// Длина кода EAN-13
        /// </summary>
        public static int EAN13Length
        {
            get { return 13; }
        }

        /// <summary>
        /// Длина кода EAN-8
        /// </summary>
        public static int EAN8Length
        {
            get { return 8; }
        }

        /// <summary>
        /// 1-я цифра для штрих-кодов внутреннего использования (EAN13)
        /// </summary>
        public static char InnerEAN13Prefix
        {
            get { return '2'; }
        }
    }
}
