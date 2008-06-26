using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using Resto.Framework.UI.Common;

namespace Resto.Framework.UI.Common
{
    public partial class FieldChooser : XtraUserControl
    {
        #region Variables

        public event EventHandler DefaultLayoutClicked;
        public event EventHandler ColumnCountChanged;

        private readonly Dictionary<GridColumn, SaveColumnData> savedData = new Dictionary<GridColumn, SaveColumnData>();
        private List<GridColumn> columns = new List<GridColumn>();
        private readonly GridControl savedGrid;
        private readonly ToolStripItem closeMenuItem;
        private readonly ToolStripItem defaultsMenuItem;
        private readonly ToolStripItem bestFitMenuItem;
        private BaseLayoutSaveHelper lsh;


        #endregion

        #region Constructors

        public FieldChooser()
        {
            InitializeComponent();
        }

        public FieldChooser(GridControl grid, List<GridColumn> changableColumns, bool visibleOnly, DefaultLayoutCallback callback)
            : this(grid, changableColumns, visibleOnly, callback, true)
        {
        }

        public FieldChooser(GridControl grid, List<GridColumn> changableColumns, DefaultLayoutCallback callback)
            : this(grid, changableColumns, true, callback, true)
        {
        }

        public FieldChooser(GridControl grid, bool restore)
            : this(grid, null, false, null, restore)
        {
        }

        public FieldChooser(GridControl grid, List<GridColumn> changableColumns, bool visibleOnly, DefaultLayoutCallback layoutcallback, bool restore)
            : this(grid, changableColumns, visibleOnly)
        {
            //lsh = new LayoutSaveHelper(grid, layoutcallback, restore);
            lsh = LayoutSaveHelperBuilder.CreateLayoutSaveHelper(grid, layoutcallback, restore);
        }

        public FieldChooser(GridControl grid, List<GridColumn> changableColumns, bool visibleOnly, BaseLayoutSaveHelper saveHelper)
            : this(grid, changableColumns, visibleOnly)
        {
            lsh = saveHelper;
        }


        public FieldChooser(GridControl grid, List<GridColumn> changableColumns, bool visibleOnly)
            : this()
        {
            savedGrid = grid;
            columns = changableColumns;
            foreach (object o in grid.ViewCollection)
            {
                if (o is GridView)
                {
                    foreach (object column in (o as GridView).Columns)
                    {
                        GridColumn clmn = (GridColumn)column;
                        savedData[clmn] =
                            new SaveColumnData(clmn.VisibleIndex, clmn.Visible);
                    }
                }
            }
            closeMenuItem =
                new ToolStripMenuItem("Закрыть", null, delegate
                                                           {
                                                               cMenu.Close(
                                                                   ToolStripDropDownCloseReason.
                                                                       CloseCalled);
                                                           });
            defaultsMenuItem =
                new ToolStripMenuItem("По умолчанию", null);
            defaultsMenuItem.Visible = false;
            defaultsMenuItem.Click += defaultsMenuItem_Click;
            bestFitMenuItem =
                new ToolStripMenuItem("Оптимальная ширина", null);
            bestFitMenuItem.Click += bestFitMenuItem_Click;
            if (changableColumns == null)
            {
                columns = new List<GridColumn>();
                if (!visibleOnly)
                {
                    columns.AddRange(savedData.Keys);
                }
                else
                {
                    foreach (GridColumn key in savedData.Keys)
                    {
                        if (key.Visible) columns.Add(key);
                    }
                }
            }
            grid.MouseDown += grid_MouseDown;
        }

        public void UpdateColumns(List<GridColumn> newColumns)
        {
            columns = new List<GridColumn>();
            foreach (GridColumn column in newColumns)
            {
                savedData[column] =
                    new SaveColumnData(column.VisibleIndex, column.Visible);
            }
            columns.AddRange(newColumns);
        }


        public bool IgnoreEvent
        {
            get { return lsh.IgnoreEvent; }
            set { lsh.IgnoreEvent = value; }
        }

        public void SetLayoutSaveHelper(BaseLayoutSaveHelper helper, EventHandler defaultLayoutClicked)
        {
            lsh = helper;
            DefaultLayoutClicked += defaultLayoutClicked;
            defaultsMenuItem.Visible = true;
        }

        #endregion

        void grid_MouseDown(object sender, MouseEventArgs e)
        {
            GridHitInfo hitInfo = ((GridView)savedGrid.MainView).CalcHitInfo(e.Location);
            if (hitInfo.InColumnPanel && e.Button == MouseButtons.Right)
            {
                ShowDialog(e.X, e.Y, (GridView)savedGrid.MainView);
            }
        }

        /// <summary>
        /// Показываем диалог со списком колонок и доп функциями
        /// </summary>
        public void ShowDialog(int x, int y)
        {
            ShowDialog(x, y, null);
        }

        /// <summary>
        /// Показываем диалог со списком колонок и доп функциями
        /// </summary>
        public void ShowDialog(int x, int y, GridView view)
        {
            cMenu.Items.Clear();
            ToolStripMenuItem item;
            foreach (GridColumn column in columns)
            {
                if (view != null && !view.Equals(column.View)) continue;
                item = new ToolStripMenuItem(column.Caption);
                item.Click += item_Click;
                item.Tag = column;
                cMenu.Items.Add(item);
                item.Checked = column.Visible;
            }
            ToolStripSeparator toolStripSeparator1 = new ToolStripSeparator();
            cMenu.Items.Add(toolStripSeparator1);
            cMenu.Items.Add(defaultsMenuItem);
            cMenu.Items.Add(bestFitMenuItem);
            ToolStripSeparator toolStripSeparator2 = new ToolStripSeparator();
            cMenu.Items.Add(toolStripSeparator2);
            cMenu.Items.Add(closeMenuItem);
            cMenu.Show(savedGrid, x, y);
        }

        #region Обработчики событий нажатий кнопок

        private void item_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            if (item == null) return;
            GridColumn column = item.Tag as GridColumn;
            if (column == null) return;
            if (item.Checked)
            {
                item.Checked = false;
                column.Visible = false;
                column.VisibleIndex = -1;
            }
            else
            {
                item.Checked = true;
                //column.VisibleIndex = savedData[column].VisibleIndex;
                //if (column.VisibleIndex == -1)
                //    column.VisibleIndex = cMenu.Items.IndexOf(item);
                column.Visible = true;
            }
            for(int i=0;i<cMenu.Items.Count;i++)
            {
                GridColumn curColumn = (GridColumn)cMenu.Items[i].Tag;
                if(curColumn!=null&&curColumn.Visible)
                    curColumn.VisibleIndex = i;
            }
            if (lsh != null)
                lsh.SaveLayout();

            if (ColumnCountChanged != null)
                ColumnCountChanged(sender, e);
        }

        private void bestFitMenuItem_Click(object sender, EventArgs e)
        {
            foreach (object o in savedGrid.ViewCollection)
            {
                if (o is GridView)
                    ((GridView)o).BestFitColumns();
            }
            cMenu.Close(ToolStripDropDownCloseReason.CloseCalled);
            if (lsh != null)
                lsh.SaveLayout();
        }

        private void defaultsMenuItem_Click(object sender, EventArgs e)
        {
            if (DefaultLayoutClicked != null)
                DefaultLayoutClicked(sender, e);
            //            foreach (KeyValuePair<GridColumn, SaveColumnData> pair in savedData)
            //            {
            //                pair.Key.Visible = pair.Value.Visible;
            //                pair.Key.VisibleIndex = pair.Value.VisibleIndex;
            //            }
            cMenu.Close(ToolStripDropDownCloseReason.CloseCalled);
            if (lsh != null)
                lsh.SaveLayout();

            if (ColumnCountChanged != null)
                ColumnCountChanged(sender, e);
        }

        #endregion

        #region UtilClass

        private class SaveColumnData
        {
            private int visibleIndex;
            private bool visible;

            public SaveColumnData(int index, bool vis)
            {
                VisibleIndex = index;
                Visible = vis;
            }

            public int VisibleIndex
            {
                get { return visibleIndex; }
                set { visibleIndex = value; }
            }

            public bool Visible
            {
                get { return visible; }
                set { visible = value; }
            }
        }

        #endregion

        private void cMenu_Closing(object sender, ToolStripDropDownClosingEventArgs e)
        {
            if (e.CloseReason == ToolStripDropDownCloseReason.ItemClicked)
                e.Cancel = true;
        }
    }
}