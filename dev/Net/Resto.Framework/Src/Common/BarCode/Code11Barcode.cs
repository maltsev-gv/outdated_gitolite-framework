namespace Resto.Framework.Common.BarCode
{
    public class Code11BarCode : LinearBarCode
    {
        public override string Type
        {
            get { return "Code11"; }
        }

        public override string Description
        {
            get { return "Штрихкод, используемый для телефоной техники"; }
        }

        public override string DataWithoutControlSum
        {
            get { return Data.Substring(0, DataLength - 1); }
        }

        protected override int DataLength
        {
            get { return BarCodeInfo.Code11Length; }
        }
    }
}