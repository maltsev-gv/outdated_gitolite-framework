namespace Resto.Framework.UI.Common
{
    public class RestoTextEditDecimalParser : RestoTextEditSumParserBase
    {
        public override DataType DataType
        {
            get { return DataType.Decimal; }
        }

        public override int DecimalDigits
        {
            get { return 0; }
        }
    }
}