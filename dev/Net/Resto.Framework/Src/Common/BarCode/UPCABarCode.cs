namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Штрих-код UPC-A
    /// </summary>
    public class UPCABarCode : UPCBarCode
    {
        #region Constructor

        /// <summary>
        /// Конструктор
        /// </summary>
        internal UPCABarCode()
        {
        }

        #endregion

        #region Override

        /// <summary>
        /// Строковая метка для типа штрих-кода
        /// </summary>
        public override string Type
        {
            get { return "UPC-A"; }
        }

        /// <summary>
        /// Длина штрих-кода
        /// </summary>
        protected override int DataLength
        {
            get { return BarCodeInfo.UPCALength; }
        }

        #endregion
    }
}
