using System;
using System.Windows.Forms;

using DevExpress.XtraEditors.Mask;

namespace Resto.Framework.UI.Common
{
    public abstract class RestoTextEditSumParserBase : RestoTextEditBaseParser
    {
        protected string Format
        {
            get { return "n" + DecimalDigits; }
        }

        protected override object GetValueInternal(object value)
        {
            if ((value as string) == "")
                return "";
            return GetDecimal(value);
        }

        protected static decimal? GetDecimal(object value)
        {
            if (value is decimal || value is float || value is double)
                return Convert.ToDecimal(value);
            if (value is string)
            {
                decimal result;
                if (decimal.TryParse((string)value, out result))
                {
                    return result;
                }
                // В связи с глючными особенностями DevExpress'а (например, он в событии EditValueChanging
                // значения передает в текстовом представлении, созданным в инвариантной культуре)
                // пробуем распарсить значение, используя настройки инвариантной культуры.
                if (decimal.TryParse((string)value, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out result))
                {
                    return result;
                }
            }
            return null;
        }

        public override object TextToValue(string text)
        {
            decimal value;
            if (decimal.TryParse(text, out value))
            {
                return value;
            }
            return 0;
        }

        public override bool ValueIsValid(object value)
        {
            if (value is string)
            {
                return ValueIsValid((string) value);
            }
            if (value is decimal || value is int || value is float || value is double)
            {
                var dValue = Convert.ToDecimal(value);
                return dValue <= MaxDecimalValue && dValue >= MinDecimalValue && (dValue >= 0 || AllowNegativNumber);
            }
            return false;
        }

        public override bool ValueIsValid(string text)
        {
            decimal value;
            return decimal.TryParse(text, out value) && value <= MaxDecimalValue && value >= MinDecimalValue;
        }

        public override void KeyDown(KeyEventArgs e)
        {
        }

        internal override MaskProperties GetMask()
        {
            MaskProperties mask = base.GetMask();
            mask.MaskType = MaskType.Numeric;
            mask.EditMask = Format;
            return mask;
        }

        public override void KeyPressed(KeyPressEventArgs e)
        {
        }

        protected override string ShowValueInternal(bool b, object value)
        {
            decimal? decValue = GetDecimal(value);
            return decValue.HasValue ? decValue.Value.ToString(Format) : "";
        }
    }
}
