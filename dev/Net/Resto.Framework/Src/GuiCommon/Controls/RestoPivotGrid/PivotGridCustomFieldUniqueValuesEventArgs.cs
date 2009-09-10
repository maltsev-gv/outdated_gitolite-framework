using System;
using DevExpress.XtraPivotGrid;

namespace Resto.Framework.UI.Common
{
    public class PivotGridCustomFieldUniqueValuesEventArgs : EventArgs
    {
        private readonly PivotGridFieldBase field;

        public PivotGridCustomFieldUniqueValuesEventArgs(PivotGridFieldBase field)
        {
            this.field = field;
        }

        public virtual PivotGridFieldBase Field
        {
            get { return field; }
        }
        public virtual object[] Values { get; set; }
    }
}