namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Семейство штрих-кодов UPC
    /// </summary>
    public abstract class UPCBarCode : UPCEANBaseBarCode
    {
        #region Constructor

        /// <summary>
        /// Конструктор
        /// </summary>
        protected UPCBarCode(string data)
            : base(data)
        {
        }

        #endregion

        #region Override

        /// <summary>
        /// Описание штрих-кода
        /// </summary>
        public override string Description
        {
            get
            {
                return "Universal Product Code (универсальный код товара) — американский стандарт штрихкода, " +
                       "предназначенный для кодирования идентификатора товара и производителя. " +
                       "Широко применяется для кодировки товара производителями США и Канады для " +
                       "автоматизации розничной торговли с 1973 года и до настоящего времени.";
            }
        }

        #endregion
    }
}