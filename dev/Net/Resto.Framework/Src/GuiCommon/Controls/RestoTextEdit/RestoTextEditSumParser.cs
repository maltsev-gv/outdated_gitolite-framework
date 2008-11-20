namespace Resto.Framework.UI.Common
{
    public class RestoTextEditSumParser : RestoTextEditSumParserBase
    {
        public override DataType DataType
        {
            get { return DataType.Sum; }
        }

        public override int DecimalDigits
        {
            get { return 2; }
        }
    }
}