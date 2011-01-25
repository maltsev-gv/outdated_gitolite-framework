using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraEditors.Mask;
using DevExpress.XtraEditors.Registrator;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;

using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    [UserRepositoryItem("RegisterRestoTextEdit")]
    public class RepositoryItemRestoTextEdit : RepositoryItemTextEdit
    {
        public const string RestoTextEditName = "RestoTextEdit";

        public event EventHandler Changed;

        public event EventHandler PropertiesAssigned;

        private bool isInUpdate = false;

        private bool allowNegativNumber = true;
        private bool allowNullForNumber = true;
        private DataType dataType = DataType.Text;

        private string errorCaption = "ќшибка ввода";
        private string errorMessage = "¬ведены неверные данные";

        private decimal maxDecimalValue = 100000000;
        private decimal minDecimalValue = -100000000;

        private bool selectAllOnEnter = true;

        private bool clearValueOnProprtiesChange = false;

        private RestoTextEditBaseParser parser = RestoTextEditBaseParser.Parsers[DataType.Text];

        public static void RegisterRestoTextEdit()
        {
            EditorRegistrationInfo.Default.Editors.Add(new EditorClassInfo(RestoTextEditName, typeof(RestoTextEdit), typeof(RepositoryItemRestoTextEdit), typeof(TextEditViewInfo), new TextEditPainter(), true, EditImageIndexes.TextEdit
                , typeof(DevExpress.Accessibility.TextEditAccessible)));
        }

        public override string EditorTypeName { get { return RestoTextEditName; } }

        /// <summary>
        /// Override the Assign method
        /// присваивает все проперти другому RepositoryItem
        /// ¬ј∆Ќќ!!! все новые пол€, которых нет в наследуемом RepositoryItem, должны быть скопированними
        /// </summary>
        public override void Assign(RepositoryItem item)
        {
            BeginUpdate();
            try
            {
                base.Assign(item);
                var source = item as RepositoryItemRestoTextEdit;
                if (source == null) return;
                AllowNegativNumber = source.allowNullForNumber;
                AllowNullForNumber = source.allowNullForNumber;
                MinDecimalValue = source.minDecimalValue;
                MaxDecimalValue = source.maxDecimalValue;
                ClearValueOnProprtiesChange = source.ClearValueOnProprtiesChange;
                DataType = source.dataType;
                SelectAllOnEnter = source.SelectAllOnEnter;
            }
            finally
            {
                if (PropertiesAssigned != null)
                    PropertiesAssigned(this, EventArgs.Empty);
                EndUpdate();
            }
        }

        static RepositoryItemRestoTextEdit()
        {
            RegisterRestoTextEdit();
        }

        private void RefreshParser()
        {
            if (parser.DataType != DataType)
            {
                parser = RestoTextEditBaseParser.CreateParser(DataType);
            }

            parser.AllowNegativNumber = AllowNegativNumber;
            parser.AllowNullForNumber = AllowNullForNumber;
            parser.MaxDecimalValue = MaxDecimalValue;
            parser.MinDecimalValue = MinDecimalValue;
            if (DataType == DataType.Decimal)
            {
                MaskProperties maskProps = parser.GetMask();
                maskProps.EditMask = this.Properties.EditFormat.FormatString;
                Mask.Assign(maskProps);
            }
            else if (DataType != DataType.Text)
            {
                Mask.Assign(parser.GetMask());
            }
        }

        protected override void FireChanged()
        {
            if (Changed != null)
                Changed(this, EventArgs.Empty);
            base.FireChanged();
        }

        protected override void RaiseEditValueChanging(ChangingEventArgs e)
        {
            ChangingEventArgs args = new ChangingEventArgs(parser.GetValue(e.OldValue), parser.GetValue(e.NewValue));
            base.RaiseEditValueChanging(args);
        }

        protected override void OnPropertiesChanged()
        {
            if (isInUpdate)
                return;

            try
            {
                isInUpdate = true;
                RefreshParser();
            }
            finally
            {
                isInUpdate = false;
            }

            base.OnPropertiesChanged();
        }

        [Description(""), Category("Resto properties")]
        public DataType DataType
        {
            get { return dataType; }
            set
            {
                dataType = value;
                FireChanged();
            }
        }

        [Description(""), Category("Resto properties")]
        public bool SelectAllOnEnter
        {
            get { return selectAllOnEnter; }
            set
            {
                selectAllOnEnter = value;
                FireChanged();
            }
        }

        [Description(""), Category("Resto properties")]
        public bool AllowNullForNumber
        {
            get { return allowNullForNumber; }
            set
            {
                allowNullForNumber = value;
                FireChanged();
            }
        }

        [Description(""), Category("Resto properties")]
        public bool AllowNegativNumber
        {
            get { return allowNegativNumber; }
            set
            {
                allowNegativNumber = value;
                FireChanged();
            }
        }

        [Description(""), Category("Resto properties")]
        [Localizable(true)]
        public string ErrorCaption
        {
            get { return errorCaption; }
            set
            {
                errorCaption = value;
                FireChanged();
            }
        }

        [Description(""), Category("Resto properties")]
        [Localizable(true)]
        public string ErrorMessage
        {
            get { return errorMessage; }
            set
            {
                errorMessage = value;
                FireChanged();
            }
        }

        [Description(""), Category("Resto properties")]
        public decimal MaxDecimalValue
        {
            get { return maxDecimalValue; }
            set
            {
                maxDecimalValue = value;
                FireChanged();
            }
        }

        [Description(""), Category("Resto properties")]
        public decimal MinDecimalValue
        {
            get { return minDecimalValue; }
            set
            {
                minDecimalValue = value;
                FireChanged();
            }
        }

        [Description(""), Category("Resto properties")]
        public bool ClearValueOnProprtiesChange
        {
            get { return clearValueOnProprtiesChange; }
            set
            {
                clearValueOnProprtiesChange = value;
                FireChanged();
            }
        }

        public RestoTextEditBaseParser Parser
        {
            get { return parser; }
        }
    }

    public class RestoTextEdit : TextEdit
    {
        private const char decimalSeparator = ',';

        private bool shouldSelectAllOnMouseUp = true;
        private bool leaved;
        private bool suppresCheckValue = false;

        static RestoTextEdit()
        {
            RepositoryItemRestoTextEdit.RegisterRestoTextEdit();
        }

        public override string EditorTypeName { get { return RepositoryItemRestoTextEdit.RestoTextEditName; } }

        public RestoTextEdit()
        {
            Properties.Appearance.BackColor = SystemColors.Window;
            Properties.MaxLength = 100;
            UpdateEvents();
        }

        private void UpdateEvents()
        {
            KeyDown += RestoTextEdit_KeyDown;
            KeyPress += RestoTextEdit_KeyPress;
            Enter += RestoTextEdit_Enter;
            Leave += RestoTextEdit_Leave;
            MouseUp += RestoTextEdit_MouseUp;
            Properties.Changed += Properties_Changed;
            Properties.KeyPress += RestoTextEdit_KeyPress;
            Properties.KeyDown += RestoTextEdit_KeyDown;
            Properties.Enter += RestoTextEdit_Enter;
            Properties.Leave += RestoTextEdit_Leave;
            Properties.MouseUp += RestoTextEdit_MouseUp;
            Properties.PropertiesAssigned += Properties_PropertiesAssigned;
        }

        protected override void OnGotFocus(EventArgs e)
        {
            if (Properties.SelectAllOnEnter)
            {
                //this.SelectionStart = 0;
                //this.SelectionLength = this.Text.Length;
                SelectAll();
            }
            base.OnGotFocus(e);
        }

        void Properties_PropertiesAssigned(object sender, EventArgs e)
        {
            if (Properties.ClearValueOnProprtiesChange)
            {
                suppresCheckValue = true;
                base.Text = "";
                base.EditValue = null;
                suppresCheckValue = false;
            }
        }

        void Properties_Changed(object sender, EventArgs e)
        {
            base.Text = Properties.Parser.ShowValue(EditValue);
        }

        #region RestoTextEdit Event Handlers

        private void RestoTextEdit_KeyDown(object sender, KeyEventArgs e)
        {
            Properties.Parser.KeyDown(e);
        }

        private void RestoTextEdit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Properties.AllowNegativNumber && e.KeyChar == '-')
            {
                e.Handled = true;
                return;
            }

            Properties.Parser.KeyPressed(e);
        }

        private void RestoTextEdit_Enter(object sender, EventArgs e)
        {
            SelectionStart = 0;
            SelectionLength = base.Text.Length;
        }

        private void RestoTextEdit_Leave(object sender, EventArgs e)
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

            if (!Properties.Parser.ValueIsValid(base.EditValue))
            {
                GuiUtil.ShowMessageBox(this, Properties.ErrorMessage, Properties.ErrorCaption, new[] { DialogResult.OK }, null, 0, 0);
                Focus();
            }
            leaved = false;
        }

        private void RestoTextEdit_MouseUp(object sender, MouseEventArgs e)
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

        #region Properties

        [Obsolete]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object MyEditValue
        {
            get { return Properties.Parser.GetValue(base.EditValue); }
            set { base.EditValue = Properties.Parser.GetValue(value); }
        }

        public override object EditValue
        {
            get { return Properties.Parser.GetValue(base.EditValue); }
            set { base.EditValue = Properties.Parser.GetValue(value); }
        }


        [Description(""), Category("Resto properties")]
        public DataType DataType
        {
            get { return Properties.DataType; }
            set { Properties.DataType = value; }
        }

        [Description(""), Category("Resto properties")]
        public bool SelectAllOnEnter
        {
            get { return Properties.SelectAllOnEnter; }
            set { Properties.SelectAllOnEnter = value; }
        }

        [Description(""), Category("Resto properties")]
        public bool AllowNullForNumber
        {
            get { return Properties.AllowNullForNumber; }
            set { Properties.AllowNullForNumber = value; }
        }

        [Description(""), Category("Resto properties")]
        public bool AllowNegativNumber
        {
            get { return Properties.AllowNegativNumber; }
            set { Properties.AllowNegativNumber = value; }
        }

        [Description(""), Category("Resto properties")]
        [Localizable(true)]
        public string ErrorCaption
        {
            get { return Properties.ErrorCaption; }
            set { Properties.ErrorCaption = value; }
        }

        [Description(""), Category("Resto properties")]
        [Localizable(true)]
        public string ErrorMessage
        {
            get { return Properties.ErrorMessage; }
            set { Properties.ErrorMessage = value; }
        }

        [Description(""), Category("Resto properties")]
        public decimal MaxDecimalValue
        {
            get { return Properties.MaxDecimalValue; }
            set { Properties.MaxDecimalValue = value; }
        }

        [Description(""), Category("Resto properties")]
        public decimal MinDecimalValue
        {
            get { return Properties.MinDecimalValue; }
            set { Properties.MinDecimalValue = value; }
        }

        protected override void OnEditValueChanging(ChangingEventArgs e)
        {
            if (suppresCheckValue || Properties.Parser.ValueIsValid(e.NewValue))
            {
                base.OnEditValueChanging(e);
            }
            else
            {
                e.Cancel = true;
                //base.Text = parser.ShowValue(e.OldValue);
                UpdateDisplayText();
            }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.EditValue = Properties.Parser.GetValue(base.EditValue);
            base.OnTextChanged(e);
        }

        /// <summary>
        /// ѕроизводит валидацию значени€ редактора.
        /// </summary>
        /// <param name="force"><code>true</code> дл€ проведени€ принудительной валидации, иначе - <code>false</code></param>
        /// <returns><code>true</code> в случае успешной валидации, иначе - <code>false</code>.</returns>
        /// <remarks>
        /// ≈сли <paramref name="force"/> равен <code>false</code>, метод ведет себ€ так же как <see cref="RestoTextEdit.DoValidate()"/>
        ///  - валидаци€ производитс€, если значение контрола измен€лось после последней валидации (<see cref="RestoTextEdit.IsModified"/>
        /// равен <code>true</code>).
        /// ≈сли <paramref name="force"/> равен <code>true</code>, метод производит валидацию (вызов соответсвующих событий)
        /// в любом случае.
        /// </remarks>
        public bool DoValidate(bool force)
        {
            if (IsModified)
            {
                return DoValidate();
            }
            else if (!force)
                return true;

            CancelEventArgs e = new CancelEventArgs();
            OnValidating(e);
            if (e.Cancel)
            {
                return false;
            }
            OnValidated(EventArgs.Empty);
            return true;
        }

        public override string Text
        {
            get { return Properties.Parser.ShowValue(base.EditValue); }
            set
            {
                base.Text = value;
                if (!Properties.Parser.ValueIsValid(value))
                {
                    base.EditValue = null;
                    base.Text = Properties.Parser.ShowValue(base.EditValue);
                }
            }
        }

        public int DecimalDigits
        {
            get { return Properties.Parser.DecimalDigits; }
        }

        public static char DecimalSeparator
        {
            get { return decimalSeparator; }
        }

        //Override the Properties property
        //Simply type-cast the object to the custom repository item type
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public new RepositoryItemRestoTextEdit Properties
        {
            get { return base.Properties as RepositoryItemRestoTextEdit; }
        }

        #endregion
    }
}
