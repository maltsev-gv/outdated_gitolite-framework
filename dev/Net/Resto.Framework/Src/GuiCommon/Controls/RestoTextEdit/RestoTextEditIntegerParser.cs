using System;
using System.Windows.Forms;
using DevExpress.XtraEditors.Mask;

namespace Resto.Framework.UI.Common
{
    public class RestoTextEditIntegerParser : RestoTextEditBaseParser
    {
        public override DataType DataType
        {
            get { return DataType.Integer; }
        }

        public override bool ValueIsValid(object value)
        {
            if (value is string)
            {
                return ValueIsValid((string) value);
            }
            if (value is int || value is short)
            {
                var dValue = Convert.ToInt32(value);
                return dValue <= MaxDecimalValue && dValue >= MinDecimalValue && (dValue >= 0 || AllowNegativNumber);
            }
            return false;
        }

        protected static int GetInt(object value)
        {
            if (value is int || value is short)
                return (int)value;
            if (value is string)
            {
                int result;
                if (int.TryParse(value as string, out result))
                    return result;
            }
            return 0;
        }

        public override int DecimalDigits
        {
            get { return 0; }
        }

        protected override object GetValueInternal(object value)
        {
            if ((value as string) == "")
                return null;
            return GetInt(value);
        }

        public override void KeyPressed(KeyPressEventArgs e)
        {
        }

        protected override string ShowValueInternal(bool b, object value)
        {
            return GetInt(value).ToString(Format);
        }

        public override object TextToValue(string text)
        {
            int value;
            if (int.TryParse(text, out value))
            {
                return value;
            }
            return null;
        }


        public override bool ValueIsValid(string Text)
        {
            int value;
            return int.TryParse(Text, out value) && value <= MaxDecimalValue && value >= MinDecimalValue;
        }

        public override void KeyDown(KeyEventArgs e)
        {

        }

        internal override MaskProperties GetMask()
        {
            var mask = base.GetMask();
            mask.MaskType = MaskType.Numeric;
            mask.EditMask = Format;
            return mask;
        }

        private string Format
        {
            get { return "n0"; }
        }
    }
}