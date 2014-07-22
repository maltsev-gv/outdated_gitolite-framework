using System;
using System.ComponentModel;

using DevExpress.Accessibility;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraEditors.Registrator;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;

using Resto.Framework.Properties;
using Resto.Framework.UI.Common;

namespace Resto.Framework.Src.GuiCommon.Controls.RestoTextEdit
{
    [UserRepositoryItem("RegisterRestoTextEdit")]
    public class RepositoryItemRestoTextEdit : RepositoryItemTextEdit
    {
        public const string RestoTextEditName = "RestoTextEdit";

        public event EventHandler Changed;

        public event EventHandler PropertiesAssigned;

        private bool isInUpdate;

        private bool allowNegativNumber = true;
        private DataType dataType = DataType.Text;

        private string errorCaption = Resources.RepositoryItemRestoTextEditInputError;
        private string errorMessage = Resources.RepositoryItemRestoTextEditEnteredIncorrectData;

        private decimal maxDecimalValue = 100000000;
        private decimal minDecimalValue = -100000000;

        private bool selectAllOnEnter = true;

        private bool clearValueOnProprtiesChange;

        private RestoTextEditBaseParser parser = RestoTextEditBaseParser.Parsers[DataType.Text];

        public static void RegisterRestoTextEdit()
        {
            EditorRegistrationInfo.Default.Editors.Add(new EditorClassInfo(RestoTextEditName, typeof(UI.Common.RestoTextEdit), typeof(RepositoryItemRestoTextEdit), typeof(TextEditViewInfo), new TextEditPainter(), true, EditImageIndexes.TextEdit
                , typeof(TextEditAccessible)));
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
            parser.AllowNullForNumber = AllowNullInput;
            parser.MaxDecimalValue = MaxDecimalValue;
            parser.MinDecimalValue = MinDecimalValue;
            if (DataType == DataType.Decimal)
            {
                var maskProps = parser.GetMask();
                maskProps.EditMask = Properties.EditFormat.FormatString;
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
            var args = new ChangingEventArgs(parser.GetValue(e.OldValue), parser.GetValue(e.NewValue));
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
}
