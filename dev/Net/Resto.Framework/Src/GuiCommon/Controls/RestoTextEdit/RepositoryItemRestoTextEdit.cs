using System;
using System.ComponentModel;
using System.Drawing;

using DevExpress.Accessibility;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraEditors.Registrator;
using DevExpress.XtraEditors.Repository;

using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common
{
    [UserRepositoryItem("RegisterRestoTextEdit")]
    public sealed class RepositoryItemRestoTextEdit : RepositoryItemTextEdit
    {
        #region Constants

        /// <summary>
        /// Уникальная строковая константа (требование DevExpress при реализации собственного RepositoryItem)
        /// </summary>
        public const string RestoTextEditName = "RestoTextEdit";

        public const string MaxDecimalValueDefault = "100000000";

        public const string MinDecimalValueDefault = "-100000000";

        public const bool AllowNegativNumberDefault = true;

        public const bool SelectAllOnEnterDefault = true;

        public const DataType DataTypeDefault = DataType.Text;

        public const bool ClearValueOnProprtiesChangeDefault = false;

        public const int MaxLengthDefault = 100;

        #endregion

        #region Fields

        private bool allowNegativNumber;

        private bool clearValueOnProprtiesChange;

        private bool selectAllOnEnter;

        private decimal maxDecimalValue;

        private decimal minDecimalValue;

        private DataType dataType;

        private string errorCaption;

        private string errorMessage;

        private bool isInUpdate;

        private RestoTextEditBaseParser parser;

        #endregion

        #region Constructors

        /// <summary>
        /// Конструктор
        /// </summary>
        static RepositoryItemRestoTextEdit()
        {
            RegisterRestoTextEdit();
        }

        /// <summary>
        /// Конструктор
        /// </summary>
        public RepositoryItemRestoTextEdit()
        {
            allowNegativNumber = AllowNegativNumberDefault;
            clearValueOnProprtiesChange = ClearValueOnProprtiesChangeDefault;
            selectAllOnEnter = SelectAllOnEnterDefault;
            maxDecimalValue = decimal.Parse(MaxDecimalValueDefault);
            minDecimalValue = decimal.Parse(MinDecimalValueDefault);
            dataType = DataTypeDefault;
            errorCaption = Resources.RepositoryItemRestoTextEditInputError;
            errorMessage = Resources.RepositoryItemRestoTextEditEnteredIncorrectData;
            parser = RestoTextEditBaseParser.Parsers[DataType.Text];
            MaxLength = MaxLengthDefault;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Уникальное имя редактора (требование DevExpress при реализации собственного RepositoryItem)
        /// </summary>
        public override string EditorTypeName
        {
            get { return RestoTextEditName; }
        }

        /// <summary>
        /// Тип данных
        /// </summary>
        [Description("Тип данных"), Category("Айко")]
        [DefaultValue(DataTypeDefault)]
        public DataType DataType
        {
            get { return dataType; }
            set
            {
                dataType = value;
                FireChanged();
            }
        }

        /// <summary>
        /// Допускаются отрицательные значения
        /// </summary>
        [Description("Допускаются отрицательные значения"), Category("Айко")]
        [DefaultValue(AllowNegativNumberDefault)]
        public bool AllowNegativNumber
        {
            get { return allowNegativNumber; }
            set
            {
                allowNegativNumber = value;
                FireChanged();
            }
        }

        /// <summary>
        /// Сброс значения при изменении других свойств
        /// </summary>
        [Description("Сброс значения при других свойств"), Category("Айко")]
        [DefaultValue(ClearValueOnProprtiesChangeDefault)]
        public bool ClearValueOnProprtiesChange
        {
            get { return clearValueOnProprtiesChange; }
            set
            {
                clearValueOnProprtiesChange = value;
                FireChanged();
            }
        }

        /// <summary>
        /// Выделение всего текста при получении фокуса
        /// </summary>
        [Description("Выделение всего текста при получении фокуса"), Category("Айко")]
        [DefaultValue(SelectAllOnEnterDefault)]
        public bool SelectAllOnEnter
        {
            get { return selectAllOnEnter; }
            set
            {
                selectAllOnEnter = value;
                FireChanged();
            }
        }

        /// <summary>
        /// Текст заголовка ошибки
        /// </summary>
        [Description("Текст заголовка ошибки"), Category("Айко")]
        [LocalizedDefaultValue(@"RepositoryItemRestoTextEditInputError", typeof(Resources))]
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

        /// <summary>
        /// Текст ошибки
        /// </summary>
        [Description("Текст ошибки"), Category("Айко")]
        [LocalizedDefaultValue(@"RepositoryItemRestoTextEditEnteredIncorrectData", typeof(Resources))]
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

        /// <summary>
        /// Максимальное значение при вводе дробных чисел
        /// </summary>
        [Description("Максимальное значение при вводе дробных чисел"), Category("Айко")]
        [DefaultValue(typeof(decimal), MaxDecimalValueDefault)]
        public decimal MaxDecimalValue
        {
            get { return maxDecimalValue; }
            set
            {
                maxDecimalValue = value;
                FireChanged();
            }
        }

        /// <summary>
        /// Минимальное значение при вводе дробных чисел
        /// </summary>
        [Description("Минимальное значение при вводе дробных чисел"), Category("Айко")]
        [DefaultValue(typeof(decimal), MinDecimalValueDefault)]
        public decimal MinDecimalValue
        {
            get { return minDecimalValue; }
            set
            {
                minDecimalValue = value;
                FireChanged();
            }
        }

        /// <summary>
        /// Максимальная длина данных
        /// </summary>
        [Description("Максимальная длина данных"), Category("Айко")]
        [DefaultValue(MaxLengthDefault)]
        public override int MaxLength { get; set; }

        /// <summary>
        /// Текущий парсер ввода
        /// </summary>
        [Browsable(false)]
        public RestoTextEditBaseParser Parser
        {
            get { return parser; }
        }

        #endregion

        #region Events

        /// <summary>
        /// Событие "Данные изменены"
        /// </summary>
        public event EventHandler Changed;

        /// <summary>
        /// Событие "Установлены новые свойства"
        /// </summary>
        public event EventHandler PropertiesAssigned;

        #endregion

        #region Methods

        /// <summary>
        /// Регистрация редактора (требования DevExpress при реализации собственного RepositoryItem)
        /// </summary>
        public static void RegisterRestoTextEdit()
        {
            EditorRegistrationInfo.Default.Editors.Add(new EditorClassInfo(
                RestoTextEditName, 
                typeof(RestoTextEdit), 
                typeof(RepositoryItemRestoTextEdit),
                typeof(RestoTextEditViewInfo), 
                new TextEditPainter(), 
                true, 
                EditImageIndexes.TextEdit, 
                typeof(TextEditAccessible)));
        }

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
                if (source == null)
                {
                    return;
                }
                AllowNegativNumber = source.allowNegativNumber;
                MinDecimalValue = source.minDecimalValue;
                MaxDecimalValue = source.maxDecimalValue;
                ClearValueOnProprtiesChange = source.ClearValueOnProprtiesChange;
                DataType = source.dataType;
                SelectAllOnEnter = source.SelectAllOnEnter;
                RefreshParser();
            }
            finally
            {
                if (PropertiesAssigned != null)
                {
                    PropertiesAssigned(this, EventArgs.Empty);
                }
                EndUpdate();
            }
        }

        /// <summary>
        /// Обработка смены парсера
        /// </summary>
        private void RefreshParser()
        {
            if (parser.DataType != DataType)
            {
                parser = RestoTextEditBaseParser.CreateParser(DataType);
            }

            parser.AllowNegativNumber = AllowNegativNumber;
            parser.AllowNullForNumber = AllowNullInput;
            parser.MaxDecimalValue = MaxDecimalValue;
            parser.MinDecimalValue = MinDecimalValue;
            if (DataType == DataType.Decimal)
            {
                var maskProps = parser.GetMask();
                maskProps.EditMask = EditFormat.FormatString;
                Mask.Assign(maskProps);
            }
            else if (DataType != DataType.Text)
            {
                Mask.Assign(parser.GetMask());
            }
        }

        /// <summary>
        /// Генерация события "Свойства изменены"
        /// </summary>
        protected override void FireChanged()
        {
            if (Changed != null)
            {
                Changed(this, EventArgs.Empty);
            }
            base.FireChanged();
        }

        /// <summary>
        /// Генерация события
        /// </summary>
        /// <param name="e"></param>
        protected override void RaiseEditValueChanging(ChangingEventArgs e)
        {
            var args = new ChangingEventArgs(parser.GetValue(e.OldValue), parser.GetValue(e.NewValue));
            base.RaiseEditValueChanging(args);
        }

        /// <summary>
        /// Обработка изменения свойств
        /// </summary>
        protected override void OnPropertiesChanged()
        {
            if (isInUpdate)
            {
                return;
            }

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

        #endregion
    }
}