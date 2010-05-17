namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Штрихкод UPC-A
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
        /// Строковая метка для типа штрихкода
        /// </summary>
        public override string Type
        {
            get { return "UPC-A"; }
        }

        /// <summary>
        /// Длина штрихкода
        /// </summary>
        protected override int DataLength
        {
            get { return BarCodeInfo.UPCALength; }
        }

        #endregion
    }
}
