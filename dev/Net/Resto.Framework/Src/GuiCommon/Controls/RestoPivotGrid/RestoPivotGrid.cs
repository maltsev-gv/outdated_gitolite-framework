using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraPivotGrid.Data;

namespace Resto.Framework.UI.Common
{
    public class RestoPivotGrid : PivotGridControl
    {
        protected override PivotGridViewInfoData CreateData()
        {
            return new RestoPivotGridViewInfoData(this);
        }

        [Category("Resto")]
        [Description("Событие получения уникальных значений поля.")]
        public event EventHandler<PivotGridCustomFieldUniqueValuesEventArgs> CustomFieldUniqueValues;
        protected void OnCustomFieldUniqueValues(PivotGridCustomFieldUniqueValuesEventArgs args)
        {
            var handler = CustomFieldUniqueValues;
            if (handler != null)
                handler(this, args);
        }

        public bool IsCustomFieldUniqueValuesEnabled { get { return CustomFieldUniqueValues != null; } }

        internal object[] GetCustomFieldUniqueValue(PivotGridFieldBase field)
        {
            var args = new PivotGridCustomFieldUniqueValuesEventArgs(field);
            OnCustomFieldUniqueValues(args);
            return args.Values;
        }

        /// <summary>
        /// Возвращает типизированную коллекцию полей.
        /// </summary>
        public virtual IEnumerable<PivotGridField> PivotGridFields
        {
            get { return Fields.Cast<PivotGridField>().ToArray(); }
        }
    }
}
