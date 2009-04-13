namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Семейство штрих-кодов EAN
    /// </summary>
    public abstract class EANBarCode : UPCEANBaseBarCode
    {
        #region Constructor

        /// <summary>
        /// Конструктор
        /// </summary>
        protected EANBarCode()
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
                return "European Article Number (европейский номер товара) — Европейский стандарт штрихкода, " +
                       "предназначенный для кодирования идентификатора товара и производителя. " +
                       "Является надмножеством американского стандарта UPC.";
            }
        }

        #endregion
    }
}
