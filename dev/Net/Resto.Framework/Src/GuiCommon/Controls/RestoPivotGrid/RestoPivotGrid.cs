using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraPivotGrid.Data;

namespace Resto.Framework.UI.Common
{
    public class RestoPivotGrid : PivotGridControl
    {
        /// <summary>
        /// Возвращает типизированную коллекцию полей.
        /// </summary>
        public virtual PivotGridField[] PivotGridFields
        {
            get { return Fields.Cast<PivotGridField>().ToArray(); }
        }

        public bool IsCustomFieldUniqueValuesEnabled { get { return CustomFieldUniqueValues != null; } }

        #region Overriden members

        protected override PivotGridViewInfoData CreateData()
        {
            return new RestoPivotGridViewInfoData(this);
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {            
            Keys key = keyData & (~Keys.Modifiers);
            Keys modifier = keyData & Keys.Modifiers;

            if (key == Keys.Tab)
            {
                if (VisualItems.ColumnCount == FocusedCell.X + 1 && VisualItems.RowCount == FocusedCell.Y + 1 && modifier != Keys.Shift)
                {
                    return Parent.SelectNextControl(this, true, true, true, true);
                }
                if (FocusedCell.X == 0 && FocusedCell.Y == 0 && modifier == Keys.Shift)
                {
                    return Parent.SelectNextControl(this, false, true, true, true);
                }
                return false;
            }
            return base.ProcessDialogKey(keyData);
        }

        #endregion Overriden members

        [Category("Resto")]
        [Description("Событие получения уникальных значений поля.")]
        public event EventHandler<PivotGridCustomFieldUniqueValuesEventArgs> CustomFieldUniqueValues;
        protected void OnCustomFieldUniqueValues(PivotGridCustomFieldUniqueValuesEventArgs args)
        {
            var handler = CustomFieldUniqueValues;
            if (handler != null)
                handler(this, args);
        }        

        internal object[] GetCustomFieldUniqueValue(PivotGridFieldBase field)
        {
            var args = new PivotGridCustomFieldUniqueValuesEventArgs(field);
            OnCustomFieldUniqueValues(args);
            return args.Values;
        }
    }
}
