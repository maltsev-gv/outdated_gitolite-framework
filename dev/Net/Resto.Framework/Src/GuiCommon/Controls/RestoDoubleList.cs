using System;
using System.Drawing;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using System.ComponentModel;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using Resto.Framework.Common;
using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common
{
    public delegate void DoubleListChanged();

    public partial class RestoDoubleList : XtraUserControl
    {
        #region Data Members

        private ICompletionDataModel dataModel = null;
        private readonly List<Record> listFrom = new List<Record>();
        private readonly List<Record> listTo = new List<Record>();
        private bool showFromFilter = true;
        private bool showToFilter = true;
        private string firstFieldName = Resources.RestoDoubleListName;
        private readonly EventHandler textFromChangedEventHandler = null;
        private readonly EventHandler textToChangedEventHandler = null;
        private CompletionSortOrder firstColumnSortOrder = CompletionSortOrder.NONE;
        private CompletionValueType firstColumnValueType = CompletionValueType.NONE;

        #endregion

        #region Events

        public event DoubleListChanged OnListChanged;

        #endregion

        #region Constructors

        public RestoDoubleList()
        {
            InitializeComponent();

            textFromChangedEventHandler = teFilterFrom_EditValueChanged;
            teFilterFrom.TextChanged += textFromChangedEventHandler;

            textToChangedEventHandler = teFilterTo_EditValueChanged;
            teFilterTo.TextChanged += textToChangedEventHandler;

            gvFirst.CustomUnboundColumnData += gvFirst_CustomUnboundColumnData;
            gvSecond.CustomUnboundColumnData += gvSecond_CustomUnboundColumnData;
            gvFirst.CustomColumnSort += gvFirst_CustomColumnSort;
            gvSecond.CustomColumnSort += gvSecond_CustomColumnSort;

            gridFrom.UpdateSettings();
            gridTo.UpdateSettings();
        }

        #endregion

        #region Properties

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ICompletionDataModel DataModel
        {
            set
            {
                this.dataModel = value;
                this.dataModel.OnDataChanged += _dataModel_OnDataChanged;

                FillData();
            }
        }

        public bool ShowFromFilter
        {
            get { return this.showFromFilter; }
            set
            {
                this.showFromFilter = value;
                HideShowFilters();
            }
        }

        public bool ShowToFilter
        {
            get { return this.showToFilter; }
            set
            {
                this.showToFilter = value;
                HideShowFilters();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IList SelectedItems
        {
            set
            {
                this.listTo.Clear();

                if (value != null)
                {
                    foreach (object o in value)
                    {
                        this.listTo.Add(new Record(o, this.dataModel.StringHandler));
                    }
                }

                FillData();
            }
            get
            {
                IList list = new ArrayList();
                foreach (Record record in this.listTo)
                {
                    list.Add(record.Data);
                }
                return list;
            }
        }

        [Localizable(true)]
        public string FirstFieldName
        {
            get { return this.firstFieldName; }
            set { this.firstFieldName = value; }
        }

        public CompletionSortOrder FirstColumnSortOrder
        {
            get { return this.firstColumnSortOrder; }
            set { this.firstColumnSortOrder = value; }
        }

        public CompletionValueType FirstColumnValueType
        {
            get { return this.firstColumnValueType; }
            set { this.firstColumnValueType = value; }
        }

        #endregion

        #region Event Handlers

        private void gvSecond_CustomColumnSort(object sender, CustomColumnSortEventArgs e)
        {
            SortRows(ref e);
        }

        private void gvFirst_CustomColumnSort(object sender, CustomColumnSortEventArgs e)
        {
            SortRows(ref e);
        }

        private void gvSecond_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (e.IsGetData)
            {
                GetUnboundData(ref e, this.listTo);
            }
        }

        private void gvFirst_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (e.IsGetData)
            {
                GetUnboundData(ref e, this.listFrom);
            }
        }

        private void _dataModel_OnDataChanged()
        {
            FillData();
        }

        private void sbAdd_Click(object sender, EventArgs e)
        {
            AddSelectedRecord();
        }

        private void sbRemove_Click(object sender, EventArgs e)
        {
            RemoveSelectedRecord();
        }

        private void sbAddAll_Click(object sender, EventArgs e)
        {
            List<Record> ItemsToMove = new List<Record>();

            for (int i = 0; i < this.listFrom.Count; i++)
            {
                Record record = this.listFrom[i];

                int rowHandle = gvFirst.GetRowHandle(i);
                if (rowHandle >= 0)
                {
                    ItemsToMove.Add(record);
                }
            }

            this.listTo.AddRange(ItemsToMove);

            foreach (Record record in ItemsToMove)
            {
                this.listFrom.Remove(record);
            }

            gvFirst.RefreshData();
            gvSecond.RefreshData();

            if (OnListChanged != null)
            {
                OnListChanged();
            }
        }

        private void sbRemoveAll_Click(object sender, EventArgs e)
        {
            List<Record> ItemsToMove = new List<Record>();

            for (int i = 0; i < this.listTo.Count; i++)
            {
                Record record = this.listTo[i];

                int rowHandle = gvSecond.GetRowHandle(i);
                if (rowHandle >= 0)
                {
                    ItemsToMove.Add(record);
                }
            }

            this.listFrom.AddRange(ItemsToMove);

            foreach (Record record in ItemsToMove)
            {
                this.listTo.Remove(record);
            
            }
            gvFirst.RefreshData();
            gvSecond.RefreshData();

            if (OnListChanged != null)
            {
                OnListChanged();
            }
        }

        private void teFilterFrom_EditValueChanged(object sender, EventArgs e)
        {
            teFilterFrom.TextChanged -= textFromChangedEventHandler;

            try
            {
                gvFirst.ActiveFilter.BeginUpdate();

                gvFirst.ActiveFilter.Clear();

                if (teFilterFrom.Text != "")
                {
                    string filter = "[name] LIKE '%" + teFilterFrom.Text + "%'";

                    for (int i = 0; i < Record.Columns.Count; i++)
                    {
                        filter += "OR [Field" + i + "] LIKE '%" + teFilterFrom.Text + "%'";
                    }

                    gvFirst.ActiveFilter.Add(
                        gvFirst.Columns[0],
                        new ColumnFilterInfo(filter));
                }

                gvFirst.ActiveFilter.EndUpdate();

                if ((teFilterFrom.Text != String.Empty) && (0 == gvFirst.DataRowCount))
                {
                    teFilterFrom.BackColor = GuiUtil.ErrorBackColor;
                }
                else
                {
                    teFilterFrom.BackColor = SystemColors.Window;
                }
            }
            finally
            {
                teFilterFrom.TextChanged += textFromChangedEventHandler;
            }
        }

        private void sbFilterFromClear_Click(object sender, EventArgs e)
        {
            teFilterFrom.Text = "";
        }

        private void teFilterTo_EditValueChanged(object sender, EventArgs e)
        {
            teFilterTo.TextChanged -= textToChangedEventHandler;

            try
            {
                gvSecond.ActiveFilter.BeginUpdate();

                gvSecond.ActiveFilter.Clear();

                if (teFilterTo.Text != "")
                {
                    string filter = "[name] LIKE '%" + teFilterTo.Text + "%'";
                    for (int i = 0; i < Record.Columns.Count; i++)
                    {
                        filter += "OR [Field" + i + "] LIKE '%" + teFilterTo.Text + "%'";
                    }

                    gvSecond.ActiveFilter.Add(
                        gvSecond.Columns[0],
                        new ColumnFilterInfo(filter));
                }

                gvSecond.ActiveFilter.EndUpdate();

                if ((teFilterTo.Text != String.Empty) && (0 == gvSecond.DataRowCount))
                {
                    teFilterTo.BackColor = GuiUtil.ErrorBackColor;
                }
                else
                {
                    teFilterTo.BackColor = SystemColors.Window;
                }
            }
            finally
            {
                teFilterTo.TextChanged += textToChangedEventHandler;
            }
        }

        private void sbFilterToClear_Click(object sender, EventArgs e)
        {
            teFilterTo.Text = "";
        }

        private void gridFrom_DoubleClick(object sender, EventArgs e)
        {
            GridHitInfo hit = gvFirst.CalcHitInfo(((Control)sender).PointToClient(MousePosition));
            if (hit.InRowCell && hit.Column.AbsoluteIndex >= 0)
            {
                AddSelectedRecord();
            }
        }

        private void gridTo_DoubleClick(object sender, EventArgs e)
        {
            GridHitInfo hit = gvSecond.CalcHitInfo(((Control)sender).PointToClient(MousePosition));
            if (hit.InRowCell && hit.Column.AbsoluteIndex >= 0)
            {
                RemoveSelectedRecord();
            }
        }

        #endregion Event Handlers

        #region Implementation

        private void SortRows(ref CustomColumnSortEventArgs e)
        {
            CompletionValueType valueType = e.Column.VisibleIndex == 0
                                                ? this.firstColumnValueType
                                                : Record.Columns[e.Column.VisibleIndex - 1].ValueType;
            switch (valueType)
            {
                case CompletionValueType.DECIMAL:
                    Decimal dvalue1 = e.Value1 is Decimal ? (Decimal) e.Value1 : Decimal.Parse((string) e.Value1);
                    Decimal dvalue2 = e.Value2 is Decimal ? (Decimal) e.Value2 : Decimal.Parse((string) e.Value2);
                    e.Result = dvalue1 == dvalue2 ? 0 : (dvalue1 < dvalue2 ? -1 : 1);
                    e.Handled = true;
                    break;

                case CompletionValueType.INT:
                    int ivalue1 = e.Value1 is int ? (int) e.Value1 : int.Parse((string) e.Value1);
                    int ivalue2 = e.Value2 is int ? (int) e.Value2 : int.Parse((string) e.Value2);
                    e.Result = ivalue1 == ivalue2 ? 0 : (ivalue1 < ivalue2 ? -1 : 1);
                    e.Handled = true;
                    break;

                case CompletionValueType.DATE:
                    DateTime value1 = e.Value1 is DateTime ? (DateTime)e.Value1 : DateTime.Parse((string)e.Value1);
                    DateTime value2 = e.Value2 is DateTime ? (DateTime)e.Value2 : DateTime.Parse((string)e.Value2);
                    e.Result = value1 == value2 ? 0 : (value1 < value2 ? -1 : 1);
                    e.Handled = true;
                    break;

                case CompletionValueType.DATETIME:
                    e.Handled = false;
                    break;

                case CompletionValueType.STRING:
                    e.Handled = false;
                    break;

                case CompletionValueType.NONE:
                    e.Handled = false;
                    break;
            }
        }

        private void GetUnboundData(ref CustomColumnDataEventArgs e, IList<Record> list)
        {
            CompletionValueType valueType;
            if (e.Column.VisibleIndex == 0)
            {
                e.Value = list[e.ListSourceRowIndex].name;
                valueType = this.firstColumnValueType;
            }
            else
            {
                e.Value = Record.Columns[e.Column.VisibleIndex - 1].GetText(list[e.ListSourceRowIndex].Data);
                valueType = Record.Columns[e.Column.VisibleIndex - 1].ValueType;
            }

            // Для value-типов
            if (valueType == CompletionValueType.DATE
                || valueType == CompletionValueType.DATETIME
                || valueType == CompletionValueType.DECIMAL
                || valueType == CompletionValueType.INT)
            {
                // делаем обработку null-значений
                if (string.IsNullOrEmpty((string)e.Value))
                {
                    e.Value = null;
                }
                else
                {
                    switch (valueType)
                    {
                        case CompletionValueType.DECIMAL:
                            e.Value = Decimal.Parse((string)e.Value);
                            break;

                        case CompletionValueType.INT:
                            e.Value = Int32.Parse((string)e.Value);
                            break;

                        case CompletionValueType.DATE:
                            e.Value = DateTime.Parse((string)e.Value);
                            break;

                        case CompletionValueType.DATETIME:
                            e.Value = DateTime.Parse((string)e.Value);
                            break;
                    }
                }
            }
        }

        private void HideShowFilters()
        {
            if (this.showFromFilter)
            {
                labelControl1.Visible = true;
                teFilterFrom.Visible = true;
                sbFilterFromClear.Visible = true;
            }
            else
            {
                labelControl1.Visible = false;
                teFilterFrom.Visible = false;
                sbFilterFromClear.Visible = false;
            }

            if (this.showToFilter)
            {
                labelControl2.Visible = true;
                teFilterTo.Visible = true;
                sbFilterToClear.Visible = true;
            }
            else
            {
                labelControl2.Visible = false;
                teFilterTo.Visible = false;
                sbFilterToClear.Visible = false;
            }

            if (this.showFromFilter || this.showToFilter)
            {
                tableLayoutPanel1.SetRowSpan(gridFrom, 6);
                tableLayoutPanel1.SetRowSpan(gridTo, 6);
            }
            else
            {
                tableLayoutPanel1.SetRowSpan(gridFrom, 7);
                tableLayoutPanel1.SetRowSpan(gridTo, 7);
            }
        }

        private void FillData()
        {
            gridFrom.DataSource = null;
            gridTo.DataSource = null;

            this.listFrom.Clear();

            if (this.dataModel == null) return;

            Record.Columns = this.dataModel.Columns;
            foreach (object o in this.dataModel.Data)
            {
                bool add = true;

                foreach (CompletionDataFilter filter in this.dataModel.SoftFilters)
                {
                    if (!filter.IsIncluded(o)) add = false;
                }

                if (add)
                {
                    this.listFrom.Add(new Record(o, this.dataModel.StringHandler));
                }
            }

            if (this.listTo != null)
            {
                foreach (Record record in this.listTo)
                {
                    if (this.listFrom.Contains(record))
                    {
                        this.listFrom.Remove(record);
                    }
                }
            }

            ((ISupportInitialize) (gridFrom)).BeginInit();
            ((ISupportInitialize) (gridTo)).BeginInit();
            ((ISupportInitialize) (gvFirst)).BeginInit();
            ((ISupportInitialize) (gvSecond)).BeginInit();

            gvFirst.Columns.Clear();
            gvSecond.Columns.Clear();

            gvFirst.Columns.Add(CreateColumn(
                this.firstFieldName,
                0,
                "name",
                this.firstColumnSortOrder,
                this.firstColumnValueType));

            gvSecond.Columns.Add(CreateColumn(
                this.firstFieldName,
                0,
                "name",
                this.firstColumnSortOrder,
                this.firstColumnValueType));

            for (int i = 0; i < this.dataModel.Columns.Count; i++)
            {
                gvFirst.Columns.Add(CreateColumn(this.dataModel.Columns[i], i + 1));
            }

            for (int i = 0; i < this.dataModel.Columns.Count; i++)
            {
                gvSecond.Columns.Add(CreateColumn(this.dataModel.Columns[i], i + 1));
            }

            //gvFirst.SortInfo.ClearAndAddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[]{
            //                                                                                          new DevExpress.XtraGrid.Columns.GridColumnSortInfo(gvFirst.Columns[0],
            //                                                                                                                                             DevExpress.Data.ColumnSortOrder.Ascending)
            //                                                                                      });


            //gvSecond.SortInfo.ClearAndAddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[]{
            //                                                                                           new DevExpress.XtraGrid.Columns.GridColumnSortInfo(gvSecond.Columns[0],

            //                                                                                                      DevExpress.Data.ColumnSortOrder.Ascending)
            //                                                                                       });

            ((ISupportInitialize) (gridFrom)).EndInit();
            ((ISupportInitialize) (gridTo)).EndInit();
            ((ISupportInitialize) (gvFirst)).EndInit();
            ((ISupportInitialize) (gvSecond)).EndInit();


            gridFrom.DataSource = this.listFrom;
            gridTo.DataSource = this.listTo;

            gvFirst.RefreshData();
            gvSecond.RefreshData();

            gridFrom.Refresh();
            gridTo.Refresh();
        }

        private static GridColumn CreateColumn(CompletionColumn complitionColumn, int id)
        {
            GridColumn column = CreateColumn(
                complitionColumn.Name,
                id,
                "",
                complitionColumn.SortOrder,
                complitionColumn.ValueType);

            return column;
        }

        private static GridColumn CreateColumn(
            string name,
            int id,
            string fieldname,
            CompletionSortOrder sortOrder,
            CompletionValueType valueType)
        {
            GridColumn column = new GridColumn();
            if (sortOrder != CompletionSortOrder.NONE)
            {
                column.SortIndex = id;
                column.SortMode = ColumnSortMode.Custom;
                column.SortOrder = sortOrder == CompletionSortOrder.ASC
                                     ? ColumnSortOrder.Ascending
                                     : ColumnSortOrder.Descending;
            }

            if (fieldname != "")
            {
                column.FieldName = fieldname;
            }
            else
            {
                column.FieldName = "Field" + (id - 1);
            }

            column.UnboundType = UnboundColumnType.String;
            switch (valueType)
            {
                case CompletionValueType.DECIMAL:
                    //clmn.DisplayFormat.FormatType = FormatType.Numeric;
                    //clmn.DisplayFormat.FormatString = "f2";
                    column.UnboundType = UnboundColumnType.Decimal;
                    break;

                case CompletionValueType.INT:
                    //clmn.DisplayFormat.FormatType = FormatType.Numeric;
                    //clmn.DisplayFormat.FormatString = "f2";
                    column.UnboundType = UnboundColumnType.Integer;
                    break;

                case CompletionValueType.DATE:
                    column.DisplayFormat.FormatType = FormatType.DateTime;
                    column.DisplayFormat.FormatString = "dd.MM.yy";
                    column.UnboundType = UnboundColumnType.DateTime;
                    break;

                case CompletionValueType.DATETIME:
                    column.DisplayFormat.FormatType = FormatType.DateTime;
                    //clmn.DisplayFormat.FormatString = "f2";
                    column.UnboundType = UnboundColumnType.DateTime;
                    break;

                case CompletionValueType.STRING:
                    break;

                case CompletionValueType.NONE:
                    break;
            }

            column.Name = name;
            column.Caption = name;
            column.Visible = true;
            column.OptionsColumn.AllowEdit = false;
            column.VisibleIndex = id;

            return column;
        }

        private void AddSelectedRecord()
        {
            if (gvFirst.FocusedRowHandle >= 0)
            {
                gvFirst.BeginUpdate();

                int focusedRow = gvFirst.FocusedRowHandle;
                int d = focusedRow - gvFirst.TopRowIndex;

                Record o = this.listFrom[gvFirst.GetDataSourceRowIndex(focusedRow)];

                AddRecord(o);

                if (this.listFrom.Count > 0)
                {
                    gvFirst.FocusedRowHandle = focusedRow;
                }

                bool focusedRowVisible = !(gvFirst.IsRowVisible(gvFirst.FocusedRowHandle) == RowVisibleState.Hidden);
                if (focusedRowVisible)
                {
                    gvFirst.TopRowIndex = gvFirst.FocusedRowHandle - d;
                }

                gvFirst.EndUpdate();
            }
        }

        private void AddRecord(Record o)
        {
            this.listTo.Add(o);
            this.listFrom.Remove(o);

            gvFirst.RefreshData();
            gvSecond.RefreshData();

            gvFirst.LayoutChanged();

            if (OnListChanged != null)
            {
                OnListChanged();
            }
        }

        private void RemoveSelectedRecord()
        {
            if (gvSecond.FocusedRowHandle >= 0)
            {
                gvSecond.BeginUpdate();

                int focusedRow = gvSecond.FocusedRowHandle;
                int d = focusedRow - gvSecond.TopRowIndex;

                Record o = this.listTo[gvSecond.GetDataSourceRowIndex(gvSecond.FocusedRowHandle)];

                RemoveRecord(o);

                if (this.listTo.Count > 0)
                {
                    gvSecond.FocusedRowHandle = focusedRow;
                }

                bool focusedRowVisible = !(gvSecond.IsRowVisible(gvSecond.FocusedRowHandle) == RowVisibleState.Hidden);
                if (focusedRowVisible)
                {
                    gvSecond.TopRowIndex = gvSecond.FocusedRowHandle - d;
                }

                gvSecond.EndUpdate();
            }
        }

        private void RemoveRecord(Record o)
        {
            this.listFrom.Add(o);
            this.listTo.Remove(o);

            gvFirst.RefreshData();
            gvSecond.RefreshData();

            gvSecond.LayoutChanged();

            if (OnListChanged != null)
            {
                OnListChanged();
            }
        }

        #endregion
    }

    #region Record Class

    public class Record
    {
        #region Data Members

        private readonly object m_object;
        private ToStringHandler m_handler;

        #endregion

        #region Shared Members

        private static List<CompletionColumn> s_columns;

        #endregion

        #region Constructors

        static Record()
        {
            s_columns = new List<CompletionColumn>();
        }

        public Record(object o, ToStringHandler handler)
        {
            m_object = o;
            Handler = handler;
        }

        #endregion

        #region Properties

        public string name
        {
            get { return Handler(m_object); }
        }

        public object Data
        {
            get { return m_object; }
        }

        public ToStringHandler Handler
        {
            get { return m_handler; }
            set { m_handler = value; }
        }

        public static List<CompletionColumn> Columns
        {
            get { return s_columns; }
            set { s_columns = value; }
        }

        #endregion

        #region Overrides

        public override bool Equals(object x)
        {
            return x is Record ? m_object.Equals(((Record) x).m_object) : false;
        }

        public override int GetHashCode()
        {
            return m_object.GetHashCode();
        }

        #endregion
    }

    #endregion Record Class
}