namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Штрих-код
    /// </summary>
    public abstract class BarCode
    {
        #region Members

        /// <summary>
        /// Является ли штрих-код валидным
        /// </summary>
        protected bool isValid = false;

        #endregion

        #region Constructor

        protected BarCode()
        {
        }

        #endregion

        #region Properties

        /// <summary>
        /// Является ли штрих-код валидным
        /// </summary>
        public bool IsValid
        {
            get { return isValid; }
        }

        /// <summary>
        /// Строковая метка для типа штрих-кода
        /// </summary>
        public abstract string Type { get; }

        /// <summary>
        /// Описание штрих-кода
        /// </summary>
        public abstract string Description { get; }

        #endregion

        #region Utils

        /// <summary>
        /// Является ли штрих-код внутренним кодом iiko
        /// </summary>
        public bool IsInternalIIKOBarCode
        {
            get
            {
                return (this.IsValid && (this as EAN13BarCode != null))
                           ? (this as EAN13BarCode).DataWithoutControlSum[0] == BarCodeInfo.InnerEAN13Prefix
                           : false;
            }
        }

        #endregion
    }
}
