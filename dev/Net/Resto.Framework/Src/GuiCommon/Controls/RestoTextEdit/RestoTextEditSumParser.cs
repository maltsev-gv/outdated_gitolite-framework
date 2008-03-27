using System.Windows.Forms;

namespace Resto.Framework.UI.Common
{
    public class RestoTextEditSumParser : RestoTextEditSumParserBase
    {
        private const int sumDecimalDigits = 2;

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
            get { return "n2"; }
        }
    }
}