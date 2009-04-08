namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Штрих-код UPC-A
    /// </summary>
    public class UPCABarCode : UPCBarCode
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

        protected override int DataLength
        {
            get { return 12; }
        }

        #endregion
    }
}
