namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Штрихкод
    /// </summary>
    public abstract class BarCode
    {
        #region Members

        /// <summary>
        /// Является ли штрихкод валидным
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
        /// Является ли штрихкод валидным
        /// </summary>
        public bool IsValid
        {
            get { return isValid; }
        }

        /// <summary>
        /// Строковая метка для типа штрихкода
        /// </summary>
        public abstract string Type { get; }

        /// <summary>
        /// Описание штрихкода
        /// </summary>
        public abstract string Description { get; }

        #endregion

        #region Utils

        /// <summary>
        /// Является ли штрихкод внутренним кодом iiko
        /// </summary>
        public bool IsInternalIIKOBarCode
        {
            get { return BarCodeHelper.IsInternalIIKOBarCode(this); }
        }

        #endregion
    }
}
