using System;
using System.Collections.Generic;
using System.Drawing;
using DevExpress.XtraEditors;
using System.Windows.Forms;
using System.Globalization;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    public enum DataType
    {
        Text,
        Amount,
        Sum
    }

    //    [UserRepositoryItem("RegisterRestoTextEdit")]
    //    public class RepositoryItemRestoTextEdit : RepositoryItemTextEdit
    //    {
    //        public const string RestoTextEditName = "RestoTextEdit";
    //
    //        public static void RegisterRestoTextEdit()
    //        {
    //            EditorRegistrationInfo.Default.Editors.Add(new EditorClassInfo(RestoTextEditName, typeof(RestoTextEdit), typeof(RepositoryItemRestoTextEdit), typeof(LookUpEditViewInfo), new TextEditPainter(), true, null));
    //        }
    //
    //        public override string EditorTypeName { get { return RestoTextEditName; } }
    //
    //        static RepositoryItemRestoTextEdit()
    //        {
    //            RegisterRestoTextEdit();
    //        }
    //    }

    public class RestoTextEdit : TextEdit
    {
        private static readonly int amountDecimalDigits = 3;
        private static readonly int sumDecimalDigits = 2;
        private static readonly char decimalSeparator = ',';
        private static readonly int groupSize = 3;
        private static readonly string groupSeparator = " ";

        private object editValue = null;
        private DataType dataType = DataType.Text;

        private bool selectAllOnEnter = true;
        private bool allowNullForNumber = true;
        private bool allowNegativNumber = true;

        private bool shouldSelectAllOnMouseUp = true;

        private string errorCaption = "ќшибка ввода";
        private string errorMessage = "¬ведены неверные данные";

        private decimal maxDecimalValue = 100000000;
        private decimal minDecimalValue = -100000000;

        private delegate void TextChangeDelegate();

        private bool noTextChanged = false;
        private bool leaved = false;

        //        static RestoTextEdit()
        //        {
        //            RepositoryItemRestoTextEdit.RegisterRestoTextEdit();
        //        }
        //
        //        public override string EditorTypeName { get { return RepositoryItemRestoTextEdit.RestoTextEditName; } }

        public RestoTextEdit()
        {
            Properties.Appearance.BackColor = SystemColors.Window;
            Properties.MaxLength = 100;
            TextChanged += RestoTextEdit_TextChanged;
            KeyDown += RestoTextEdit_KeyDown;
            KeyPress += RestoTextEdit_KeyPress;
            Enter += RestoTextEdit_Enter;
            Leave += RestoTextEdit_Leave;
            MouseUp += RestoTextEdit_MouseUp;
        }

        #region RestoTextEdit Event Handlers

        void RestoTextEdit_TextChanged(object sender, EventArgs e)
        {
            if (noTextChanged)
            {
                return;
            }

            try
            {
                noTextChanged = true;

                if (dataType == DataType.Text)
                {
                    editValue = Text;
                    BackColor = SystemColors.Window;
                }
                else
                {
                    editValue = TextToValue(Text);
                    BackColor = ValueIsValid ? SystemColors.Window : GuiUtil.ErrorBackColor;
                    if (ValueIsValid)
                    {
                        ShowValue();
                    }
                }
            }
            finally
            {
                noTextChanged = false;
            }
        }

        void RestoTextEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (dataType == DataType.Text)
            {
                return;
            }

            if (e.KeyCode == Keys.Delete && Text.Length > SelectionStart + 1)
            {
                char ch = Text[SelectionStart];
                if (ch == ' ' || ch == '.' || ch == ',' || ch == decimalSeparator)
                {
                    SelectionStart++;
                    e.SuppressKeyPress = (ch != ' ');
                }
            }
            else if (e.KeyCode == Keys.Back && SelectionStart > 0)
            {
                char ch = Text[SelectionStart - 1];
                if (ch == ' ' || ch == '.' || ch == ',' || ch == decimalSeparator)
                {
                    SelectionStart--;
                    e.SuppressKeyPress = (ch != ' ');
                }
            }
        }

        void RestoTextEdit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!allowNegativNumber && e.KeyChar == '-')
            {
                e.Handled = true;
                return;
            }

            if (dataType == DataType.Text)
            {
                return;
            }

            if (e.KeyChar != decimalSeparator &&
                (e.KeyChar == '.' || e.KeyChar == ','))
            {
                SendKey(new KeyPressEventArgs(decimalSeparator));
                e.Handled = true;
            }
            else if (e.KeyChar == '-')
            {
                if (editValue == null)
                {
                    if (Text.Length == 0)
                    {
                        MyEditValue = 0;
                        ChangeSign();
                        e.Handled = true;
                    }
                }
                else
                {
                    if ((decimal)editValue == 0)
                    {
                        ChangeSign();
                    }
                    else
                    {
                        editValue = -(decimal)editValue;
                        ShowValue();
                    }
                    e.Handled = true;
                }
            }
        }

        void RestoTextEdit_Enter(object sender, EventArgs e)
        {
            SelectionStart = 0;
            SelectionLength = Text.Length;
        }

        void RestoTextEdit_Leave(object sender, EventArgs e)
        {
            lock (this)
            {
                if (leaved)
                {
                    return;
                }
                leaved = true;
            }

            shouldSelectAllOnMouseUp = true;

            if (!ValueIsValid)
            {
                GuiUtil.ShowMessageBox(this, ErrorMessage, ErrorCaption, new DialogResult[] { DialogResult.OK }, null, 0, 0);
                Focus();
            }
            leaved = false;
        }

        void RestoTextEdit_MouseUp(object sender, MouseEventArgs e)
        {
            if (shouldSelectAllOnMouseUp)
            {
                shouldSelectAllOnMouseUp = false;

                if (SelectionLength == 0)
                {
                    SelectAll();
                }
            }
        }

        #endregion

        private void ChangeSign()
        {
            noTextChanged = true;

            try
            {
                TextChange(delegate
                {
                    Text = ChangeSign(Text);
                });
            }
            finally
            {
                noTextChanged = false;
            }
        }

        private void ShowValue()
        {
            ShowValue(false);
        }

        private void ShowValue(bool ignorOldText)
        {
            if (dataType == DataType.Text || editValue == null || !(editValue is decimal))
            {
                return;
            }

            string newText = DecimalToText((decimal)editValue, (dataType == DataType.Sum));

            if (!ignorOldText)
            {
                int oldTextBeginingZeroCount = GetBeginingZeroCount(Text);
                int newTextBeginingZeroCount = GetBeginingZeroCount(newText);

                if (oldTextBeginingZeroCount > newTextBeginingZeroCount)
                {
                    newText = AddBeginingZeros(newText, oldTextBeginingZeroCount - newTextBeginingZeroCount);
                }
            }

            TextChange(delegate
            {
                if (editValue != null && (decimal)editValue == 0 && Text.Length > 0 && Text[0] == '-')
                {
                    Text = "-" + newText;
                }
                else
                {
                    Text = newText;
                }
            },
            ignorOldText);
        }

        private void TextChange(TextChangeDelegate textChange)
        {
            TextChange(textChange, false);
        }

        private void TextChange(TextChangeDelegate textChange, bool ignorOldText)
        {
            string oldText = (ignorOldText) ? null : Text;
            int oldPosition = SelectionStart;

            textChange();
            Refresh();

            SelectionStart = GetNewTextPosition(oldText, oldPosition, Text);
        }

        private object TextToValue(string text)
        {
            return (dataType == DataType.Text) ? text : TextToDecimal(text);
        }

        private object TextToDecimal(string text)
        {
            if (!allowNullForNumber && editValue == null && (Text == null || Text.Length < 1))
            {
                return (decimal)0;
            }

            if (text.Length < 1)
            {
                return null;
            }

            string str = text.Replace(" ", string.Empty).Replace(new string(decimalSeparator, 2), new string(decimalSeparator, 1));

            if (str.Length < 1)
            {
                return null;
            }

            int lastPos = str.IndexOf(decimalSeparator) + DecimalDigits;

            if (lastPos + 1 < str.Length && str[lastPos + 1] != '0')
            {
                return null;
            }

            if (str[str.Length - 1] == decimalSeparator)
            {
                str = str.Substring(0, str.Length - 1);
            }

            if (str.Length > 1 && str[str.Length - 1] == 'р')
            {
                str = str.Substring(0, str.Length - 1);
            }

            if (str.Length > 0 && str[0] == '-')
            {
                str = "-0" + str.Substring(1);
            }
            else
            {
                str = "0" + str;
            }

            NumberFormatInfo provider = new NumberFormatInfo();
            provider.NumberDecimalSeparator = new string(decimalSeparator, 1);

            try
            {
                decimal val = decimal.Parse(str, provider);

                return (
                    val > maxDecimalValue ||
                    val < minDecimalValue ||
                    (!allowNegativNumber && val < 0)
                    )
                   ? null
                   : (object)val;
            }
            catch
            {
                return null;
            }
        }

        private static string DecimalToText(IFormattable value, bool isCurrency)
        {
            NumberFormatInfo formatInfo = new NumberFormatInfo();
            formatInfo.NumberGroupSizes = new int[] { groupSize };
            formatInfo.NumberGroupSeparator = groupSeparator;
            formatInfo.NumberDecimalDigits = isCurrency ? sumDecimalDigits : amountDecimalDigits;
            formatInfo.NumberDecimalSeparator = new string(decimalSeparator, 1);

            string str = value.ToString("N", formatInfo);

            return str;
        }

        private static int GetNewTextPosition(string oldText, int oldPosition, string newText)
        {
            if (newText == null || newText.Length < 1)
            {
                return 0;
            }

            if (oldText == null || oldText.Length < 1)
            {
                return GetFirstDigPos(newText);
            }

            int digits = 0;

            for (int i = 0; i < oldPosition; i++)
            {
                char ch = oldText[i];
                if (IsExDigit(ch))
                {
                    digits++;
                }
            }

            if (digits < 1)
            {
                return GetFirstExDigPos(newText);
            }

            for (int i = 0; i < newText.Length; i++)
            {
                char ch = newText[i];
                if (IsExDigit(ch))
                {
                    digits--;
                    if (digits < 1)
                    {
                        return GetFirstExDigPos(newText, i + 1);
                    }
                }
            }

            return oldPosition;
        }

        private static bool IsExDigit(char ch)
        {
            return (Char.IsDigit(ch) || ch == decimalSeparator);
        }

        private static int GetFirstDigPos(string text)
        {
            return GetFirstDigPos(text, 0);
        }

        private static int GetFirstDigPos(string text, int pos)
        {
            if (text.Length < pos + 1)
            {
                return 0;
            }

            for (int i = pos; i < text.Length; i++)
            {
                if (Char.IsDigit(text[i]))
                {
                    return i;
                }
            }

            return pos;
        }

        private static int GetFirstExDigPos(string text)
        {
            return GetFirstExDigPos(text, 0);
        }

        private static int GetFirstExDigPos(string text, int pos)
        {
            if (text.Length < pos + 1)
            {
                return pos;
            }

            for (int i = pos; i < text.Length; i++)
            {
                char ch = text[i];
                if (IsExDigit(ch))
                {
                    return i;
                }
            }

            return pos;
        }

        private static object GetDecimal(object value)
        {
            if (value == null)
            {
                return null;
            }

            try
            {
                return Convert.ToDecimal(value);
            }
            catch
            {
                return null;
            }
        }

        private static string ChangeSign(string text)
        {
            return (text[0] == '-') ? text.Substring(1) : "-" + text;
        }

        private static int GetBeginingZeroCount(IEnumerable<char> text)
        {
            int count = 0;

            foreach (char ch in text)
            {
                if (ch == '0')
                {
                    count++;
                }
                else if (ch == decimalSeparator || Char.IsDigit(ch))
                {
                    return count;
                }
            }

            return count;
        }

        private static string AddBeginingZeros(string text, int count)
        {
            if (text.Length < 1 || count < 1)
            {
                return text;
            }

            int firstPos = GetFirstDigPos(text);
            int firstGroupPos = text.IndexOf(groupSeparator);

            if (firstGroupPos < 0)
            {
                firstGroupPos = text.IndexOf(decimalSeparator);
            }

            if (firstGroupPos < 0)
            {
                firstGroupPos = text.Length;
            }

            string newText = text;

            for (int i = 0; i < count; i++)
            {
                if (firstGroupPos - firstPos < groupSize)
                {
                    newText = newText.Insert(firstPos, "0");
                    firstGroupPos++;
                }
                else
                {
                    newText = newText.Insert(firstPos, groupSeparator);
                    firstGroupPos = firstPos;
                    count++;
                }
            }

            return newText;
        }

        #region Properties

        public object MyEditValue
        {
            get
            {
                return editValue;
            }
            set
            {
                if (dataType == DataType.Text)
                {
                    editValue = (value is string) ? value : null;
                }
                else
                {
                    editValue = GetDecimal(value);
                    ShowValue(true);
                }
            }
        }

        public DataType DataType
        {
            get { return dataType; }
            set
            {
                dataType = value;
                OnTextChanged(null);
            }
        }

        public bool SelectAllOnEnter
        {
            get { return selectAllOnEnter; }
            set { selectAllOnEnter = value; }
        }

        public bool AllowNullForNumber
        {
            get
            {
                return allowNullForNumber;
            }
            set
            {
                allowNullForNumber = value;
                ShowValue();
            }
        }

        public bool AllowNegativNumber
        {
            get
            {
                return allowNegativNumber;
            }
            set
            {
                allowNegativNumber = value;
                ShowValue();
            }
        }

        public string ErrorCaption
        {
            get { return errorCaption; }
            set { errorCaption = value; }
        }

        public string ErrorMessage
        {
            get { return errorMessage; }
            set { errorMessage = value; }
        }

        public bool ValueIsValid
        {
            get
            {
                if (dataType == DataType.Text)
                {
                    return true;
                }

                if (editValue == null)
                {
                    return allowNullForNumber && (Text == null || Text.Length < 1);
                }

                if (editValue is decimal)
                {
                    return (decimal)editValue >= 0 || allowNegativNumber;
                }

                return false;
            }
        }

        public int DecimalDigits
        {
            get
            {
                switch (dataType)
                {
                    case DataType.Amount:
                        return amountDecimalDigits;

                    case DataType.Sum:
                        return sumDecimalDigits;

                    default:
                        return 0;
                }
            }
        }

        public static char DecimalSeparator
        {
            get { return decimalSeparator; }
        }

        public decimal MaxDecimalValue
        {
            get { return maxDecimalValue; }
            set { maxDecimalValue = value; }
        }

        public decimal MinDecimalValue
        {
            get { return minDecimalValue; }
            set { minDecimalValue = value; }
        }

        #endregion

    }
}
