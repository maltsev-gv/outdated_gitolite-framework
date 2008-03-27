using System.Windows.Forms;

namespace Resto.Framework.UI.Common
{
    public class RestoTextEditTextParser : RestoTextEditBaseParser
    {
        public override bool ValueIsValid(object value)
        {
            return true;
        }

        public override int DecimalDigits
        {
            get { return 0; }
        }

        public override object GetValue(object value)
        {
            return GetString(value);
        }

        private static string GetString(object value)
        {
            var str = value as string;
            return str ?? "";
        }

        public override void KeyPressed(KeyPressEventArgs e)
        {
        }

        public override string ShowValue(bool b, object value)
        {
            return GetString(value);
        }

        public override object TextToValue(string text)
        {
            return text;
        }

        public override bool ValueIsValid(string Text)
        {
            return true;
        }

        public override void KeyDown(KeyEventArgs e)
        {

        }
    }
}