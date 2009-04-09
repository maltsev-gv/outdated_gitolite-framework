namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Общая часть для кодов UPC и EAN
    /// </summary>
    public abstract class UPCEANBaseBarCode : LinearBarCode
    {
        #region Constructor

        protected UPCEANBaseBarCode(string data)
            : base(data)
        {
        }

        #endregion

        #region Override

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
