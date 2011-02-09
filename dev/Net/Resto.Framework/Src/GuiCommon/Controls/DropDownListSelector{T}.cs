using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    [ToolboxItem(false)]
    public class DropDownListSelector<T> : DropDownListSelector
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IList<T> SelectedItems
        {
            get { return new GenericListWrapper<T>(SelectedData); }
            set { SelectedData = (IList)value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IList<T> Items
        {
            get { return new GenericListWrapper<T>(Data); }
            set { Data = (IList)value; }
        }
    }
}
