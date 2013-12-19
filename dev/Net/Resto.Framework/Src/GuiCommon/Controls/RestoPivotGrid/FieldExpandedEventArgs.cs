using System;
using DevExpress.XtraPivotGrid;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Класс содержит информацию об аргументах при нажатии Expand/Collapse All.
    /// <see cref="http://www.devexpress.com/Support/Center/Example/Details/E281"/>.
    /// </summary>
    public class FieldExpandedEventArgs : EventArgs
    {
        readonly PivotGridField field;
        readonly bool expanded;

        public FieldExpandedEventArgs(PivotGridField field, bool expanded)
        {
            this.field = field;
            this.expanded = expanded;
        }

        public PivotGridField Field { get { return field; } }
        public bool Expanded { get { return expanded; } }
    }
}
