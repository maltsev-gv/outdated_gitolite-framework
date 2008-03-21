using System.Collections.Generic;

using DevExpress.XtraGrid.Views.Grid;

namespace Resto.Framework.UI.Common.ExcelExport
{
    /// <summary>
    /// Описатель параметров экспорта одного куска строк грида
    /// </summary>
    internal sealed class ExportPageDescriptor
    {
        private readonly List<int> headerRows = new List<int>();
        /// <summary>
        /// Строки, которые должны быть размещены вверху таблицы.
        /// Для режима без группировки - одна строка, с группировкой - несколько
        /// </summary>
        public List<int> HeaderRows
        {
            get { return headerRows; }
        }

        /// <summary>
        /// Строка с которой нужно начинать выделение группы, в случае, если группа не поместилась
        /// в одном куске
        /// </summary>
        public int FirstRow { get; set; }

        /// <summary>
        /// Последняя строка (для случая с группировкой может быть только строкой данных)
        /// </summary>
        public int EndRow { get; set; }

        /// <summary>
        /// Выделить строки грида в соответствии с внутренним состоянием
        /// </summary>
        /// <param name="view">GridView</param>
        internal void SelectRows(GridView view)
        {
            // выделяем строки одним куском
            view.SelectRange(
                FirstRow,
                EndRow);
        }

    }

}