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
    }
}
