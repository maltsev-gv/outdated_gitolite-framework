namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Штрих-код UPC-A
    /// </summary>
    public class UPCABarCode : UPCEANBaseBarCode
    {
        #region Constructor

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="data">Строка, содержащая 12 цифр</param>
        public UPCABarCode(string data)
            : base(data)
        {
        }

        #endregion

        #region Override

        public override string Type
        {
            get { return "UPC-A"; }
        }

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

        protected override int DataLength
        {
            get { return 12; }
        }

        #endregion
    }
}
