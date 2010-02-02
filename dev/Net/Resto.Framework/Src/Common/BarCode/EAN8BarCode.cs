namespace Resto.Framework.Common.BarCode
{
    public class EAN8BarCode : EANBarCode
    {
        public override string Type
        {
            get { return "EAN-13"; }
        }

        protected override int DataLength
        {
            get { return BarCodeInfo.EAN8Length; }
        }
    }
}