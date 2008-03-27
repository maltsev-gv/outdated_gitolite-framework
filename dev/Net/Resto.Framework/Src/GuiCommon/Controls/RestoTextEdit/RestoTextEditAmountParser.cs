using System.Windows.Forms;

namespace Resto.Framework.UI.Common
{
    public class RestoTextEditAmountParser : RestoTextEditSumParserBase
    {
        private const int amountDecimalDigits = 3;

        public override int DecimalDigits
        {
            get { return amountDecimalDigits; }
        }

        protected override string Format
        {
            get { return "n3"; }
        }

        public override void KeyPressed(KeyPressEventArgs e)
        {
        }

        public override string ShowValue(bool b, object value)
        {
            return GetDecimal(value).ToString(Format);
        }
    }
}