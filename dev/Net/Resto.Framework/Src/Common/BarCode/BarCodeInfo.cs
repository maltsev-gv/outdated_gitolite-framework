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
        /// Длина кода Code 11
        /// </summary>
        public static int Code11Length
        {
            get { return 11; }
        }

        /// <summary>
        /// 1-я цифра для штрихкодов внутреннего использования (EAN13)
        /// </summary>
        public static char InnerEAN13Prefix
        {
            get { return '2'; }
        }
    }
}
