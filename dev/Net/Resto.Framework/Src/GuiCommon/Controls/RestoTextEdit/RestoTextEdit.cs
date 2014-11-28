using System;
using System.ComponentModel;
using System.Windows.Forms;

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common
{
    public class RestoTextEdit : TextEdit
    {
        #region Constants

        public const char DecimalSeparator = ',';

        #endregion

        #region Fields

        private bool shouldSelectAllOnMouseUp = true;

        private bool suppresCheckValue;

        #endregion

        #region Constructors

        static RestoTextEdit()
        {
            RepositoryItemRestoTextEdit.RegisterRestoTextEdit();
        }

        public RestoTextEdit()
        {
            UpdateEvents();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Свойство необходимое по требованям DevExpress при создании собственного редактора
        /// </summary>
        public override string EditorTypeName
        {
            get { return RepositoryItemRestoTextEdit.RestoTextEditName; }
        }

        /// <summary>
        /// Редактируемого значение
        /// </summary>
        public override object EditValue
        {
            get { return Properties.Parser.GetValue(base.EditValue); }
            set { base.EditValue = Properties.Parser.GetValue(value); }
        }

        /// <summary>
        /// Разрешается ввод null-значений
        /// </summary>
        [Description("Разрешается ввод null-значений"), Category("Айко")]
        [DefaultValue(DefaultBoolean.Default)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DefaultBoolean AllowNullInput
        {
            get { return Properties.AllowNullInput; }
            set { Properties.AllowNullInput = value; }
        }

        /// <summary>
        /// Тип данных
        /// </summary>
        [Description("Тип данных"), Category("Айко")]
        [DefaultValue(RepositoryItemRestoTextEdit.DataTypeDefault)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DataType DataType
        {
            get { return Properties.DataType; }
            set { Properties.DataType = value; }
        }

        /// <summary>
        /// Допускаются отрицательные значения
        /// </summary>
        [Description("Допускаются отрицательные значения"), Category("Айко")]
        [DefaultValue(RepositoryItemRestoTextEdit.AllowNegativNumberDefault)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AllowNegativNumber
        {
            get { return Properties.AllowNegativNumber; }
            set { Properties.AllowNegativNumber = value; }
        }

        /// <summary>
        /// Сброс значения при изменении других свойств
        /// </summary>
        [Description("Сброс значения при других свойств"), Category("Айко")]
        [DefaultValue(RepositoryItemRestoTextEdit.ClearValueOnProprtiesChangeDefault)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ClearValueOnProprtiesChange
        {
            get { return Properties.ClearValueOnProprtiesChange; }
            set { Properties.ClearValueOnProprtiesChange = value; }
        }

        /// <summary>
        /// Выделение всего текста при получении фокуса 
        /// </summary>
        [Description("Выделение всего текста при получении фокуса"), Category("Айко")]
        [DefaultValue(RepositoryItemRestoTextEdit.SelectAllOnEnterDefault)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool SelectAllOnEnter
        {
            get { return Properties.SelectAllOnEnter; }
            set { Properties.SelectAllOnEnter = value; }
        }

        /// <summary>
        /// Текст заголовка ошибки
        /// </summary>
        [Description("Текст заголовка ошибки"), Category("Айко")]
        [LocalizedDefaultValue(@"RepositoryItemRestoTextEditInputError", typeof(Resources))]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ErrorCaption
        {
            get { return Properties.ErrorCaption; }
            set { Properties.ErrorCaption = value; }
        }

        /// <summary>
        /// Текст заголовка ошибки
        /// </summary>
        [Description("Текст ошибки"), Category("Айко")]
        [LocalizedDefaultValue(@"RepositoryItemRestoTextEditEnteredIncorrectData", typeof(Resources))]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ErrorMessage
        {
            get { return Properties.ErrorMessage; }
            set { Properties.ErrorMessage = value; }
        }

        /// <summary>
        /// Максимальное значение при вводе дробных чисел
        /// </summary>
        [Description("Максимальное значение при вводе дробных чисел"), Category("Айко")]
        [DefaultValue(typeof(decimal), RepositoryItemRestoTextEdit.MaxDecimalValueDefault)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal MaxDecimalValue
        {
            get { return Properties.MaxDecimalValue; }
            set { Properties.MaxDecimalValue = value; }
        }

        /// <summary>
        /// Минимальное значение при вводе дробных чисел
        /// </summary>
        [Description("Минимальное значение при вводе дробных чисел"), Category("Айко")]
        [DefaultValue(typeof(decimal), RepositoryItemRestoTextEdit.MinDecimalValueDefault)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal MinDecimalValue
        {
            get { return Properties.MinDecimalValue; }
            set { Properties.MinDecimalValue = value; }
        }

        /// <summary>
        /// Максимальная длина данных
        /// </summary>
        [Description("Максимальная длина данных"), Category("Айко")]
        [DefaultValue(RepositoryItemRestoTextEdit.MaxLengthDefault)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int MaxLength
        {
            get { return Properties.MaxLength; }
            set { Properties.MaxLength = value; }
        }

        /// <summary>
        /// Текстовое представление содержимого
        /// </summary>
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

        /// <summary>
        /// Количество десятичных цифр (при редактировании дробных значений)
        /// </summary>
        public int DecimalDigits
        {
            get { return Properties.Parser.DecimalDigits; }
        }

        /// <summary>
        /// Переопределение RepositoryItem
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public new RepositoryItemRestoTextEdit Properties
        {
            get { return base.Properties as RepositoryItemRestoTextEdit; }
        }

        #endregion

        #region Methods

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
                SelectAll();
            }

            base.OnGotFocus(e);
        }

        private void Properties_PropertiesAssigned(object sender, EventArgs e)
        {
            if (Properties.ClearValueOnProprtiesChange)
            {
                suppresCheckValue = true;
                base.Text = "";
                base.EditValue = null;
                suppresCheckValue = false;
            }
        }

        private void Properties_Changed(object sender, EventArgs e)
        {
            base.Text = Properties.Parser.ShowValue(EditValue);
        }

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

        #endregion
    }
}