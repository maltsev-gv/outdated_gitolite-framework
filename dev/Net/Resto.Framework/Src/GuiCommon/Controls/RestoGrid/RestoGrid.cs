using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Registrator;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using Resto.Framework.Common;
using Resto.Framework.GuiCommon.Controls;
using Resto.Framework.Properties;

// ReSharper disable CheckNamespace
namespace Resto.Framework.UI.Common
// ReSharper restore CheckNamespace
{
    public delegate void GoToNextCell(object sender, GoToNextCellArgs arg);

    public delegate void RowDoubleClicked(object sender, int rowIndex);

    public delegate void ContextActionDelegate(object sender, ContextMenuActionArgs arg);

    public delegate void ContexMenuShowedDelegate(object sender, EventArgs e, ToolStripItemCollection toolStrip);

    public class RestoGrid : GridControl
    {
        #region Constants

        /// <summary>
        /// Tag расширенного режима
        /// </summary>
        public const string ExtendedTag = "extended";

        #endregion

        #region Enums



        #endregion Enums

        #region Shared Members

        private static readonly Font emptyGridFontDefault = new Font("Verdana", 30);

        #endregion Shared Members

        #region Data Members

        private readonly MouseEventHandler completionClicked;

        private readonly CancelEventHandler completionCloseCancel;

        private readonly CustomDrawEventHandler drawEmptyGrid;

        protected ContextMenuStrip menu;

        private readonly Dictionary<BaseView, string> oldLayouts = new Dictionary<BaseView, string>();

        protected ToolStripItemCollection contextMenuItems;

        private bool isCompletionClicked;

        private BaseLayoutSaveHelper layoutHelper;

        private bool saveLayout = true;

        private MultiColumnSortHelper sortHelper;

        private DefaultMenuItemsFactory menuItemsFactory = new DefaultMenuItemsFactory();

        /// <summary>
        /// Содержит визуальное состояние грид контрола.
        /// </summary>
        private Bitmap graphicalState;

        /// <summary>
        /// Менеджер контекстного меню DevExpress. Нужен корректного показа контексного меню
        /// создаваемого в локальной переменной. Хранит в себе элементы BarMenuItem
        /// </summary>
        private readonly BarManager barManager = new BarManager();

        #endregion Data Members

        #region Constructors

        /// <summary>
        /// Required designer variable.
        /// </summary>
        public RestoGrid()
        {
            InitializeComponent();

            barManager.Form = this;
            RestoreLayout = true;
            ColumnsRemovingAvailable = true;
            EmptyGridLabelFont = emptyGridFontDefault;
            EmptyGridLabel = Resources.RestoGridEmpty;

            if (DesignMode)
            {
                return;
            }

            ViewRegistered += RestoGrid_ViewRegistered;
            base.ViewRepository.Changed += ViewRepository_Changed;
            KeyDown += RestoGrid_KeyDown;
            completionClicked = ActiveEditor_MouseDown;
            completionCloseCancel = RestoGrid_QueryCloseUp;
            drawEmptyGrid = view_CustomDrawEmptyForeground;
            FocusedViewChanged += RestoGrid_FocusedViewChanged;
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Сохранять визуальаное состояние контрола для отрисовки в OnPaint.
        /// Требуется, если между view.BeginDataUpdate() и view.EndDataUpdate поверх грида
        /// вызывается какой-нибудь контрол.
        /// </summary>
        [DefaultValue(false)]
        [Description("Сохранять визуальаное состояние контрола для отрисовки в OnPaint."), Category("Resto properties")]
        public bool CacheVisualStateDuringUpdate { get; set; }

        /// <summary>
        /// Режим Copy-Paste для Грида.
        /// </summary>
        [DefaultValue(ClipboardMode.Row)]
        [Description("Режим Copy-Paste для Грида."), Browsable(true), Category("Resto properties")]
        public ClipboardMode ClipboardMode { get; set; }

        [DefaultValue(true)]
        [Category("Resto properties")]
        public bool SaveLayout
        {
            get { return saveLayout; }
            set
            {
                saveLayout = value;
                if (layoutHelper != null)
                {
                    layoutHelper.IsSaveLayout = value;
                }
            }
        }

        [DefaultValue(false)]
        [Category("Resto properties")]
        public bool UseFieldChooser { get; set; }

        [Category("Resto properties")]
        public bool UseMultyColumnSortHelper { get; set; }

        [Browsable(false)]
        public RestoGridClipboard Clipboard { get; set; }

        /// <summary>
        /// Добавление в меню элементов работы с буфером обмена (Копировать/Удалить/Вырезать/Вставить)
        /// </summary>
        [Category("Resto properties")]
        [Description("Добавление в меню элементов работы с буфером обмена (Копировать/Удалить/Вырезать/Вставить)")]
        public bool ShowClipboardMenu { get; set; }

        [DefaultValue(null)]
        [Category("Resto properties")]
        public DefaultLayoutCallback LayoutCallBack { get; set; }

        [Category("Resto properties"), Browsable(false)]
        public bool RestoreLayout { get; set; }

        [Description("Определяет можно ли удалять колонки таблицы их перетаскиванием."), Browsable(true),
         Category("Resto properties")]
        public bool ColumnsRemovingAvailable { get; set; }

        [Localizable(true)]
        public string EmptyGridLabel { get; set; }

        [Browsable(false)]
        public FieldChooser Chooser { get; private set; }

        [Category("Resto properties")]
        public bool ShowEditMenuItem { get; set; }

        [Category("Resto properties")]
        public bool ShowAddMenuItem { get; set; }

        [Category("Resto properties")]
        public bool ShowDeleteMenuItem { get; set; }

        [Category("Resto properties")]
        public bool ShowContextMenu { get; set; }

        [Category("Resto properties"), MergableProperty(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Obsolete("Вместо Winforms меню нужно использовать DevExpress меню (RestoGrid.Popup)")]
        public ToolStripItemCollection ContextMenuItems
        {
            get { return contextMenuItems; }
        }

        /// <summary>
        /// Контекстное меню таблицы
        /// </summary>
        [Browsable(true)]
        [Category("Iiko")]
        [Description("Контекстное меню таблицы")]
        public RestoPopupMenu PopupMenu { get; set; }

        [Description("Шрифт надписи в гриде, когда грид пустой."), Category("Resto properties")]
        [Localizable(true)]
        public Font EmptyGridLabelFont { get; set; }

        /// <summary>
        /// Фабрика создания пунктов меню
        /// </summary>
        [Browsable(false)]
        public DefaultMenuItemsFactory MenuItemsFactory
        {
            get { return menuItemsFactory; }
            set
            {
                if (value != null)
                {
                    menuItemsFactory = value;
                }
            }
        }

        public override InfoCollection AvailableViews
        {
            get
            {
                InfoCollection views = base.AvailableViews;
                views.Add(new RestoBandedGridViewRegistrator());
                views.Add(new RestoGridInfoRegistrator());
                return views;
            }
        }

        #endregion Properties

        #region Events

        /// <summary>
        /// "DoubleClick" на строке таблицы
        /// </summary>
        public event RowDoubleClicked RowDoubleClicked;

        public event ContextActionDelegate ContextAction;

        public event GoToNextCell OnGoToNextCell;

        /// <summary>
        /// Возникает перед заполнением контекстного меню элементами
        /// (каждый раз перед тем как меню будет показано пользователю.)
        /// </summary>
        /// <remarks>
        /// Позволяет повлиять на содержимое контекстного меню как с помощью свойств грида
        /// (например AllowCopy), так и добавляя собственные элементы.
        /// </remarks>
        public event ContexMenuShowedDelegate OnPopulateContextMenu;

        /// <summary>
        /// Возникает перед показом контекстного меню для возможности отмены
        /// в пользовательском коде
        /// </summary>
        public event CancelEventHandler OnShowingContextMenu;

        /// <summary>
        /// Возникает при показе контекстного меню для возможности смены текстовых
        /// значений элементов 
        /// </summary>
        public event ContexMenuShowedDelegate OnShowContextMenu;

        public event EventHandler DefaultLayoutClicked;

        #endregion Events

        #region Methods

        private string GetDefaultLayoutName()
        {
            return Parent != null ? Parent.Name : string.Empty;
        }

        protected override void CreateMainView()
        {
            base.CreateMainView();
            if (Clipboard == null)
            {
                Clipboard = new RestoGridClipboard((GridView)MainView);

                if (ClipboardMode == ClipboardMode.Cell)
                {
                    Clipboard.CilpboardDataFormer = new RestoGridClipboardDataCellFormer();
                    Clipboard.ClipboardDataLoader = new RestoGridClipboardDataCellLoader();
                }
            }
            else
            {
                Clipboard.GridView = (GridView)MainView;
            }
        }

        public void InitFieldChooser()
        {
            if (LayoutSaveHelperBuilder.Factory != null && layoutHelper == null)
            {
                if (UseFieldChooser)
                {
                    Chooser = new FieldChooser(this, null);
                    Chooser.SetLayoutSaveHelper(layoutHelper, chooser_DefaultLayoutClicked);
                }
            }
        }

        public override void RefreshDataSource()
        {
            base.RefreshDataSource();

            if (MainView == null)
            {
                return;
            }

            RefreshView();
        }

        private static void SetGroupPanelText(string text, GridView view)
        {
            view.GroupPanelText = String.Empty;

            if (view.OptionsCustomization.AllowGroup)
            {
                view.GroupPanelText = view.Columns.OfType<GridColumn>().
                    Where(c => c.OptionsColumn.AllowGroup == DefaultBoolean.True && c.Caption != String.Empty).Select(
                        c => c.Caption).Join(", ");

                if (view.GroupPanelText != String.Empty)
                {
                    view.GroupPanelText = string.Format("({0})", view.GroupPanelText);
                }
            }

            view.GroupPanelText = text + view.GroupPanelText;
        }

        public void CreateFieldChooser()
        {
            string layoutName = GetDefaultLayoutName();
            CreateFieldChooser(layoutName);
        }

        public void CreateFieldChooser(string uniqueLayoutName)
        {
            if (UseFieldChooser)
            {
                // Создание Helpera (если он еще не был создан)
                if (layoutHelper == null)
                {
                    layoutHelper = LayoutSaveHelperBuilder.CreateLayoutSaveHelper(this, LayoutCallBack, RestoreLayout, uniqueLayoutName);
                }

                Chooser = new FieldChooser(this, layoutHelper);
                Chooser.DefaultLayoutClicked += chooser_DefaultLayoutClicked;
            }
        }

        public void UpdateSettings()
        {
            UpdateSettings(null);
        }

        #region Методы управления состоянием Layout

        /// <summary>
        /// Создание класса-помошника загрузки/сохранения Layout UI
        /// </summary>
        public void CreateLayoutHelper()
        {
            if (LayoutSaveHelperBuilder.Factory != null)
            {
                string layoutName = GetDefaultLayoutName();

                layoutHelper = LayoutSaveHelperBuilder.CreateLayoutSaveHelper(
                    this,
                    LayoutCallBack,
                    RestoreLayout,
                    layoutName);

                if (UseFieldChooser)
                {
                    Chooser = new FieldChooser(this, null);
                    Chooser.SetLayoutSaveHelper(layoutHelper, chooser_DefaultLayoutClicked);
                }
            }
        }

        /// <summary>
        /// Загрузка настроек Layout UI
        /// </summary>
        public void LoadLayoutFromFile()
        {
            if (layoutHelper != null)
            {
                layoutHelper.LoadLayout();
            }
        }

        /// <summary>
        /// Сохранение настроек Layout UI
        /// </summary>
        public void SaveLayoutToFile()
        {
            if (layoutHelper != null)
            {
                layoutHelper.SaveLayout();
            }
        }

        #endregion Методы управления состоянием Layout

        public void UpdateSettings(string uniqueLayoutName)
        {
            using (this.WithoutLayout())
            {
                foreach (var view in ViewCollection.OfType<GridView>().Where(view => view != null))
                {
                    oldLayouts[view] = SaveLayoutToString(view);
                }

                if (LayoutSaveHelperBuilder.Factory != null)
                {
                    layoutHelper = LayoutSaveHelperBuilder.CreateLayoutSaveHelper(
                        this,
                        LayoutCallBack,
                        RestoreLayout,
                        uniqueLayoutName ?? (GetDefaultLayoutName()));

                    if (UseFieldChooser)
                    {
                        Chooser = new FieldChooser(this, null);
                        Chooser.SetLayoutSaveHelper(layoutHelper, chooser_DefaultLayoutClicked);
                    }
                }
            }
        }

        /// <summary>
        /// Метод, проверяющий, что все значения в колонке == 0
        /// Нечисловые данные игнорируются
        /// </summary>
        /// <param name="column">колонка для проверки</param>
        /// <returns></returns>
        public bool IsAllCellsEqZero(GridColumn column)
        {
            var view = MainView as GridView;
            if (view == null)
            {
                return false;
            }

            for (int i = 0; i < view.RowCount; i++)
            {
                double val;
                if (double.TryParse(view.GetRowCellValue(view.GetRowHandle(i), column).ToString(), out val))
                {
                    if (Math.Abs(val) > Double.Epsilon)
                    {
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
            var view = MainView as GridView;
            if (view != null)
            {
                for (int i = 0; i < view.RowCount; i++)
                {
                    if (notNullColumn == null || view.GetRowCellValue(view.GetRowHandle(i), notNullColumn) != null)
                    {
                        double val;
                        if (double.TryParse(view.GetRowCellValue(view.GetRowHandle(i), column).ToString(), out val))
                        {
                            if (Math.Abs(val) < Double.Epsilon)
                            {
                                return view.GetRowHandle(i);
                            }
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

        /// <summary>
        /// Перегрузка OnPaint для отрисовки Грида.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (MainView != null && graphicalState != null)
            {
                e.Graphics.DrawImage(graphicalState, e.ClipRectangle, e.ClipRectangle, GraphicsUnit.Pixel);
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
                // Сделано для предотвращения исключения в редакторе товаров (похоже баг DevExpress'a)
                Debug.Write(ex);
                return false;
            }
        }

        #endregion Methods

        #region Implementation

        /// <summary>
        /// Сохранение визуального состояния Грида.
        /// </summary>
        internal void SaveGraphicalState()
        {
            if (CacheVisualStateDuringUpdate)
            {
                graphicalState = new Bitmap(Width, Height);
                DrawToBitmap(graphicalState, ClientRectangle);
            }
        }

        /// <summary>
        /// Очистка визуального состояния Грида.
        /// </summary>
        internal void ClearGraphicalState()
        {
            if (CacheVisualStateDuringUpdate)
            {
                graphicalState = null;
            }
        }

        private void InitializeComponent()
        {
            menu = new ContextMenuStrip();
            contextMenuItems = new ToolStripItemCollection(menu, new ToolStripItem[0]);
        }

        private void RefreshView()
        {
            if (MainView.RowCount == 0)
            {
                foreach (GridView view in ViewCollection)
                {
                    view.Appearance.Empty.BackColor = Color.FromArgb(230, 230, 230);
                    view.CustomDrawEmptyForeground += drawEmptyGrid;
                }
            }
            else
            {
                foreach (GridView view in ViewCollection)
                {
                    view.Appearance.Empty.BackColor = Color.White;
                    view.CustomDrawEmptyForeground -= drawEmptyGrid;
                }
            }
        }

        private void UpdateView(GridView gridView)
        {
            gridView.DragObjectOver += gridView_DragObjectOver;
        }

        private static void LoadLayout(string xml, BaseView gridView)
        {
            using (var stream = new MemoryStream())
            {
                using (var writer = new StreamWriter(stream))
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
            using (var stream = new MemoryStream())
            {
                gridView.SaveLayoutToStream(stream);

                using (var reader = new StreamReader(stream))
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
                var view = o as GridView;
                if (view == null)
                {
                    continue;
                }

                view.ShownEditor += view_ShownEditor;
                view.HiddenEditor += view_HiddenEditor;

                SetGroupPanelText(
                    view.GroupPanelText.IndexOf('(') < 0
                        ? view.GroupPanelText
                        : view.GroupPanelText.Substring(0, view.GroupPanelText.IndexOf('(')), view);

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
                view.MouseUp += view_MouseDown;
                view.RowCellStyle += view_RowCellStyle;
            }

            if (UseFieldChooser)
            {
                Chooser = new FieldChooser(this, null);
            }

            if (UseMultyColumnSortHelper)
            {
                sortHelper = new MultiColumnSortHelper(this);

                sortHelper.LayoutRestored();
            }
        }

        /// <summary>
        /// Сравнивает два объекта.
        /// </summary>
        /// <param name="val1"></param>
        /// <param name="val2"></param>
        /// <returns></returns>
        public static int CompareValues(object val1, object val2)
        {
            int res;

            try
            {
                if (val1 == null && val2 == null)
                {
                    return 0;
                }
                if (val1 == null)
                {
                    return -1;
                }
                if (val2 == null)
                {
                    return 1;
                }

                var num1String = val1.ToString();
                var num2String = val2.ToString();

                int num1, num2;
                DateTime dt1, dt2;

                // сравнение целых чисел
                if (int.TryParse(num1String, out num1) && int.TryParse(num2String, out num2))
                {
                    res = num1.CompareTo(num2);
                }
                    // сравнение дат
                else if (DateTime.TryParse(num1String, out dt1) && DateTime.TryParse(num2String, out dt2))
                {
                    res = dt1.CompareTo(dt2);
                }
                    // сравнение строк (должно быть в самом конце, если не удалось привести к другим типам)
                else if (!string.IsNullOrEmpty(num1String) && !string.IsNullOrEmpty(num2String))
                {
                    res = string.Compare(num1String, num2String, StringComparison.Ordinal);
                }
                    // если одно из значений равно null
                else
                {
                    res = string.IsNullOrEmpty(num1String) ? -1 : 1;
                }
            }
            catch (Exception)
            {
                res = -1;
            }
            return res;
        }

        /// <summary>
        /// Устанавливает заголовок и tooltip колонки, с учётом текущей настройки валюты в системе.
        /// </summary>
        /// <param name="fieldName">имя поля, текущей колонки</param>
        /// <param name="mainUnit">имя валюты</param>
        public void SetCurrencyCaption(string fieldName, string mainUnit)
        {
            var view = MainView as GridView;

            if (view != null && view.Columns.Count > 0)
            {
                if (view.Columns.ColumnByFieldName(fieldName) != null)
                {
                    view.Columns[fieldName].Caption = String.Format(view.Columns[fieldName].Caption, mainUnit);

                    if (!string.IsNullOrEmpty(view.Columns[fieldName].ToolTip))
                    {
                        view.Columns[fieldName].ToolTip = String.Format(view.Columns[fieldName].ToolTip, mainUnit);
                    }
                }
            }
        }

        /// <summary>
        /// Возвращает список записей грида в том порядке, в котором они отображаются на экране.
        /// </summary>
        /// <param name="visibleOnly">если true, то возвращаются только видимые (раскрытые) элементы</param>
        public IEnumerable<T> GetRows<T>(bool visibleOnly) where T : class
        {
            var view = (GridView)MainView;

            if (view != null)
            {
                for (int i = 0; i < view.RowCount; i++)
                {
                    int rowHandle = view.GetVisibleRowHandle(i);

                    if (view.IsValidRowHandle(rowHandle))
                    {
                        if (!view.IsGroupRow(rowHandle))
                        {
                            object r = view.GetRow(rowHandle);
                            if (r != null)
                            {
                                yield return (T)r;
                            }
                        }
                        else if (!visibleOnly && !view.GetRowExpanded(rowHandle))
                        {
                            foreach (var r in view.GetChildRowsInGroup<T>(rowHandle))
                            {
                                yield return r;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Вовзаращает true, если в панели заголовков колонок используется FieldChooser.
        /// </summary>
        protected bool IsUsedFieldChooserInColumnPanel(GridHitInfo hi)
        {
            return UseFieldChooser && hi.InColumnPanel;
        }

        #endregion Implementation

        #region Event Handlers

        private void view_CustomDrawEmptyForeground(object sender, CustomDrawEventArgs e)
        {
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            SizeF size = e.Graphics.MeasureString(
                EmptyGridLabel,
                EmptyGridLabelFont);

            int x = (int)(((GridView)sender).GridControl.Bounds.Width - size.Width) / 2;
            int y = (int)(((GridView)sender).GridControl.Bounds.Height - size.Height) / 3;

            e.Graphics.DrawString(
                EmptyGridLabel,
                EmptyGridLabelFont,
                Brushes.Gray,
                x,
                y);
        }

        private void RestoGrid_FocusedViewChanged(object sender, ViewFocusEventArgs e)
        {
            if (MainView != null && Clipboard != null)
            {
                Clipboard.GridView = (GridView)MainView;
            }
        }

        private void RestoGrid_KeyDown(object sender, KeyEventArgs e)
        {
            var view = MainView as GridView;

            if (view == null)
            {
                return;
            }

            var operation = DetectClipboardOperation();

            if (e.Control && (e.KeyCode == Keys.Insert || e.KeyCode == Keys.C) &&
                view.FocusedColumn != null && ShowClipboardMenu && operation.HasFlag(ClipboardOperation.Copy))
            {
                if (view.GetFocusedRowCellValue(view.FocusedColumn) != null)
                {
                    if (Clipboard == null || MainView == null)
                    {
                        return;
                    }
                    Clipboard.CopyToClipboard();
                    e.Handled = true;
                }
            }
            else if (((e.Shift && e.KeyCode == Keys.Insert) ||
                      (e.Control && e.KeyCode == Keys.V)) && ShowClipboardMenu && operation.HasFlag(ClipboardOperation.Paste))
            {
                if (Clipboard == null || MainView == null)
                {
                    return;
                }
                MainView.HideEditor();
                Clipboard.PasteFromClipBoard();
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.X && ShowClipboardMenu && operation.HasFlag(ClipboardOperation.Cut))
            {
                if (Clipboard == null || MainView == null)
                {
                    return;
                }
                Clipboard.CutToClipBoard();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                if (OnGoToNextCell != null)
                {
                    var arg = new GoToNextCellArgs(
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
                {
                    ContextAction(this, new ContextMenuActionArgs(view.FocusedRowHandle, ActionType.EDIT));
                }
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
                GridView gridView;

                if (e.Element is GridView)
                {
                    gridView = e.Element as GridView;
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
            var gridView = e.View as GridView;
            if (gridView == null)
            {
                return;
            }

            UpdateView(gridView);
        }

        private void gridView_DragObjectOver(object sender, DragObjectOverEventArgs e)
        {
            // В случае перетаскивания BandedGridColumn, объектом является GridBand
            bool isColumn = e.DragObject is GridColumn || e.DragObject is GridBand;
            if (isColumn && e.DropInfo.Index < 0 && !ColumnsRemovingAvailable)
            {
                e.DropInfo.Valid = false;
            }
        }

        private void view_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            var view = MainView as GridView;
            if (view == null)
            {
                return;
            }

            if (view.IsRowSelected(e.RowHandle))
            {
                return;
            }

            bool editable = false;

            foreach (object column in view.Columns)
            {
                if (column is GridColumn)
                {
                    var gColumn = column as GridColumn;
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

        /// <summary>
        /// Определение разрешенных clipboard операций для текущий вида таблицы
        /// </summary>
        private ClipboardOperation DetectClipboardOperation()
        {
            var operation = ClipboardOperation.None;

            bool allowCopy;
            bool allowPaste;
            bool allowCut;

            if (MainView is RestoGridView)
            {
                allowCopy = (MainView as RestoGridView).AllowCopy;
                allowPaste = (MainView as RestoGridView).AllowPaste;
                allowCut = (MainView as RestoGridView).AllowCut;
            }
            else if (MainView is RestoBandedGridView)
            {
                allowCopy = (MainView as RestoBandedGridView).AllowCopy;
                allowPaste = (MainView as RestoBandedGridView).AllowPaste;
                allowCut = (MainView as RestoBandedGridView).AllowCut;
            }
            else
            {
                return operation;
            }

            if (allowCopy)
            {
                operation |= ClipboardOperation.Copy;
            }

            if (allowPaste)
            {
                operation |= ClipboardOperation.Paste;
            }

            if (allowCut)
            {
                operation |= ClipboardOperation.Cut;
            }

            return operation;
        }

        /// <summary>
        /// Обработка события "Right Click"
        /// </summary>
        /// <summary>Используется для отображения контекстного меню</summary>
        private void view_MouseDown(object sender, MouseEventArgs e)
        {
            var view = MainView as GridView;
            if (view == null)
            {
                return;
            }

            var info = view.CalcHitInfo(e.Location);

            if (IsUsedFieldChooserInColumnPanel(info))
            {
                return;
            }

            if (e.Button != MouseButtons.Right)
            {
                return;
            }

            // Встроенное добавление элементов меню "Работа с буфером обмена" и "Добавление"/"Редактирование"
            // Меню будет дополнено следующими элементами (в зависимости от настроек, каждый из элементов может не включаться в меню)
            //
            // <       Copy       >                     
            // <       Cut        >
            // <       Paste      >
            // < ---------------- >
            // <       Add        >
            // <       Edit       >
            // < ---------------- >
            //  ------------------
            // | Пользовательское |
            // |      меню        |
            //  ------------------

            if (ShowContextMenu && (ShowDeleteMenuItem || ShowEditMenuItem || ShowClipboardMenu || ShowAddMenuItem))
            {
                var isWinforms = contextMenuItems != null && contextMenuItems.Count != 0;
                var isDevExpress = PopupMenu != null;

                if (isWinforms == false && isDevExpress == false)
                {
                    return;
                }

                // Уведомление пользователького кода о предстоящем отображении контекстного меню
                // В обработке есть возможность отказаться от показа
                if (OnShowingContextMenu != null)
                {
                    var cancelEventArgs = new CancelEventArgs();
                    OnShowingContextMenu(this, cancelEventArgs);
                    if (cancelEventArgs.Cancel)
                    {
                        return;
                    }
                }

                // Уведомление пользовательского кода о возможности перестроения меню перед показом
                RaisePopulateContextMenu(e);

                // Список добавляемых элементов меню 
                var addedItems = new List<RestoGridMenuItemModel>();

                // Добавление пунктов меню "Копировать/Вырезать/Вставить"
                if (ShowClipboardMenu && info.InRow 
                    && Clipboard != null 
                    && (MainView is RestoGridView || MainView is RestoBandedGridView))
                {
                    var operation = DetectClipboardOperation();

                    // Добавление пунктов меню "Копировать/Вырезать/Удалить"
                    if (operation.HasFlag(ClipboardOperation.Copy))
                    {
                        addedItems.Add(new RestoGridMenuItemModel(
                            menuItemsFactory.CreateCopyItem(), 
                            ActionType.COPY, 
                            () => Clipboard.CopyToClipboard()));
                    }

                    if (operation.HasFlag(ClipboardOperation.Cut))
                    {
                        addedItems.Add(new RestoGridMenuItemModel(
                            menuItemsFactory.CreateCutItem(),
                            ActionType.CUT, 
                            () => Clipboard.CutToClipBoard()));
                    }

                    if (operation.HasFlag(ClipboardOperation.Paste))
                    {
                        addedItems.Add(new RestoGridMenuItemModel(
                            menuItemsFactory.CreatePasteItem(), 
                            ActionType.PASTE, 
                            () => Clipboard.PasteFromClipBoard()));
                    }
                }

                // Добавление пункта меню "Добавить"
                if (ShowAddMenuItem)
                {
                    // Добавление разделителя перед пунктом добавить (если уже существую элементы)
                    if (addedItems.Count > 0)
                    {
                        addedItems.Add(new RestoGridMenuItemModel());
                    }

                    addedItems.Add(new RestoGridMenuItemModel(
                        menuItemsFactory.CreateAddItem(), 
                        ActionType.ADD,
                        () =>
                        {
                            if (ContextAction != null)
                            {
                                ContextAction(this, new ContextMenuActionArgs(info.RowHandle, ActionType.ADD));
                            }    
                        }));
                }

                // Добавление пунктов меню "Редактировать/Удалить"
                if (info.RowHandle >= 0 && view.GetDataSourceRowIndex(info.RowHandle) >= 0)
                {
                    // Добавляем сепаратор.
                    if (addedItems.Count > 0 && !ShowAddMenuItem && (ShowEditMenuItem || ShowDeleteMenuItem))
                    {
                        addedItems.Add(new RestoGridMenuItemModel());
                    }

                    if (ShowEditMenuItem)
                    {
                        addedItems.Add(new RestoGridMenuItemModel(menuItemsFactory.CreateEditItem(), ActionType.EDIT,
                            () =>
                            {
                                if (ContextAction != null)
                                {
                                    ContextAction(this, new ContextMenuActionArgs(info.RowHandle, ActionType.EDIT));
                                }
                            }));
                    }

                    if (ShowDeleteMenuItem)
                    {
                        addedItems.Add(new RestoGridMenuItemModel(menuItemsFactory.CreateDeleteItem(), ActionType.REMOVE,
                            () =>
                            {
                                if (ContextAction != null)
                                {
                                    ContextAction(this, new ContextMenuActionArgs(info.RowHandle, ActionType.REMOVE));
                                }
                            }));
                    }

                    // Добавление финального разделителя перед пользовательским меню
                    if (addedItems.Count > 0)
                    {
                        addedItems.Add(new RestoGridMenuItemModel());
                    }
                }

                // Показ меню
                if (isDevExpress)
                {
                    // Удаление предыдущих меню
                    // формирование списка элементов для удаления
                    var forDeleted = PopupMenu.Manager.Items
                        .OfType<RestoGridMenuItem>()
                        .Cast<BarItem>()
                        .ToList();

                    // Удаление из popup пунктов меню
                    forDeleted.ForEach(item => PopupMenu.Manager.Items.Remove(item));

                    // Добавление новых в начало пользовательского меню
                    var newItems = new List<RestoGridMenuItem>();
                    var newItemsGroup = new List<bool>();

                    bool nextBeginGroup = false;
                    foreach (var item in addedItems)
                    {
                        if (item.ActionType == ActionType.NONE)
                        {
                            nextBeginGroup = true;
                        }
                        else
                        {
                            var menuItem = new RestoGridMenuItem(PopupMenu.Manager, item.Text);
                            var tempItem = item;
                            menuItem.ItemClick += (o, args) => tempItem.Action();

                            newItems.Add(menuItem);
                            newItemsGroup.Add(nextBeginGroup);

                            nextBeginGroup = false;
                        }
                    }

                    // Установка признака "разделителя" для последнего элемента меню
                    if (nextBeginGroup && PopupMenu.ItemLinks.Count > 0)
                    {
                        PopupMenu.ItemLinks[0].BeginGroup = true;
                    }

                    PopupMenu.InsertItems(0, newItems);
                    for (int i = 0; i < newItemsGroup.Count; i++)
                    {
                        PopupMenu.ItemLinks[i].BeginGroup = newItemsGroup[i];
                    }

                    // Удаление последнего разделителя, если пользователькое меню не назначено
                    if (PopupMenu.ItemLinks.Count == 0 && addedItems.Count > 0)
                    {
                        PopupMenu.ItemLinks[newItemsGroup.Count - 1].BeginGroup = false;
                    }

                    // Показ меню
                    PopupMenu.ShowPopup(MousePosition);
                }
                else
                {
                    // Удаление последнего разделителя, если пользователькое меню не назначено
                    if (contextMenuItems != null && contextMenuItems.Count == 0 && addedItems.Count > 0)
                    {
                        addedItems.RemoveAt(addedItems.Count - 1);    
                    }

                    // Предварительная очистка всего составляемого меню
                    menu.Items.Clear();

                    // Составление дополнительного меню
                    foreach (var item in addedItems)
                    {
                        if (item.ActionType == ActionType.NONE)
                        {
                            menu.Items.Add(@"-");
                        }
                        else
                        {
                            var menuItem = new ToolStripMenuItem(item.Text, null);
                            var tempItem = item;
                            menuItem.Click += (o, args) => tempItem.Action();
                            menu.Items.Add(menuItem);
                        }
                    }

                    // Добавление основного меню
                    foreach (ToolStripItem item in contextMenuItems)
                    {
                        menu.Items.Add(item);
                    }

                    if (OnShowContextMenu != null)
                    {
                        OnShowContextMenu(this, e, menu.Items);
                    }

                    // Показ меню
                    menu.Show(this, e.Location);
                }
            }
        }

        /// <summary>
        /// Генерация события "Будет показано контекстное меню"
        /// </summary>
        protected void RaisePopulateContextMenu(MouseEventArgs e)
        {
            // Позволяем пользователю повлиять на содержание контекстного меню.
            if (OnPopulateContextMenu != null)
            {
                OnPopulateContextMenu(this, e, menu.Items);
            }
        }

        /// <summary>
        /// Небольшой хелпер для обработки двойного клика по гриду
        /// </summary>
        private void view_DoubleClick(object sender, EventArgs e)
        {
            var view = MainView as GridView;
            if (view == null)
            {
                return;
            }
            var info = view.CalcHitInfo(PointToClient(Cursor.Position));
            if (info.InRowCell && RowDoubleClicked != null && info.RowHandle >= 0 &&
                view.GetDataSourceRowIndex(info.RowHandle) >= 0)
            {
                RowDoubleClicked(this, info.RowHandle);
            }
        }

        private void chooser_DefaultLayoutClicked(object sender, EventArgs e)
        {
            if (DefaultLayoutClicked != null)
            {
                DefaultLayoutClicked(sender, e);
            }
            BaseView view = MainView;
            if (view == null || !oldLayouts.ContainsKey(view))
            {
                return;
            }
            LoadLayout(oldLayouts[view], view);
            layoutHelper.SaveLayout();
        }

        private void view_HiddenEditor(object sender, EventArgs e)
        {
            if (sender is GridView)
            {
                var view = sender as GridView;
                if (view.ActiveEditor is IRestoCompletion)
                {
                    view.ActiveEditor.MouseDown -= completionClicked;
                }
            }
        }

        private void view_ShownEditor(object sender, EventArgs e)
        {
            if (sender is RestoGridView)
            {
                var view = sender as GridView;
                if (view.ActiveEditor is IRestoCompletion)
                {
                    view.ActiveEditor.MouseDown += completionClicked;
                }
            }
        }

        private void ActiveEditor_MouseDown(object sender, MouseEventArgs e)
        {
            if (sender is IRestoCompletion)
            {
                if (!(sender as IRestoCompletion).IsPopupOpen)
                {
                    if (Cursor.Current != Cursors.Arrow)
                    {
                        (sender as IRestoCompletion).ShowPopup();
                        (sender as IRestoCompletion).QueryCloseUp += completionCloseCancel;
                    }
                }
                else
                {
                    isCompletionClicked = true;
                }
            }
        }

        private void RestoGrid_QueryCloseUp(object sender, CancelEventArgs e)
        {
            e.Cancel = isCompletionClicked;
            isCompletionClicked = false;
            ((IRestoCompletion)sender).QueryCloseUp -= completionCloseCancel;
        }

        #endregion Event Handlers

        #region Nested class ClipboardOperation

        [Flags]
        private enum ClipboardOperation
        {
            None = (0 << 0),
            Copy = (1 << 0),
            Paste = (1 << 1),
            Cut  = (1 << 2),
        }

        #endregion Nested class ClipboardOperation

        
    }
}