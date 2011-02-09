using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Обобщённая обёртка над <see cref="DropDownListSelector"/> для строгой типизации.
    /// </summary>
    /// <typeparam name="T">Тип элементов списка.</typeparam>
    [ToolboxItem(false)]
    public class DropDownListSelector<T> : DropDownListSelector
    {
        /// <summary>
        /// Обобщённая обёртка над <see cref="DropDownListSelector.SelectedData"/> для строгой типизации.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IList<T> SelectedItems
        {
            get { return new GenericListWrapper<T>(SelectedData); }
            set { SelectedData = (IList)value; }
        }

        /// <summary>
        /// Обобщённая обёртка над <see cref="DropDownListSelector.Data"/> для строгой типизации.
        /// </summary>        
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IList<T> Items
        {
            get { return new GenericListWrapper<T>(Data); }
            set { Data = (IList)value; }
        }
    }
}
