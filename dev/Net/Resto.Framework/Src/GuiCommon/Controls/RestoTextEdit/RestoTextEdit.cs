using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraEditors.Registrator;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraEditors.Mask;

using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    [UserRepositoryItem("RegisterRestoTextEdit")]
    public class RepositoryItemRestoTextEdit : RepositoryItemTextEdit
    {
        public const string RestoTextEditName = "RestoTextEdit";

        public event EventHandler Changed;

        public event EventHandler PropertiesAssigned;

        private bool allowNegativNumber = true;
        private bool allowNullForNumber = true;
        private DataType dataType = DataType.Text;

        private string errorCaption = "Ошибка ввода";
        private string errorMessage = "Введены неверные данные";

        private decimal maxDecimalValue = 100000000;
        private decimal minDecimalValue = -100000000;

        private bool selectAllOnEnter = true;

        private bool clearValueOnProprtiesChange = false;

        public static void RegisterRestoTextEdit()
        {
            EditorRegistrationInfo.Default.Editors.Add(new EditorClassInfo(RestoTextEditName, typeof(RestoTextEdit), typeof(RepositoryItemRestoTextEdit), typeof(TextEditViewInfo), new TextEditPainter(), true, EditImageIndexes.TextEdit));
        }

        public override string EditorTypeName { get { return RestoTextEditName; } }

        /// <summary>
        /// Override the Assign method
        /// присваивает все проперти другому RepositoryItem
        /// ВАЖНО!!! все новые поля, которых нет в наследуемом RepositoryItem, должны быть скопированними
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

        protected override void FireChanged()
        {
            if (Changed != null)
                Changed(this, EventArgs.Empty);
            base.FireChanged();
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
    }

    public class RestoTextEdit : TextEdit
    {
        private const char decimalSeparator = ',';

        private bool shouldSelectAllOnMouseUp = true;
        private bool leaved;
        private bool suppresCheckValue = false;

        private RestoTextEditBaseParser parser = RestoTextEditBaseParser.Parsers[DataType.Text];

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
            RefreshParser();
        }

        private void RefreshParser()
        {
            if (parser.DataType != Properties.DataType)
            {
                parser = RestoTextEditBaseParser.CreateParser(Properties.DataType);
            }

            parser.AllowNegativNumber = Properties.AllowNegativNumber;
            parser.AllowNullForNumber = Properties.AllowNullForNumber;
            parser.MaxDecimalValue = Properties.MaxDecimalValue;
            parser.MinDecimalValue = Properties.MinDecimalValue;
            if (Properties.DataType == DataType.Decimal)
            {
                MaskProperties maskProps = parser.GetMask();
                maskProps.EditMask = this.Properties.EditFormat.FormatString;
                Properties.Mask.Assign(maskProps);
            }
            else if (Properties.DataType != DataType.Text)
            {
                Properties.Mask.Assign(parser.GetMask());
            }
            base.Text = parser.ShowValue(EditValue);
        }

        #region RestoTextEdit Event Handlers


        private void RestoTextEdit_KeyDown(object sender, KeyEventArgs e)
        {
            parser.KeyDown(e);
        }

        private void RestoTextEdit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Properties.AllowNegativNumber && e.KeyChar == '-')
            {
                e.Handled = true;
                return;
            }

            parser.KeyPressed(e);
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

            if (!parser.ValueIsValid(base.EditValue))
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
            get { return parser.GetValue(base.EditValue); }
            set { base.EditValue = parser.GetValue(value); }
        }

        public override object EditValue
        {
            get { return parser.GetValue(base.EditValue); }
            set { base.EditValue = parser.GetValue(value); }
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
        public string ErrorCaption
        {
            get { return Properties.ErrorCaption; }
            set { Properties.ErrorCaption = value; }
        }

        [Description(""), Category("Resto properties")]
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
            if (suppresCheckValue || parser.ValueIsValid(e.NewValue))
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
            base.EditValue = parser.GetValue(base.EditValue);
            base.OnTextChanged(e);
        }

        public override string Text
        {
            get { return parser.ShowValue(base.EditValue); }
            set
            {
                base.Text = value;
                if (!parser.ValueIsValid(value))
                {
                    base.EditValue = null;
                    base.Text = parser.ShowValue(base.EditValue);
                }
            }
        }

        public int DecimalDigits
        {
            get { return parser.DecimalDigits; }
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