using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using Resto.Framework.Common;
using Resto.Framework.UI.Common;

namespace Resto.Framework.UI.Common
{
    public delegate void DoubleListChanged();

    public partial class RestoDoubleList : XtraUserControl
    {
        #region Data Members

        private ICompletionDataModel _dataModel = null;
        private readonly List<Record> _listFrom = new List<Record>();
        private readonly List<Record> _listTo = new List<Record>();
        private bool _showFromFilter = true;
        private bool _showToFilter = true;
        private string firstFieldName = "Èìÿ";
        private CompletionSortOrder _firstColumnSortOrder = CompletionSortOrder.NONE;
        private CompletionValueType _firstColumnValueType = CompletionValueType.NONE;

        #endregion

        #region Events

        public event DoubleListChanged OnListChanged;

        #endregion

        #region Constructors

        public RestoDoubleList()
        {
            InitializeComponent();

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
                _dataModel = value;
                _dataModel.OnDataChanged += _dataModel_OnDataChanged;

                FillData();
            }
        }

        public bool ShowFromFilter
        {
            get { return _showFromFilter; }
            set
            {
                _showFromFilter = value;
                HideShowFilters();
            }
        }

        public bool ShowToFilter
        {
            get { return _showToFilter; }
            set
            {
                _showToFilter = value;
                HideShowFilters();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IList SelectedItems
        {
            set
            {
                _listTo.Clear();

                if (value != null)
                {
                    foreach (object o in value)
                    {
                        _listTo.Add(new Record(o, _dataModel.StringHandler));
                    }
                }

                FillData();
            }
            get
            {
                IList list = new ArrayList();
                foreach (Record record in _listTo)
                {
                    list.Add(record.Data);
                }
                return list;
            }
        }

        public string FirstFieldName
        {
            get { return firstFieldName; }
            set { firstFieldName = value; }
        }

        public CompletionSortOrder FirstColumnSortOrder
        {
            get { return _firstColumnSortOrder; }
            set { _firstColumnSortOrder = value; }
        }

        public CompletionValueType FirstColumnValueType
        {
            get { return _firstColumnValueType; }
            set { _firstColumnValueType = value; }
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
                GetUnboundData(ref e, _listTo);
        }

        private void gvFirst_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (e.IsGetData)
                GetUnboundData(ref e, _listFrom);
        }

        private void _dataModel_OnDataChanged()
        {
            FillData();
        }

        private void sbAdd_Click(object sender, EventArgs e)
        {
            if (gvFirst.FocusedRowHandle >= 0)
            {
                int focusedRow = gvFirst.FocusedRowHandle;

                Record o = _listFrom[gvFirst.GetDataSourceRowIndex(focusedRow)];

                _listTo.Add(o);
                _listFrom.Remove(o);

                gvFirst.RefreshData();

                if (_listFrom.Count > 0)
                {
                    gvFirst.FocusedRowHandle = focusedRow;
                }

                gvSecond.RefreshData();

                if (OnListChanged != null)
                {
                    OnListChanged();
                }
            }
        }

        private void sbRemove_Click(object sender, EventArgs e)
        {
            if (gvSecond.FocusedRowHandle >= 0)
            {
                int focusedRow = gvSecond.FocusedRowHandle;

                Record o = _listTo[gvSecond.GetDataSourceRowIndex(gvSecond.FocusedRowHandle)];

                _listFrom.Add(o);
                _listTo.Remove(o);

                gvFirst.RefreshData();
                gvSecond.RefreshData();

                if (_listTo.Count > 0)
                {
                    gvSecond.FocusedRowHandle = focusedRow;
                }

                if (OnListChanged != null)
                {
                    OnListChanged();
                }
            }
        }

        private void sbAddAll_Click(object sender, EventArgs e)
        {
            List<Record> ItemsToMove = new List<Record>();

            for (int i = 0; i < _listFrom.Count; i++)
            {
                Record record = _listFrom[i];

                int rowHandle = gvFirst.GetRowHandle(i);
                if (rowHandle >= 0)
                {
                    ItemsToMove.Add(record);
                }
            }

            _listTo.AddRange(ItemsToMove);

            foreach (Record record in ItemsToMove)
            {
                _listFrom.Remove(record);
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

            for (int i = 0; i < _listTo.Count; i++)
            {
                Record record = _listTo[i];

                int rowHandle = gvSecond.GetRowHandle(i);
                if (rowHandle >= 0)
                {
                    ItemsToMove.Add(record);
                }
            }

            _listFrom.AddRange(ItemsToMove);

            foreach (Record record in ItemsToMove)
            {
                _listTo.Remove(record);
            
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
        }

        private void sbFilterFromClear_Click(object sender, EventArgs e)
        {
            teFilterFrom.Text = "";
        }

        private void teFilterTo_EditValueChanged(object sender, EventArgs e)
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
        }

        private void sbFilterToClear_Click(object sender, EventArgs e)
        {
            teFilterTo.Text = "";
        }

        #endregion

        #region Implementation

        private void SortRows(ref CustomColumnSortEventArgs e)
        {
            CompletionValueType valueType = e.Column.VisibleIndex == 0
                                                ? _firstColumnValueType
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
                    e.Handled = false;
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
                valueType = _firstColumnValueType;
            }
            else
            {
                e.Value = Record.Columns[e.Column.VisibleIndex - 1].GetText(list[e.ListSourceRowIndex].Data);
                valueType = Record.Columns[e.Column.VisibleIndex - 1].ValueType;
            }

            switch (valueType)
            {
                case CompletionValueType.DECIMAL:
                    e.Value = Decimal.Parse((string) e.Value);
                    break;

                case CompletionValueType.INT:
                    e.Value = Int32.Parse((string) e.Value);
                    break;

                case CompletionValueType.DATE:
                    e.Value = DateTime.Parse((string) e.Value);
                    break;

                case CompletionValueType.DATETIME:
                    e.Value = DateTime.Parse((string) e.Value);
                    break;

                case CompletionValueType.STRING:
                    break;

                case CompletionValueType.NONE:
                    break;
            }
        }

        private void HideShowFilters()
        {
            if (_showFromFilter)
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

            if (_showToFilter)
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

            if (_showFromFilter || _showToFilter)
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

            _listFrom.Clear();

            if (_dataModel == null) return;

            Record.Columns = _dataModel.Columns;
            foreach (object o in _dataModel.Data)
            {
                bool add = true;

                foreach (CompletionDataFilter filter in _dataModel.Filters)
                {
                    if (!filter.IsIncluded(o)) add = false;
                }

                if (add)
                {
                    _listFrom.Add(new Record(o, _dataModel.StringHandler));
                }
            }

            if (_listTo != null)
            {
                foreach (Record record in _listTo)
                {
                    if (_listFrom.Contains(record))
                    {
                        _listFrom.Remove(record);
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
                firstFieldName,
                0,
                "name",
                _firstColumnSortOrder,
                _firstColumnValueType));

            gvSecond.Columns.Add(CreateColumn(
                firstFieldName,
                0,
                "name",
                _firstColumnSortOrder,
                _firstColumnValueType));

            for (int i = 0; i < _dataModel.Columns.Count; i++)
            {
                gvFirst.Columns.Add(CreateColumn(_dataModel.Columns[i], i + 1));
            }

            for (int i = 0; i < _dataModel.Columns.Count; i++)
            {
                gvSecond.Columns.Add(CreateColumn(_dataModel.Columns[i], i + 1));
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


            gridFrom.DataSource = _listFrom;
            gridTo.DataSource = _listTo;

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