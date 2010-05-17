namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Штрихкод EAN-13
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
        /// Строковая метка для типа штрихкода
        /// </summary>
        public override string Type
        {
            get { return "EAN-13"; }
        }

        /// <summary>
        /// Длина штрихкода
        /// </summary>
        protected override int DataLength
        {
            get { return BarCodeInfo.EAN13Length; }
        }

        #endregion
    }
}
