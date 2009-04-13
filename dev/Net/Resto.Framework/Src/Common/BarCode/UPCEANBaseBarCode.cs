namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Общая часть для кодов UPC и EAN
    /// </summary>
    public abstract class UPCEANBaseBarCode : LinearBarCode
    {
        #region Constructor

        protected UPCEANBaseBarCode()
        {
        }

        #endregion

        #region Override

        /// <summary>
        /// Данные без контрольной суммы
        /// </summary>
        public override string DataWithoutControlSum
        {
            get { return IsValid ? (Data.Substring(0, DataLength - 1) ?? string.Empty) : string.Empty; }
        }

        // <summary>
        /// Регулярное выражение для проверки штрих-кода
        /// </summary>
        protected override string RegularExpression
        {
            get { return @"^\d{" + DataLength + @"}$"; }
        }

        #endregion
    }
}
