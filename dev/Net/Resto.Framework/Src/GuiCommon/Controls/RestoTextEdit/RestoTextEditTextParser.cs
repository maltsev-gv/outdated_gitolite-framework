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

        public override DataType DataType
        {
            get { return DataType.Text; }
        }

        protected override object GetValueInternal(object value)
        {
            return GetString(value);
        }

        private static string GetString(object value)
        {
            return value != null ? value.ToString() : "";
        }

        public override void KeyPressed(KeyPressEventArgs e)
        {
        }

        protected override string ShowValueInternal(bool b, object value)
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