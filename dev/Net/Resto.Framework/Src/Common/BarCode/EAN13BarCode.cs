namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Штрих-код EAN-13
    /// </summary>
    public class EAN13BarCode : EANBarCode
    {
        #region Constructor

        /// <summary>
        /// Конструктор
        /// </summary>
        internal EAN13BarCode()
        {
        }

        #endregion

        #region Override

        /// <summary>
        /// Строковая метка для типа штрих-кода
        /// </summary>
        public override string Type
        {
            get { return "EAN-13"; }
        }

        /// <summary>
        /// Длина штрих-кода
        /// </summary>
        protected override int DataLength
        {
            get { return BarCodeInfo.EAN13Length; }
        }

        #endregion
    }
}
