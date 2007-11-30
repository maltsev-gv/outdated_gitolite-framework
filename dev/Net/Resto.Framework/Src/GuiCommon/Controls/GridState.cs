using System.Collections.Generic;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Класс для хранения состояние GridView
    /// </summary>
    internal sealed class GridState
    {
        private int selectedRowHandle;
        /// <summary>
        /// Хэндл активной строки
        /// </summary>
        public int SelectedRowHandle
        {
            get { return selectedRowHandle; }
            set { selectedRowHandle = value; }
        }

        private int topRowVisibleIndex;
        /// <summary>
        /// Индекс верхней видимой строки
        /// </summary>
        public int TopRowVisibleIndex
        {
            get { return topRowVisibleIndex; }
            set { topRowVisibleIndex = value; }
        }

        private int hScrollPosition;
        /// <summary>
        /// Позиция скроллера по X
        /// </summary>
        public int HScrollPosition
        {
            get { return hScrollPosition; }
            set { hScrollPosition = value; }
        }

        private int selectedColumnIndex;
        /// <summary>
        /// Индекс активной колонки 
        /// </summary>
        public int SelectedColumnIndex
        {
            get { return selectedColumnIndex; }
            set { selectedColumnIndex = value; }
        }
        
        private object currentObject;
        /// <summary>
        /// Активный объект источника данных
        /// </summary>
        public object CurrentObject
        {
            get { return currentObject; }
            set { currentObject = value; }
        }

        private object prevObject;
        /// <summary>
        /// Предыдущий объект источника данных
        /// </summary>
        public object PrevObject
        {
            get { return prevObject; }
            set { prevObject = value; }
        }

        private object nextObject;
        /// <summary>
        /// Следующий объект источника данных
        /// </summary>
        public object NextObject
        {
            get { return nextObject; }
            set { nextObject = value; }
        }

        /*private Dictionary<GridColumn, int> groupedColumns = new Dictionary<GridColumn, int>();
        public Dictionary<GridColumn, int> GroupedColumns
        {
            get { return groupedColumns; }
        }*/

        private readonly List<int> expandedGroupedRowsHandles = new List<int>();
        /// <summary>
        /// Хэндлы раскрытых строк-группировок
        /// </summary>
        public List<int> ExpandedGroupedRowsHandles
        {
            get { return expandedGroupedRowsHandles; }
        }

    }

}