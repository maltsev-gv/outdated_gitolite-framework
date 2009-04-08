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

        protected override int DataLength
        {
            get { return 13; }
        }

        #endregion
    }
}
