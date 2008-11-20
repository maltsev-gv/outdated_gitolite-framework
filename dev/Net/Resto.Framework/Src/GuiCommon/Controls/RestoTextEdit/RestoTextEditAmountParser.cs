namespace Resto.Framework.UI.Common
{
    public class RestoTextEditAmountParser : RestoTextEditSumParserBase
    {
        public override DataType DataType
        {
            get { return DataType.Amount; }
        }

        public override int DecimalDigits
        {
            get { return 3; }
        }
    }

    public class RestoTextEditAmountSpecialParser : RestoTextEditSumParserBase
    {
        public override DataType DataType
        {
            get { return DataType.AmountSpecial; }
        }

        public override int DecimalDigits
        {
            get { return 4; }
        }
    }
}