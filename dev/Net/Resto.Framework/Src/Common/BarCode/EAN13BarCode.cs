namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Штрих-код EAN-13
    /// </summary>
    public class EAN13BarCode : UPCEANBaseBarCode
    {
        #region Constructor

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="data">Строка, содержащая 13 цифр</param>
        public EAN13BarCode(string data)
            : base(data)
        {
        }

        #endregion

        #region Override

        public override string Type
        {
            get { return "EAN-13"; }
        }

        public override string Description
        {
            get
            {
                return "European Article Number (европейский номер товара) — Европейский стандарт штрихкода, " +
                       "предназначенный для кодирования идентификатора товара и производителя. " +
                       "Является надмножеством американского стандарта UPC.";
            }
        }

        protected override int DataLength
        {
            get { return 13; }
        }

        #endregion
    }
}
