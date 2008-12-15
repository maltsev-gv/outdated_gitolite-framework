using System;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.Data;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using System.Linq;

namespace Resto.Framework.UI.Common
{
    [DesignTimeVisible(false), ToolboxItem(false)]
    public class RestoGridView : GridView
    {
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

        /// <summary>
        /// Устанавливает заголовок и tooltip колонки, с учётом текущей настройки валюты в системе.
        /// </summary>
        /// <param name="fieldName">имя поля, текущей колонки</param>
        /// <param name="mainUnit">имя валюты</param>
        public void SetCurrencyCaption(string fieldName, string mainUnit)
        {            
            if(Columns.ColumnByFieldName(fieldName)!= null)
            {
                Columns[fieldName].Caption = String.Format(Columns[fieldName].Caption, mainUnit);

                if (!string.IsNullOrEmpty(Columns[fieldName].ToolTip))
                {
                    Columns[fieldName].ToolTip = String.Format(Columns[fieldName].ToolTip, mainUnit);   
                }
            }
        }

        /// <summary>
        /// Сравнивает два объекта.
        /// </summary>
        /// <param name="val1"></param>
        /// <param name="val2"></param>
        /// <returns></returns>
        public int CompareValues(object val1, object val2)
        {
            int res;

            try
            {                
                var num1String = (string) val1;
                var num2String = (string) val2;

                int num1, num2;
                /// сравнение целых чисел
                if (int.TryParse(num1String, out num1) && int.TryParse(num2String, out num2))
                {
                    res = num1.CompareTo(num2);
                }
                /// сравнение строк
                else if (!string.IsNullOrEmpty(num1String) && !string.IsNullOrEmpty(num2String))
                {
                    res = num1String.CompareTo(num2String);
                }
                /// если одно из значений равно null
                else
                {
                    res = string.IsNullOrEmpty(num1String) ? -1 : 1;
                }
            }
            catch(Exception)
            {
                res = -1;
            }
            return res;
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

        internal new void SetGridControl(DevExpress.XtraGrid.GridControl grid)
        {
            base.SetGridControl(grid);
        }
    }
}