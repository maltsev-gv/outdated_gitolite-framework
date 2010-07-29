using System.Collections;
using System.Collections.Generic;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Класс для хранения состояние GridView
    /// </summary>
    internal sealed class GridViewState
    {
        /// <summary>
        /// Хэндл активной строки
        /// </summary>
        public int SelectedRowHandle { get; set; }

        /// <summary>
        /// Индекс верхней видимой строки
        /// </summary>
        public int TopRowVisibleIndex { get; set; }

        /// <summary>
        /// Позиция скроллера по X
        /// </summary>
        public int HScrollPosition { get; set; }

        /// <summary>
        /// Индекс активной колонки 
        /// </summary>
        public int SelectedColumnIndex { get; set; }

        /// <summary>
        /// Активный объект источника данных
        /// </summary>
        public object CurrentObject { get; set; }

        /// <summary>
        /// Предыдущий объект источника данных
        /// </summary>
        public object PrevObject { get; set; }

        /// <summary>
        /// Следующий объект источника данных
        /// </summary>
        public object NextObject { get; set; }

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

        private IList dataSource;

        /// <summary>
        /// Обьект источник данных
        /// </summary>
        public IList DataSource
        {
            get { return dataSource; }
            set
            {
                dataSource = new ArrayList();
                if (value == null)
                {
                    return;
                }
                foreach (var o in value)
                {
                    dataSource.Add(o);
                }
            }
        }
    }

}