using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Registrator;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

namespace Resto.Framework.UI.Common
{
    public delegate void GoToNextCell(object sender, GoToNextCellArgs arg);

    public delegate void RowDoubleClicked(object sender, int rowIndex);

    public delegate void ContextActionDelegate(object sender, ContextMenuActionArgs arg);

    public class RestoGrid : GridControl
    {
        #region Constants

        private const string CONTEXT_MENU_ADD_LABEL = "Добавить...";
        private const string CONTEXT_MENU_DELETE_LABEL = "Удалить...";
        private const string CONTEXT_MENU_EDIT_LABEL = "Редактировать...";

        #endregion

        #region Shared Members

        private static readonly Font EMPTY_GRID_FONT = new Font("Verdana", 30);

        #endregion Shared Members

        #region Data Members

        private readonly MouseEventHandler CompletionClicked;
        private readonly CancelEventHandler CompletionCloseCancel;
        private readonly CustomDrawEventHandler drawEmptyGrid;
        private readonly ContextMenuStrip menu = new ContextMenuStrip();
        private readonly Dictionary<BaseView, string> oldLayouts = new Dictionary<BaseView, string>();
        private readonly GridStateSaver stateSaver = new GridStateSaver();
        private List<GridColumn> changableColumns = null;

        private FieldChooser chooser = null;

        private bool columnsRemovingAvaible = true;
        private ToolStripItemCollection contextMenuItems;
        private string emptyGridLabel = "Список пуст";

        private GridColumn[] idColumns;
        private bool isCompletionClicked = false;
        private DefaultLayoutCallback layoutCallBack = null;
        private BaseLayoutSaveHelper layoutHelper = null;
        private bool restoreLayout = true;
        private bool saveLayout = true;
        private bool showAddMenuItem = false;
        private bool showContextMenu = false;
        private bool showDeleteMenuItem = false;
        private bool showEditMenuItem = false;
        private MultiColumnSortHelper sortHelper = null;
        private bool useFieldChooser = false;
        private bool useMultyColumnSortHelper = false;
        private bool visibleOnly = true;

        #endregion Data Members

        #region Constructors

        /// <summary>
        /// Required designer variable.
        /// </summary>
        public RestoGrid()
        {
            InitializeComponent();

            if (DesignMode) return;

            ViewRegistered += RestoGrid_ViewRegistered;
            base.ViewRepository.Changed += ViewRepository_Changed;
            KeyDown += RestoGrid_KeyDown;
            CompletionClicked = ActiveEditor_MouseDown;
            CompletionCloseCancel = RestoGrid_QueryCloseUp;
            drawEmptyGrid = view_CustomDrawEmptyForeground;
        }

        #endregion Constructors

        #region Properties

        [DefaultValue(true)]
        [Category("Resto properties")]
        public bool SaveLayout
        {
            get { return saveLayout; }
            set { saveLayout = value; }
        }

        [DefaultValue(false)]
        [Category("Resto properties")]
        public bool UseFieldChooser
        {
            get { return useFieldChooser; }
            set { useFieldChooser = value; }
        }

        [Category("Resto properties")]
        public bool UseMultyColumnSortHelper
        {
            get { return useMultyColumnSortHelper; }
            set { useMultyColumnSortHelper = value; }
        }

        [DefaultValue(null)]
        [Category("Resto properties")]
        public List<GridColumn> ChangableColumns
        {
            get { return changableColumns; }
            set { changableColumns = value; }
        }

        [DefaultValue(null)]
        [Category("Resto properties")]
        public DefaultLayoutCallback LayoutCallBack
        {
            get { return layoutCallBack; }
            set { layoutCallBack = value; }
        }

        [Description("Определяет видны ли скрытые столбцы в списке FieldChooser."), Category("Resto properties")]
        public bool VisibleOnly
        {
            get { return visibleOnly; }
            set { visibleOnly = value; }
        }

        [Category("Resto properties"), Browsable(false)]
        public bool RestoreLayout
        {
            get { return restoreLayout; }
            set { restoreLayout = value; }
        }

        [Description("Определяет можно ли удалять колонки таблицы их перетаскиванием."), Browsable(true),
         Category("Resto properties")]
        public bool ColumnsRemovingAvaible
        {
            get { return columnsRemovingAvaible; }
            set { columnsRemovingAvaible = value; }
        }

        public string EmptyGridLabel
        {
            get { return emptyGridLabel; }
            set { emptyGridLabel = value; }
        }

        [Browsable(false)]
        public GridColumn[] IdColumns
        {
            get { return idColumns; }
            set { idColumns = value; }
        }

        [Browsable(false)]
        public FieldChooser Chooser
        {
            get { return chooser; }
        }

        [Category("Resto properties")]
        public bool ShowEditMenuItem
        {
            get { return showEditMenuItem; }
            set { showEditMenuItem = value; }
        }

        [Category("Resto properties")]
        public bool ShowAddMenuItem
        {
            get { return showAddMenuItem; }
            set { showAddMenuItem = value; }
        }

        [Category("Resto properties")]
        public bool ShowDeleteMenuItem
        {
            get { return showDeleteMenuItem; }
            set { showDeleteMenuItem = value; }
        }

        [Category("Resto properties")]
        public bool ShowContextMenu
        {
            get { return showContextMenu; }
            set { showContextMenu = value; }
        }

        [Category("Resto properties"), MergableProperty(false),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ToolStripItemCollection ContextMenuItems
        {
            get { return contextMenuItems; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public GetActualObjectDelegate OnGetActualObject
        {
            get { return stateSaver.OnGetActualObject; }
            set { stateSaver.OnGetActualObject = value; }
        }

        #endregion Properties

        #region Events

        public event RowDoubleClicked RowDoubleClicked;
        public event ContextActionDelegate ContextAction;
        public event GoToNextCell OnGoToNextCell;

        #endregion Events

        #region Methods

        public override InfoCollection AvailableViews
        {
            get
            {
                InfoCollection views = base.AvailableViews;
                views.Add(new RestoGridInfoRegistrator());
                return views;
            }
        }

        public override void RefreshDataSource()
        {
            base.RefreshDataSource();

            if (MainView == null) return;

            RefreshView();
        }

        internal void BeforeUpdate()
        {
            stateSaver.SaveState(MainView as RestoGridView);
        }

        internal void AfterUpdate()
        {
            AdditionalSort(); // ???
            stateSaver.RestoreState(MainView as GridView);
        }

        public void SetGroupPanelText(string text, RestoGridView view)
        {
            CheckInitilization();

            view.GroupPanelText = String.Empty;

            if (view.OptionsCustomization.AllowGroup)
            {
                foreach (object column in view.Columns)
                {
                    if (column is GridColumn)
                    {
                        GridColumn gColumn = column as GridColumn;
                        if (gColumn.OptionsColumn.AllowGroup == DefaultBoolean.True &&
                            gColumn.Caption != String.Empty)
                        {
                            view.GroupPanelText += gColumn.Caption + ", ";
                        }
                    }
                }

                if (view.GroupPanelText != String.Empty)
                {
                    view.GroupPanelText = " (" + view.GroupPanelText.Substring(0, view.GroupPanelText.Length - 2) + ")";
                }
            }

            view.GroupPanelText = text + view.GroupPanelText;
        }

        public void CreateFieldChooser()
        {
            if (useFieldChooser)
            {
                //chooser = new FieldChooser(this, changableColumns, visibleOnly, layoutHelper);
                chooser = new FieldChooser(this, null, true, delegate { });
                chooser.DefaultLayoutClicked += chooser_DefaultLayoutClicked;
            }
        }

        /// <summary>
        /// Сей метод необходимо вызвать для сохранения лейаутов
        /// </summary>
        public void UpdateSettings()
        {
            if (saveLayout)
            {
                foreach (object o in ViewCollection)
                {
                    RestoGridView view = o as RestoGridView;

                    if (view == null) continue;

                    oldLayouts[view] = SaveLayoutToString(view);
                }

                if (LayoutSaveHelperBuilder.Factory != null)
                {
                    layoutHelper = LayoutSaveHelperBuilder.CreateLayoutSaveHelper(
                        this,
                        layoutCallBack,
                        restoreLayout);

                    if (useFieldChooser)
                    {
                        chooser = new FieldChooser(
                            this,
                            changableColumns,
                            visibleOnly,
                            (BaseLayoutSaveHelper)null);

                        chooser.SetLayoutSaveHelper(
                            layoutHelper,
                            chooser_DefaultLayoutClicked);
                    }
                }
            }
            else
            {
                Debug.WriteLine("Ненужный вызов UpdateSettings");
            }
        }

        #endregion Methods

        #region Implementation

        private void InitializeComponent()
        {
            contextMenuItems = new ToolStripItemCollection(
                menu,
                new ToolStripItem[0]);
        }

        private void RefreshView()
        {
            if (MainView.RowCount == 0)
            {
                foreach (GridView view in ViewCollection)
                {
                    view.Appearance.Empty.BackColor = Color.FromArgb(
                        230,
                        230,
                        230);

                    view.CustomDrawEmptyForeground += drawEmptyGrid;
                }
            }
            else
            {
                foreach (RestoGridView view in ViewCollection)
                {
                    view.Appearance.Empty.BackColor = Color.White;
                    view.CustomDrawEmptyForeground -= drawEmptyGrid;
                }
            }
        }

        protected override bool IsInputKey(Keys keyData)
        {
            try
            {
                return base.IsInputKey(keyData);
            }
            catch (NullReferenceException ex)
            {
                //сделано для предотвращения исключения в редакторе товаров (похоже баг DevExpress'a)
                Debug.Write(ex);
                return false;
            }
        }

        private void UpdateView(RestoGridView gridView)
        {
            gridView.DragObjectOver += gridView_DragObjectOver;
            gridView.StartGrouping += gridView_StartGrouping;
            gridView.EndGrouping += gridView_EndGrouping;
            gridView.EndSorting += gridView_EndSorting;
        }

        private static void CheckInitilization()
        {
            //            if (!isInitilized)
            //                throw new RestoException("Not initialized, use UpdateSettings method");
        }

        private static void LoadLayout(string xml, BaseView gridView)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                using (StreamWriter writer = new StreamWriter(stream))
                {
                    writer.Write(xml);
                    writer.Flush();

                    stream.Flush();

                    stream.Seek(0, SeekOrigin.Begin);

                    gridView.RestoreLayoutFromStream(stream);
                }
            }
        }

        private static string SaveLayoutToString(BaseView gridView)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                gridView.SaveLayoutToStream(stream);

                using (StreamReader reader = new StreamReader(stream))
                {
                    stream.Position = 0;

                    return reader.ReadToEnd();
                }
            }
        }

        private void UpdateSettingsNew()
        {
            foreach (object o in ViewCollection)
            {
                RestoGridView view = o as RestoGridView;
                if (view == null) continue;

                view.ShownEditor += view_ShownEditor;
                view.HiddenEditor += view_HiddenEditor;

                if (view.GroupPanelText.IndexOf('(') < 0)
                {
                    SetGroupPanelText(view.GroupPanelText, view);
                }
                else
                {
                    SetGroupPanelText(view.GroupPanelText.Substring(0, view.GroupPanelText.IndexOf('(') - 1), view);
                }

                view.Appearance.FocusedRow.BackColor = Color.LightSteelBlue;
                view.Appearance.FocusedRow.ForeColor = Color.Black;
                view.Appearance.FocusedCell.BackColor = Color.LightSteelBlue;
                view.Appearance.FocusedCell.ForeColor = Color.Black;
                view.Appearance.HideSelectionRow.BackColor = Color.LightSteelBlue;
                view.Appearance.HideSelectionRow.ForeColor = Color.Black;
                view.Appearance.SelectedRow.BackColor = Color.LightSteelBlue;
                view.Appearance.SelectedRow.ForeColor = Color.Black;

                view.OptionsView.EnableAppearanceOddRow = true;

                view.Appearance.OddRow.BackColor = Color.FromArgb(245, 245, 245);
                view.Appearance.HorzLine.BackColor = Color.FromArgb(245, 245, 245);
                view.Appearance.HorzLine.ForeColor = Color.FromArgb(245, 245, 245);
                view.Appearance.HorzLine.Options.UseBackColor = true;
                view.Appearance.HorzLine.Options.UseForeColor = true;

                view.OptionsMenu.EnableColumnMenu = false;
                view.OptionsMenu.EnableFooterMenu = false;
                view.OptionsMenu.EnableGroupPanelMenu = false;

                view.DoubleClick += view_DoubleClick;
                view.MouseDown += view_MouseDown;
                view.RowCellStyle += view_RowCellStyle;
            }

            if (useFieldChooser)
            {
                chooser = new FieldChooser(
                    this,
                    changableColumns,
                    visibleOnly,
                    (BaseLayoutSaveHelper)null);
            }

            if (useMultyColumnSortHelper)
            {
                sortHelper = new MultiColumnSortHelper(this);

                sortHelper.LayoutRestored();
            }
        }

        #endregion Implementation

        #region Event Handlers

        private void view_CustomDrawEmptyForeground(object sender, CustomDrawEventArgs e)
        {
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            SizeF size = e.Graphics.MeasureString(
                emptyGridLabel,
                EMPTY_GRID_FONT);

            int x = (int)(((RestoGridView)sender).GridControl.Bounds.Width - size.Width) / 2;

            e.Graphics.DrawString(
                emptyGridLabel,
                EMPTY_GRID_FONT,
                Brushes.Gray,
                x,
                80);
        }

        private void RestoGrid_KeyDown(object sender, KeyEventArgs e)
        {
            RestoGridView view = MainView as RestoGridView;
            if (view == null) return;

            if (e.Control && (e.KeyCode == Keys.Insert || e.KeyCode == Keys.C) &&
                view.FocusedColumn != null)
            {
                if (view.GetFocusedRowCellValue(view.FocusedColumn) != null)
                {
                    Clipboard.SetText(view.GetFocusedRowCellValue(view.FocusedColumn).ToString());
                    e.Handled = true;
                }
            }
            else if ((e.Shift && e.KeyCode == Keys.Insert) ||
                (e.Control && e.KeyCode == Keys.V))
            {
                view.ShowEditor();

                if (view.ActiveEditor != null)
                {
                    view.ActiveEditor.Text = Clipboard.GetText();
                }

                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                if (OnGoToNextCell != null)
                {
                    GoToNextCellArgs arg = new GoToNextCellArgs(
                        view.FocusedRowHandle,
                        view.FocusedColumn,
                        false,
                        false);

                    OnGoToNextCell(this, arg);

                    if (!arg.Stop)
                    {
                        view.ClearSelection();
                        view.FocusedColumn = arg.Column;
                        view.FocusedRowHandle = arg.RowHandle;
                    }

                    e.Handled = arg.Handled;
                }
                if (ContextAction != null)
                    ContextAction(this, new ContextMenuActionArgs(view.FocusedRowHandle, ActionType.EDIT));
            }
            else if (view.FocusedColumn != null)
            {
                if (e.KeyCode == Keys.Left)
                {
                    int lastFocusableColumn = 0;

                    for (int i = view.Columns.Count - 1; i >= 0; i--)
                    {
                        if (view.Columns[i].OptionsColumn.AllowFocus &&
                            view.Columns[i].Visible)
                        {
                            lastFocusableColumn = view.Columns[i].VisibleIndex;
                        }
                    }

                    if (view.FocusedColumn.VisibleIndex == lastFocusableColumn)
                    {
                        e.Handled = true;
                    }
                }
                else if (e.KeyCode == Keys.Right)
                {
                    int lastFocusableColumn = 0;

                    for (int i = 0; i < view.Columns.Count; i++)
                    {
                        if (view.Columns[i].OptionsColumn.AllowFocus && view.Columns[i].Visible &&
                            view.Columns[i].VisibleIndex > lastFocusableColumn)
                        {
                            lastFocusableColumn = view.Columns[i].VisibleIndex;
                        }
                    }

                    if (view.FocusedColumn.VisibleIndex == lastFocusableColumn)
                    {
                        e.Handled = true;
                    }
                }
            }
        }

        private void ViewRepository_Changed(object sender, CollectionChangeEventArgs e)
        {
            if (e.Action == CollectionChangeAction.Add)
            {
                RestoGridView gridView;

                if (e.Element is RestoGridView)
                {
                    gridView = e.Element as RestoGridView;
                }
                else
                {
                    return;
                }

                UpdateView(gridView);
            }
        }

        private void RestoGrid_ViewRegistered(object sender, ViewOperationEventArgs e)
        {
            RestoGridView gridView = e.View as RestoGridView;
            if (gridView == null)
            {
                return;
            }

            UpdateView(gridView);
        }

        private void gridView_EndSorting(object sender, EventArgs e)
        {
            // Если указана дополнительная сортировка - применяем
            if (IdColumns != null)
            {
                AdditionalSort();
            }
        }

        private void gridView_EndGrouping(object sender, EventArgs e)
        {
            AfterUpdate();
        }

        private void gridView_StartGrouping(object sender, EventArgs e)
        {
            BeforeUpdate();
        }

        private void gridView_DragObjectOver(object sender, DragObjectOverEventArgs e)
        {
            CheckInitilization();

            GridColumn column = e.DragObject as GridColumn;
            if (column != null &&
                e.DropInfo.Index < 0 &&
                !columnsRemovingAvaible)
            {
                e.DropInfo.Valid = false;
            }
        }

        private void view_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            RestoGridView view = MainView as RestoGridView;
            if (view == null) return;

            if (view.IsRowSelected(e.RowHandle))
            {
                return;
            }

            bool editable = false;

            foreach (object column in view.Columns)
            {
                if (column is GridColumn)
                {
                    GridColumn gColumn = column as GridColumn;
                    if (gColumn.Visible && gColumn.OptionsColumn.AllowEdit)
                    {
                        editable = true;
                    }
                }
            }

            if (!e.Column.OptionsColumn.AllowEdit && editable)
            {
                e.Appearance.BackColor = Color.WhiteSmoke;

                switch (e.Column.DisplayFormat.FormatType)
                {
                    case FormatType.Numeric:
                        e.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
                        break;

                    case FormatType.DateTime:
                        e.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
                        break;
                }
            }
        }

        private void view_MouseDown(object sender, MouseEventArgs e)
        {
            menu.Items.Clear();
            RestoGridView view = MainView as RestoGridView;
            if (e.Button == System.Windows.Forms.MouseButtons.Right && showContextMenu && view != null
                && (showDeleteMenuItem || showEditMenuItem
                    || showAddMenuItem || (contextMenuItems != null && contextMenuItems.Count > 0)))
            {
                GridHitInfo info = view.CalcHitInfo(e.Location);
                if (info.RowHandle >= 0 && view.GetDataSourceRowIndex(info.RowHandle) >= 0)
                {
                    if (showAddMenuItem)
                    {
                        ToolStripMenuItem addItem = new ToolStripMenuItem(CONTEXT_MENU_ADD_LABEL);
                        addItem.Click += delegate
                                             {
                                                 if (ContextAction != null)
                                                     ContextAction(this,
                                                                   new ContextMenuActionArgs(info.RowHandle,
                                                                                             ActionType.ADD));
                                             };
                        menu.Items.Add(addItem);
                    }

                    if (showEditMenuItem)
                    {
                        ToolStripMenuItem editItem = new ToolStripMenuItem(CONTEXT_MENU_EDIT_LABEL);
                        editItem.Click += delegate
                                              {
                                                  if (ContextAction != null)
                                                      ContextAction(this,
                                                                    new ContextMenuActionArgs(info.RowHandle,
                                                                                              ActionType.EDIT));
                                              };
                        menu.Items.Add(editItem);
                    }

                    if (showDeleteMenuItem)
                    {
                        ToolStripMenuItem deleteItem = new ToolStripMenuItem(CONTEXT_MENU_DELETE_LABEL);
                        deleteItem.Click += delegate
                                                {
                                                    if (ContextAction != null)
                                                        ContextAction(this,
                                                                      new ContextMenuActionArgs(info.RowHandle,
                                                                                                ActionType.REMOVE));
                                                };
                        menu.Items.Add(deleteItem);
                    }
                    foreach (ToolStripItem item in contextMenuItems)
                    {
                        menu.Items.Add(item);
                    }
                    menu.Show(this, e.Location);
                }
            }
        }

        /// <summary>
        /// Небольшой хелпер для обработки двойного клика по гриду
        /// </summary>
        private void view_DoubleClick(object sender, EventArgs e)
        {
            RestoGridView view = MainView as RestoGridView;
            if (view == null)
                return;
            GridHitInfo info = view.CalcHitInfo(Cursor.Position);
            if (info.InRowCell && RowDoubleClicked != null && info.RowHandle >= 0 &&
                view.GetDataSourceRowIndex(info.RowHandle) >= 0)
                RowDoubleClicked(this, info.RowHandle);
        }

        private void chooser_DefaultLayoutClicked(object sender, EventArgs e)
        {
            BaseView view = MainView;
            if (view == null || !oldLayouts.ContainsKey(view))
                return;
            LoadLayout(oldLayouts[view], view);
            layoutHelper.SaveLayout();
        }

        private void view_HiddenEditor(object sender, EventArgs e)
        {
            CheckInitilization();
            if (sender is RestoGridView)
            {
                RestoGridView view = sender as RestoGridView;
                if (view.ActiveEditor is IRestoCompletion)
                {
                    view.ActiveEditor.MouseDown -= CompletionClicked;
                }
            }
        }


        private void view_ShownEditor(object sender, EventArgs e)
        {
            CheckInitilization();
            if (sender is RestoGridView)
            {
                RestoGridView view = sender as RestoGridView;
                if (view.ActiveEditor is IRestoCompletion)
                {
                    view.ActiveEditor.MouseDown += CompletionClicked;
                }
            }
        }

        private void ActiveEditor_MouseDown(object sender, MouseEventArgs e)
        {
            CheckInitilization();
            if (sender is IRestoCompletion)
            {
                if (!(sender as IRestoCompletion).IsPopupOpen)
                {
                    if (Cursor.Current != Cursors.Arrow)
                    {
                        (sender as IRestoCompletion).ShowPopup();
                        (sender as IRestoCompletion).QueryCloseUp += CompletionCloseCancel;
                    }
                }
                else
                    isCompletionClicked = true;
            }
        }

        private void RestoGrid_QueryCloseUp(object sender, CancelEventArgs e)
        {
            CheckInitilization();
            e.Cancel = isCompletionClicked;
            isCompletionClicked = false;
            ((IRestoCompletion)sender).QueryCloseUp -= CompletionCloseCancel;
        }

        #endregion Event Handlers

        /// <summary>
        /// Добавляет сортировку по идентификацонным колонкам
        /// </summary>
        private void AdditionalSort()
        {
            CheckInitilization();

            if (idColumns == null)
                return;

            if (MainView is RestoGridView && idColumns.Length > 0)
            {
                foreach (GridColumn idColumn in idColumns)
                {
                    if (!((RestoGridView)MainView).SortedColumns.Contains(idColumn))
                    {
                        ((RestoGridView)MainView).SortInfo.Add(idColumn, ColumnSortOrder.Ascending);
                    }
                }
            }
        }

        public void SetIdColumns(List<GridColumn> list)
        {
            idColumns = list.ToArray();
            AdditionalSort();
        }

        /// <summary>
        /// Метод, проверяющий, что все значения в колонке == 0
        /// Нечисловые данные игнорируются
        /// </summary>
        /// <param name="column">колонка для проверки</param>
        /// <returns></returns>
        public bool IsAllCellsEqZero(GridColumn column)
        {
            RestoGridView view = MainView as RestoGridView;
            if (view != null)
            {
                for (int i = 0; i < view.DataRowCount; i++)
                {
                    double val;
                    if (double.TryParse(view.GetRowCellValue(view.GetRowHandle(i), column).ToString(), out val))
                    {
                        if (val != 0)
                            return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Метод находящий первую строку в гриде, содержащую 0
        /// </summary>
        /// <param name="column">колонка для проверки</param>
        /// <param name="notNullColumn"></param>
        /// <returns></returns>
        public int GetFirstZeroRow(GridColumn column, GridColumn notNullColumn)
        {
            RestoGridView view = MainView as RestoGridView;
            if (view != null)
            {
                for (int i = 0; i < view.DataRowCount; i++)
                {
                    if (notNullColumn == null || view.GetRowCellValue(view.GetRowHandle(i), notNullColumn) != null)
                    {
                        double val;
                        if (double.TryParse(view.GetRowCellValue(view.GetRowHandle(i), column).ToString(), out val))
                        {
                            if (val == 0)
                                return view.GetRowHandle(i);
                        }
                    }
                }
            }
            return -1;
        }

        public override void EndInit()
        {
            base.EndInit();
            UpdateSettingsNew();
        }
    }

    /// <summary>
    /// Аргумент события проверяющего можно ли перейти на следующую ячйку
    /// </summary>
    public class GoToNextCellArgs : EventArgs
    {
        public GridColumn Column;
        public bool Handled = false;
        public int RowHandle;
        public bool Stop;

        public GoToNextCellArgs(int rowHandle, GridColumn column, bool stop, bool handled)
        {
            RowHandle = rowHandle;
            Column = column;
            Stop = stop;
            Handled = handled;
        }
    }

    public class ContextMenuActionArgs : EventArgs
    {
        public ActionType action;
        public int rowHandle = -1;

        public ContextMenuActionArgs(int rowHandle, ActionType action)
        {
            this.rowHandle = rowHandle;
            this.action = action;
        }
    }

    public enum ActionType
    {
        ADD,
        EDIT,
        REMOVE
    }
}