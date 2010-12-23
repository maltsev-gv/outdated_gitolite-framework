using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Resto.Framework.UI.Common
{
    [ToolboxItem(false)]
    public class DropDownListSelector<T> : DropDownListSelector
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IList<T> SelectedItems
        {
            get { return SelectedData.Cast<T>().ToList(); }
            set { SelectedData = (IList)value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IList<T> Items
        {
            get { return Data.Cast<T>().ToList(); }
            set { Data = (IList)value; }
        }
    }
}
