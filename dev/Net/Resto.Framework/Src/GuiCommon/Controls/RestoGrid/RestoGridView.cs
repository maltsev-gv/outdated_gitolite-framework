using System;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.Data;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace Resto.Framework.UI.Common
{    
    [DesignTimeVisible(false), ToolboxItem(false)]
    public class RestoGridView : GridView
    {
        public static string GROUP_PANEL_TEXT_DEFAULT = "Перетащите сюда заголовки столбцов, по которым необходимо сгруппировать данные";

        private readonly GridStateSaver stateSaver = new GridStateSaver();
        private bool allowCopy = false;
        private bool allowPaste = false;
        private bool allowCut = false;

        [Browsable(true)]
        public bool AllowCut
        {
            get { return allowCut; }
            set { allowCut = value; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public GetActualObjectDelegate OnGetActualObject
        {
            get { return stateSaver.OnGetActualObject; }
            set { stateSaver.OnGetActualObject = value; }
        }


        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public GridColumnSortInfo[] IdColumns { get; set; }

        [Browsable(true)]
        public bool AllowCopy
        {
            get { return allowCopy; }
            set { allowCopy = value; }
        }

        [Browsable(true)]
        public bool AllowPaste
        {
            get { return allowPaste; }
            set { allowPaste = value; }
        }

        public RestoGridView()
        {
            EndSorting += RestoGridView_EndSorting;
            EndGrouping +=RestoGridView_EndGrouping;
            StartGrouping += RestoGridView_StartGrouping;
        }

        /// <summary>
        /// Добавляет сортировку по идентификацонным колонкам
        /// </summary>
        private void AdditionalSort()
        {
            if (IdColumns == null)
                return;

            if (IdColumns.Length > 0)
            {
                foreach (GridColumnSortInfo idColumn in IdColumns)
                {
                    if (!SortedColumns.Contains(idColumn.Column))
                    {
                        SortInfo.Add(idColumn.Column, idColumn.SortOrder != ColumnSortOrder.None ?
                            idColumn.SortOrder : ColumnSortOrder.Ascending);
                    }
                }
            }
        }

        protected override GridColumnCollection CreateColumnCollection()
        {
            return new RestoGridColumnCollection(this);
        }

        public void SetIdColumns(List<GridColumnSortInfo> list)
        {
            IdColumns = list.ToArray();
            AdditionalSort();
        }

        public void SetCurrencyName(string findPattern, string currencyName)
        {
            foreach (GridColumn column in Columns)
            {
                if (!String.IsNullOrEmpty(column.Caption) && column.Caption.Contains(findPattern))
                {
                    column.Caption = String.Format(column.Caption, currencyName);
                }
            }
        }

        void RestoGridView_StartGrouping(object sender, EventArgs e)
        {
            //BeginDataUpdate();
        }

        void RestoGridView_EndGrouping(object sender, EventArgs e)
        {
            //EndDataUpdate();
        }

        void RestoGridView_EndSorting(object sender, EventArgs e)
        {
            // Если указана дополнительная сортировка - применяем
            if (IdColumns != null)
            {
                AdditionalSort();
            }
        }

        public override void BeginDataUpdate()
        {
            base.BeginDataUpdate();
            var grid = GridControl as RestoGrid;
            if (grid != null)
            {
                stateSaver.SaveState(this);
            }
        }

        protected override void EndDataUpdateCore(bool sortOnly)
        {
            base.EndDataUpdateCore(sortOnly);
            if (!sortOnly)
            {
                var grid = GridControl as RestoGrid;
                if (grid != null)
                {
                    AdditionalSort();
                    stateSaver.RestoreState(this);
                }
            }
        }

        protected override void RaiseCustomDrawCell(DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if(e.CellValue != null && !string.IsNullOrEmpty(e.CellValue.ToString()) && string.IsNullOrEmpty(e.DisplayText))
            {
                // временное решение в рамках RMS-16564
                // причина - если комплишен не содержит объект, Грид не выводит информацию о нём, даже если объект есть в DataSource.
                e.DisplayText = e.CellValue.ToString();
            }
            base.RaiseCustomDrawCell(e);
        }

        internal new void SetGridControl(DevExpress.XtraGrid.GridControl grid)
        {
            base.SetGridControl(grid);
        }
    }
}