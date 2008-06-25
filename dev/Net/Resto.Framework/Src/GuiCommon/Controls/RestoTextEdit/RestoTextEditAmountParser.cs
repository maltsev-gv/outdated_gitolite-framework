namespace Resto.Framework.UI.Common
{
    public class RestoTextEditAmountParser : RestoTextEditSumParserBase
    {
        public override int DecimalDigits
        {
            get { return 3; }
        }
    }

    public class RestoTextEditAmountSpecialParser : RestoTextEditSumParserBase
    {
        public override int DecimalDigits
        {
            get { return 4; }
        }
    }
}