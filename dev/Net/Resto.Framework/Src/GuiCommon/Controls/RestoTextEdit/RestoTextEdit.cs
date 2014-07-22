using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Accessibility;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraEditors.Registrator;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;

using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common
{
    public class RestoTextEdit : TextEdit
    {
        private const char decimalSeparator = ',';

        private bool shouldSelectAllOnMouseUp = true;
        private bool suppresCheckValue;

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
            Validating += RestoTextEdit_Validating;
            MouseUp += RestoTextEdit_MouseUp;
            Properties.Changed += Properties_Changed;
            Properties.KeyPress += RestoTextEdit_KeyPress;
            Properties.KeyDown += RestoTextEdit_KeyDown;
            Properties.Enter += RestoTextEdit_Enter;
            Properties.Validating += RestoTextEdit_Validating;
            Properties.MouseUp += RestoTextEdit_MouseUp;
            Properties.PropertiesAssigned += Properties_PropertiesAssigned;
        }

        protected override void OnGotFocus(EventArgs e)
        {
            if (Properties.SelectAllOnEnter)
            {
                Debug.WriteLine("Text:" + SelectedText);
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

        private void RestoTextEdit_Validating(object sender, CancelEventArgs e)
        {
            shouldSelectAllOnMouseUp = true;            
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
        public DefaultBoolean AllowNullInput
        {
            get { return Properties.AllowNullInput; }
            set { Properties.AllowNullInput = value; }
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
                UpdateDisplayText();
            }
        }

        protected override void OnEditorKeyDownProcessNullInputKeys(KeyEventArgs e)
        {
            var k = 0;
            base.OnEditorKeyDownProcessNullInputKeys(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.EditValue = Properties.Parser.GetValue(base.EditValue);
            base.OnTextChanged(e);
        }

        /// <summary>
        /// Производит валидацию значения редактора.
        /// </summary>
        /// <param name="force"><code>true</code> для проведения принудительной валидации, иначе - <code>false</code></param>
        /// <returns><code>true</code> в случае успешной валидации, иначе - <code>false</code>.</returns>
        /// <remarks>
        /// Если <paramref name="force"/> равен <code>false</code>, метод ведет себя так же как <see cref="RestoTextEdit.DoValidate(bool)"/>
        ///  - валидация производится, если значение контрола изменялось после последней валидации (<see cref="RestoTextEdit.IsModified"/>
        /// равен <code>true</code>).
        /// Если <paramref name="force"/> равен <code>true</code>, метод производит валидацию (вызов соответсвующих событий)
        /// в любом случае.
        /// </remarks>
        public bool DoValidate(bool force)
        {
            if (IsModified)
            {
                return DoValidate();
            }
            if (!force)
            {
                return true;
            }
                
            var e = new CancelEventArgs();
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
