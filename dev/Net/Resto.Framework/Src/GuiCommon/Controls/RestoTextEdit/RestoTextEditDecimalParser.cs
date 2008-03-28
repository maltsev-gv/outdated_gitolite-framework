using System.Windows.Forms;

namespace Resto.Framework.UI.Common
{
    public class RestoTextEditDecimalParser : RestoTextEditSumParserBase
    {
        private const int sumDecimalDigits = 0;

        public override int DecimalDigits
        {
            get { return sumDecimalDigits; }
        }

        public override void KeyPressed(KeyPressEventArgs e)
        {
        }

        public override string ShowValue(bool b, object value)
        {
            return GetDecimal(value).ToString(Format);
        }


        protected override string Format
        {
            get { return "n0"; }
        }
    }
}