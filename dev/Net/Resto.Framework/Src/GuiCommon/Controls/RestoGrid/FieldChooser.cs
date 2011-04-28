using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid.Views.BandedGrid.ViewInfo;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using Resto.Framework.Common;
using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common
{
    public partial class FieldChooser : XtraUserControl
    {
        #region Variables

        public event EventHandler DefaultLayoutClicked;
        public event EventHandler ColumnCountChanged;

        private readonly Dictionary<GridColumn, SaveColumnData> savedData = new Dictionary<GridColumn, SaveColumnData>();
        private List<GridColumn> columns = new List<GridColumn>();
        private List<GridBand> bands = new List<GridBand>();
        private readonly GridControl savedGrid;
        private readonly ToolStripItem closeMenuItem;
        private readonly ToolStripItem defaultsMenuItem;
        private readonly ToolStripItem bestFitMenuItem;
        private BaseLayoutSaveHelper lsh;
        private readonly ToolStripItem renameColumnItem;
        private GridColumn lastMouseDownColumn;
        #endregion

        #region Constructors

        public FieldChooser()
        {
            InitializeComponent();
        }

        public FieldChooser(GridControl grid, List<GridColumn> unChangableColumns, bool visibleOnly, DefaultLayoutCallback callback, string uniqueLayoutName)
            : this(grid, unChangableColumns, visibleOnly, callback, true, uniqueLayoutName)
        {
        }

        public FieldChooser(GridControl grid, List<GridColumn> unChangableColumns, DefaultLayoutCallback callback, string uniqueLayoutName)
            : this(grid, unChangableColumns, true, callback, true, uniqueLayoutName)
        {
        }

        public FieldChooser(GridControl grid, bool restore, string uniqueLayoutName)
            : this(grid, null, false, null, restore, uniqueLayoutName)
        {
        }

        public FieldChooser(GridControl grid, List<GridColumn> unChangableColumns, bool visibleOnly, DefaultLayoutCallback layoutcallback, bool restore,
                            string uniqueLayoutName)
            : this(grid, unChangableColumns, visibleOnly)
        {
            lsh = LayoutSaveHelperBuilder.CreateLayoutSaveHelper(grid, layoutcallback, restore, uniqueLayoutName);
        }

        public FieldChooser(GridControl grid, List<GridColumn> unChangableColumns, bool visibleOnly, BaseLayoutSaveHelper saveHelper)
            : this(grid, unChangableColumns, visibleOnly)
        {
            lsh = saveHelper;
        }


        public FieldChooser(GridControl grid, List<GridColumn> unChangableColumns, bool visibleOnly)
            : this()
        {
            savedGrid = grid;
            foreach (object o in grid.ViewCollection)
            {
                if (o is GridView)
                {
                    foreach (object column in (o as GridView).Columns)
                    {
                        GridColumn clmn = (GridColumn)column;
                        if (unChangableColumns == null ||
                            !unChangableColumns.Contains(clmn))
                        {
                            savedData[clmn] =
                                new SaveColumnData(clmn.VisibleIndex, clmn.Visible);
                        }
                    }
                }
            }
            closeMenuItem =
                new ToolStripMenuItem(Resources.CloseAction, null, delegate
                                                           {
                                                               cMenu.Close(
                                                                   ToolStripDropDownCloseReason.
                                                                       CloseCalled);
                                                           });
            defaultsMenuItem = new ToolStripMenuItem(Resources.FieldChooserDefault, null);
            defaultsMenuItem.Visible = false;
            defaultsMenuItem.Click += defaultsMenuItem_Click;
            bestFitMenuItem = new ToolStripMenuItem(Resources.FieldChooserOptimalWidth, null);
            bestFitMenuItem.Click += bestFitMenuItem_Click;

            columns = new List<GridColumn>();
            if (!visibleOnly)
            {
                columns.AddRange(savedData.Keys);
            }
            else
            {
                foreach (GridColumn key in savedData.Keys)
                {
                    /// добавляются видимые колонки
                    if (key.Visible)
                    {
                        columns.Add(key);
                    }
                }
            }

            grid.MouseDown += grid_MouseDown;

            renameColumnItem = new ToolStripMenuItem(Resources.FieldChooserRename, null);
            renameColumnItem.Click += RenameColumnItemClick;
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

        public void UpdateColumns(List<GridColumn> newColumns, List<GridBand> newBands)
        {
            UpdateColumns(newColumns);

            bands = new List<GridBand>();
            bands.AddRange(newBands);
            UpdateBands();
        }

        /// <summary>
        /// Обновление band-ов
        /// </summary>
        private void UpdateBands()
        {
            foreach (GridBand band in bands)
            {
                if (band.Columns == null || band.Columns.VisibleColumnCount == 0)
                {
                    /// колонок у band-а нету или кол-во видимых колонок равно нулю
                    band.Visible = false;
                }
                else
                {
                    band.Visible = true;
                }
            }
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

        #region Properties
        public bool AllowColumnRename { get; set; }
        #endregion

        void grid_MouseDown(object sender, MouseEventArgs e)
        {
            GridHitInfo hitInfo = ((GridView)savedGrid.MainView).CalcHitInfo(e.Location);
            if (e.Button == MouseButtons.Right)
            {
                bool show = false;

                /// проверяется случай BandedGridView
                if (hitInfo is BandedGridHitInfo)
                {
                    BandedGridHitInfo bandHitInfo = (BandedGridHitInfo)hitInfo;
                    if (bandHitInfo.InColumnPanel || bandHitInfo.InBandPanel)
                    {
                        show = true;
                    }
                }
                /// проверяется случай GridView
                else if (hitInfo.InColumnPanel)
                {
                    show = true;
                }

                if (show)
                {
                    lastMouseDownColumn = hitInfo.Column;
                    ShowDialog(e.X, e.Y, (GridView)savedGrid.MainView);
                }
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

            if (bands != null && bands.Count > 0)
            {
                /// строится меню в случае наличия band-ов
                foreach (GridBand band in bands)
                {
                    ToolStripLabel item = new ToolStripLabel(band.Caption);
                    Font f = new Font(item.Font, FontStyle.Bold);
                    item.Font = f;
                    cMenu.Items.Add(item);
                    ToolStripSeparator toolStripSeparator = new ToolStripSeparator();
                    cMenu.Items.Add(toolStripSeparator);

                    foreach (GridColumn column in band.Columns)
                    {
                        if (columns.Contains(column))
                        {
                            AddToolItemByColumn(view, column);
                        }
                    }
                }
            }
            else
            {
                foreach (GridColumn column in columns)
                {
                    AddToolItemByColumn(view, column);
                }
            }
            ToolStripSeparator toolStripSeparator1 = new ToolStripSeparator();
            cMenu.Items.Add(toolStripSeparator1);
            cMenu.Items.Add(defaultsMenuItem);
            cMenu.Items.Add(bestFitMenuItem);
            if (AllowColumnRename)
            {
                cMenu.Items.Add(new ToolStripSeparator());
                cMenu.Items.Add(renameColumnItem);
            }
            ToolStripSeparator toolStripSeparator2 = new ToolStripSeparator();
            cMenu.Items.Add(toolStripSeparator2);
            cMenu.Items.Add(closeMenuItem);
            cMenu.Show(savedGrid, x, y);
        }

        private void AddToolItemByColumn(GridView view, GridColumn column)
        {
            if (view != null)
            {
                if (view.Equals(column.View))
                {
                    ToolStripMenuItem item = new ToolStripMenuItem(column.Caption);
                    item.Click += item_Click;
                    item.Tag = column;
                    cMenu.Items.Add(item);

                    item.Checked = column.Visible || view.GroupedColumns.Contains(column);
                    /// если колонка образует группу, галочку снять нельзя
                    item.Enabled = !view.GroupedColumns.Contains(column);
                }
            }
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
            }
            else
            {
                item.Checked = true;
                column.Visible = true;
                if (item.Tag != null)
                {
                    column.VisibleIndex = ((GridColumn)item.Tag).VisibleIndex;
                }
            }

            UpdateBands();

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

        private void RenameColumnItemClick(object sender, EventArgs e)
        {
            if (lastMouseDownColumn == null)
                return;

            using (StringEditDialog dialog = new StringEditDialog(Resources.FieldChooserRename, Resources.FieldChooserEnterNewColumnName, lastMouseDownColumn.Caption))
            {
                if (dialog.ShowDialog(MainFormInstance.MainForm) == DialogResult.OK)
                    lastMouseDownColumn.Caption = dialog.UserString;
            }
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
