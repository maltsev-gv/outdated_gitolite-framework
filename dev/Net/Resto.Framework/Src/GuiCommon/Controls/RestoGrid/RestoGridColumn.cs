using DevExpress.XtraGrid.Columns;
using System.ComponentModel;

namespace Resto.Framework.UI.Common
{

    public class RestoGridColumn : GridColumn, IRestoGridClipboardColumn
    {
        private bool allowCopy = true;
        private bool allowPaste = true;

        [Category("Resto properties")]
        public string BoundedDataId { get; set; }

        [DefaultValue(true)]
        [Category("Resto properties")]
        public bool AllowCopy
        {
            get
            {
                return allowCopy;
            }
            set
            {
                allowCopy = value;
            }
        }

        [DefaultValue(true)]
        [Category("Resto properties")]
        public bool AllowPaste
        {
            get
            {
                return allowPaste;
            }
            set
            {
                allowPaste = value;
            }
        }

        public GridColumn Column
        {
            get
            {
                return this;
            }
        }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
                return true;
            var gridColumn = obj as GridColumn;
            return gridColumn != null && gridColumn.Name == Name;
        }

        public override int GetHashCode()
        {
            return Name.GetHashCode();
        }
    }
}
