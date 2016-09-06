using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using JetBrains.Annotations;
using DevExpress.Utils;
using DevExpress.XtraEditors.Mask;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Registrator;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using JetBrains.Annotations;
using Resto.Framework.Common;
using Resto.Framework.Common.Currency;
using Resto.Framework.GuiCommon.Controls;
using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common
{
    public delegate void GoToNextCell(object sender, GoToNextCellArgs arg);

    public delegate void RowDoubleClicked(object sender, int rowIndex);

    public delegate void ContextActionDelegate(object sender, ContextMenuActionArgs arg);

    public delegate void ContexMenuShowedDelegate(object sender, EventArgs e, ToolStripItemCollection toolStrip);

    #region ClipboardMode

    /// <summary>
    /// Режим Copy-Paste данных в гриде.
    /// </summary>
    public enum ClipboardMode
    {
        Row,
        Cell
    }

    #endregion ClipboardMode

    public class RestoGrid : GridControl
    {
        #region Constants

        /// <summary>
        /// Tag расширенного режима
        /// </summary>
        public const string EXTENDED = "extended";

        /// <summary>
        /// Шаблон для замены формата вывода параметра в строке итогов.
        /// 
        /// Например если формат строки итогов имеет вид "Итого: {0:n2} штук.", 
        /// а нам нужно вывести число с точностью до 4 знака, 
        /// то после применения regex.Replace(summaryFormat, "{0:n4}") формат строки итогов примет вид "Итого: {0:n4} штук."
        /// </summary>
        private readonly Regex summaryFormatRegex = new Regex(@"n{1}\d+", RegexOptions.Compiled);

        #endregion

        #region Shared Members

        private static readonly Font EMPTY_GRID_FONT = new Font("Verdana", 30);

        #endregion Shared Members

        #region Data Members

        private readonly MouseEventHandler CompletionClicked;
        private readonly CancelEventHandler CompletionCloseCancel;
        private readonly CustomDrawEventHandler drawEmptyGrid;
        protected readonly ContextMenuStrip menu = new ContextMenuStrip() { Name = "contextMenu" };
        private readonly Dictionary<BaseView, string> oldLayouts = new Dictionary<BaseView, string>();
        private RestoGridClipboard clipboard;

        private FieldChooser chooser;
        private Font emptyGridLabelFont = EMPTY_GRID_FONT;

        private bool columnsRemovingAvailable = true;
        protected ToolStripItemCollection contextMenuItems;
        private string emptyGridLabel = Resources.RestoGridEmpty;

        private bool isCompletionClicked;
        private DefaultLayoutCallback layoutCallBack;
        private BaseLayoutSaveHelper layoutHelper;
        private bool restoreLayout = true;
        private bool saveLayout = true;
        private bool showAddMenuItem;
        private bool showContextMenu;
        private bool showDeleteMenuItem;
        private bool showEditMenuItem;
        private MultiColumnSortHelper sortHelper;
        private bool useFieldChooser;
        private bool useMultyColumnSortHelper;
        private bool showClipboardMenu;
        private ClipboardMode clipboardMode;
        private bool cacheVisualStateDuringUpdate;
        private DefaultMenuItemsFactory menuItemsFactory = new DefaultMenuItemsFactory();

        /// <summary>
        /// Содержит визуальное состояние грид контрола.
        /// </summary>
        private Bitmap graphicalState;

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
        public bool CacheVisualStateDuringUpdate
        {
            get { return cacheVisualStateDuringUpdate; }
            set { cacheVisualStateDuringUpdate = value; }
        }


        /// <summary>
        /// Режим Copy-Paste для Грида.
        /// </summary>
        [DefaultValue(ClipboardMode.Row)]
        [Description("Режим Copy-Paste для Грида."), Browsable(true), Category("Resto properties")]
        public ClipboardMode ClipboardMode
        {
            get { return clipboardMode; }
            set { clipboardMode = value; }
        }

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

        [Browsable(false)]
        public RestoGridClipboard Clipboard
        {
            get { return clipboard; }
            set { clipboard = value; }
        }

        [Category("Resto properties")]
        public bool ShowClipboardMenu
        {
            get
            {
                return showClipboardMenu;
            }
            set
            {
                showClipboardMenu = value;
            }

        }

        [DefaultValue(null)]
        [Category("Resto properties")]
        public DefaultLayoutCallback LayoutCallBack
        {
            get { return layoutCallBack; }
            set { layoutCallBack = value; }
        }

        [Category("Resto properties"), Browsable(false)]
        public bool RestoreLayout
        {
            get { return restoreLayout; }
            set { restoreLayout = value; }
        }

        [Description("Определяет можно ли удалять колонки таблицы их перетаскиванием."), Browsable(true),
         Category("Resto properties")]
        public bool ColumnsRemovingAvailable
        {
            get { return columnsRemovingAvailable; }
            set { columnsRemovingAvailable = value; }
        }

        [Localizable(true)]
        public string EmptyGridLabel
        {
            get { return emptyGridLabel; }
            set { emptyGridLabel = value; }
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

        [Description("Шрифт надписи в гриде, когда грид пустой."), Category("Resto properties")]
        [Localizable(true)]
        public Font EmptyGridLabelFont
        {
            get { return emptyGridLabelFont; }
            set { emptyGridLabelFont = value; }
        }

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
                var views = base.AvailableViews;
                views.Add(new RestoBandedGridViewRegistrator());
                views.Add(new RestoGridInfoRegistrator());
                return views;
            }
        }
        #endregion Properties

        #region Events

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
        public event ContexMenuShowedDelegate OnShowContextMenu;
        public event CancelEventHandler OnShowingContextMenu;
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
            if (clipboard == null)
            {
                clipboard = new RestoGridClipboard((GridView)MainView);

                if (clipboardMode == ClipboardMode.Cell)
                {
                    clipboard.CilpboardDataFormer = new RestoGridClipboardDataCellFormer();
                    clipboard.ClipboardDataLoader = new RestoGridClipboardDataCellLoader();
                }
            }
            else
            {
                clipboard.GridView = (GridView)MainView;
            }
        }

        public void InitFieldChooser()
        {
            if (LayoutSaveHelperBuilder.Factory != null && layoutHelper == null)
            {
                if (useFieldChooser)
                {
                    chooser = new FieldChooser(this, null);
                    chooser.SetLayoutSaveHelper(layoutHelper, chooser_DefaultLayoutClicked);
                }
            }
        }

        public override void RefreshDataSource()
        {
            base.RefreshDataSource();

            if (MainView == null) return;

            RefreshView();
        }

        private static void SetGroupPanelText(string text, GridView view)
        {
            CheckInitilization();

            view.GroupPanelText = String.Empty;

            if (view.OptionsCustomization.AllowGroup)
            {
                view.GroupPanelText = view.Columns
                    .Where(c => c.OptionsColumn.AllowGroup == DefaultBoolean.True && c.Caption != String.Empty)
                    .Select(c => c.Caption)
                    .Join(", ");

                if (view.GroupPanelText != String.Empty)
                {
                    view.GroupPanelText = string.Format("({0})", view.GroupPanelText);
                }
            }

            view.GroupPanelText = text + ((string.IsNullOrEmpty(text) || text.EndsWith(" ")) ? string.Empty : " ") + view.GroupPanelText;
        }

        public void CreateFieldChooser()
        {
            var layoutName = GetDefaultLayoutName();
            CreateFieldChooser(layoutName);
        }

        public void CreateFieldChooser(string uniqueLayoutName)
        {
            if (useFieldChooser)
            {
                // Создание Helpera (если он еще не был создан)
                if (layoutHelper == null)
                {
                    layoutHelper = LayoutSaveHelperBuilder.CreateLayoutSaveHelper(this, layoutCallBack, restoreLayout, uniqueLayoutName);
                }

                chooser = new FieldChooser(this, layoutHelper);
                chooser.DefaultLayoutClicked += chooser_DefaultLayoutClicked;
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
        public void CreateLayoutHelper(string layoutName = null)
        {
            if (LayoutSaveHelperBuilder.Factory != null)
            {
                layoutHelper = LayoutSaveHelperBuilder.CreateLayoutSaveHelper(
                    this,
                    layoutCallBack,
                    restoreLayout,
                    layoutName ?? GetDefaultLayoutName());

                if (useFieldChooser)
                {
                    chooser = new FieldChooser(this, null);
                    chooser.SetLayoutSaveHelper(layoutHelper, chooser_DefaultLayoutClicked);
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

        /// <summary>
        /// Проверка наличия сохраненного Layout'а.
        /// </summary>
        /// <returns>True, если есть сохраненный Layout.</returns>
        public bool SavedLayoutExists()
        {
            return layoutHelper != null && layoutHelper.SavedLayoutExists();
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
                        layoutCallBack,
                        restoreLayout,
                        uniqueLayoutName ?? (GetDefaultLayoutName()));

                    if (useFieldChooser)
                    {
                        chooser = new FieldChooser(this, null);
                        chooser.SetLayoutSaveHelper(layoutHelper, chooser_DefaultLayoutClicked);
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
            if (view != null)
            {
                for (var i = 0; i < view.DataController.ListSourceRowCount; i++)
                {
                    var cellValue = view.DataController.Helper.GetRowValue(i, column.ColumnHandle);
                    double val;
                    if (double.TryParse(cellValue.ToString(), out val))
                    {
                        if (val != 0)
                            return false;
                    }
                }
                return true;
            }
            return false;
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
                for (var i = 0; i < view.RowCount; i++)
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
            if (cacheVisualStateDuringUpdate)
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
            if (cacheVisualStateDuringUpdate)
            {
                graphicalState = null;
            }
        }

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

        private static void CheckInitilization()
        {
            //            if (!isInitilized)
            //                throw new RestoException("Not initialized, use UpdateSettings method");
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
            foreach (var o in ViewCollection)
            {
                var view = o as GridView;
                if (view == null) continue;

                view.ShownEditor += view_ShownEditor;
                view.HiddenEditor += view_HiddenEditor;

                UpdateGroupPanelText(view);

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

            if (useFieldChooser)
            {
                chooser = new FieldChooser(this, null);
            }

            if (useMultyColumnSortHelper)
            {
                sortHelper = new MultiColumnSortHelper(this);

                sortHelper.LayoutRestored();
            }
        }

        /// <summary>
        /// Обновляет текст панели группировки.
        /// </summary>
        /// <param name="view">Представление грида.</param>
        public static void UpdateGroupPanelText(GridView view)
        {
            SetGroupPanelText(
                view.GroupPanelText.IndexOf('(') < 0
                    ? view.GroupPanelText
                    : view.GroupPanelText.Substring(0, view.GroupPanelText.IndexOf('(')), view);            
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

                if (val1 == null && val2 == null) return 0;
                if (val1 == null) return -1;
                if (val2 == null) return 1;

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
                else
                {
                    res = string.Compare(num1String, num2String, StringComparison.Ordinal);
                }
            }
            catch (Exception)
            {
                res = -1;
            }
            return res;
        }

        /// <summary>
        /// Устанавливает формат отображения количественных значений <see cref="amountFormat"/> во всех колонках <see cref="band"/>
        /// </summary>
        public void SetAmountFormat([NotNull] GridBand band, string amountFormat)
        {
            foreach (var column in band.Columns.OfType<GridColumn>())
            {
                SetAmountFormat(column, amountFormat);
            }
        }

        /// <summary>
        /// Устанавливает формат отображения количественных значений <see cref="amountFormat"/> в колонке <see cref="column"/>
        /// </summary>
        public void SetAmountFormat([NotNull] GridColumn column, string amountFormat)
        {
            if (column.DisplayFormat.FormatType != FormatType.Numeric)
            {
                return;
            }

            // формат
            SetColumnFormat(column, amountFormat);
        }

        public void SetDefaultCurrencyCaption([NotNull] GridBand band, string mainUnit, string currencyFormat)
        {
            // заголовок
            band.Caption = String.Format(band.Caption, mainUnit);

            foreach (var column in band.Columns.OfType<GridColumn>())
            {
                SetCurrencyCaption(column, mainUnit, currencyFormat);
            }
        }

        /// <summary>
        /// Устанавливает заголовок, tooltip формат отображения в ячейке и формат итога колонки, с учётом текущей настройки валюты в системе.
        /// </summary>
        /// <param name="column">колонка</param>
        /// <param name="mainUnit">имя валюты</param>
        /// <param name="currencyFormat">формат отображения значений</param>
        public void SetCurrencyCaption([NotNull] GridColumn column, string mainUnit, string currencyFormat)
        {
            // заголовок
            column.Caption = String.Format(column.Caption, mainUnit);

            // тултип
            if (!string.IsNullOrEmpty(column.ToolTip))
            {
                column.ToolTip = String.Format(column.ToolTip, mainUnit);
            }

            if (column.DisplayFormat.FormatType != FormatType.Numeric)
            {
                return;
            }

            // формат
            SetColumnFormat(column, currencyFormat);
        }

        /// <summary>
        /// Устанавливает формат отображения данных, итогов и групповых итогов колонки <see cref="column"/>
        /// </summary>
        /// <param name="column"></param>
        /// <param name="unitFormat"></param>
        private void SetColumnFormat([NotNull] GridColumn column, string unitFormat)
        {
            column.DisplayFormat.FormatType = FormatType.Numeric;
            column.DisplayFormat.FormatString = unitFormat;

            var editor = column.ColumnEdit as RepositoryItemTextEdit;
            if (editor != null)
            {
                editor.Mask.UseMaskAsDisplayFormat = true;
                editor.Mask.MaskType = MaskType.Numeric;
                editor.Mask.EditMask = unitFormat;
            }

            // Устанавливаем формат отображения итогов колонки
            var summaryFormat = column.SummaryItem.DisplayFormat;
            if (!summaryFormat.IsNullOrWhiteSpace())
            {
                column.SummaryItem.DisplayFormat = summaryFormatRexex.Replace(summaryFormat, unitFormat);
            }

            // Устанавливаем формат отображения групповых итогов колонки
            foreach (var view in Views)
            {
                var gridView = view as GridView;
                if (gridView == null || gridView.GroupSummary.IsEmpty())
                {
                    continue;
                }

                foreach (var summary in gridView.GroupSummary.OfType<GridGroupSummaryItem>())
                {
                    if (summary.FieldName != column.FieldName)
                    {
                        continue;
                    }

                    var groupSummaryFormat = summary.DisplayFormat;
                    if (groupSummaryFormat.IsNullOrEmpty())
                    {
                        continue;
                    }

                    summary.DisplayFormat = summaryFormatRegex.Replace(groupSummaryFormat, unitFormat);
                }
            }
        }

        /// <summary>
        /// Устанавливает заголовок, tooltip формат отображения в ячейке и формат итога колонки, с учётом текущей настройки валюты в системе.
        /// Изменения накладываются на все колонки band'а у которых DisplayFormat.FormatType = FormatType.Numeric
        /// </summary>
        public void SetDefaultCurrencyCaption([NotNull] GridBand band)
        {
            if (band == null)
            {
                return;
            }

            var mainUnit = CurrencyHelper.GuiCurrencyName;
            var currencyFormat = CurrencyHelper.GetFormat();

            // заголовок
            band.Caption = String.Format(band.Caption, mainUnit);

            foreach (var column in band.Columns.OfType<GridColumn>())
            {
                SetCurrencyCaption(column, mainUnit, currencyFormat);
            }
        }

        /// <summary>
        /// Устанавливает заголовок, tooltip формат отображения в ячейке и формат итога колонки, с учётом текущей настройки валюты в системе.
        /// </summary>
        /// <param name="fieldName">имя поля, текущей колонки</param>
        public void SetDefaultCurrencyCaption(string fieldName)
        {
            var view = MainView as GridView;

            if (view == null || view.Columns.Count <= 0 || view.Columns.ColumnByFieldName(fieldName) == null)
            {
                return;
            }

            var column = view.Columns[fieldName];

            var mainUnit = CurrencyHelper.GuiCurrencyName;
            var currencyFormat = CurrencyHelper.GetFormat();

            SetCurrencyCaption(column, mainUnit, currencyFormat);
        }

        /// <summary>
        /// Устанавливает заголовок, tooltip формат отображения в ячейке и формат итога колонки, с учётом текущей настройки валюты в системе.
        /// </summary>
        public void SetDefaultCurrencyCaption([NotNull] GridColumn column)
        {
            if (column == null)
            {
                return;
            }

            var mainUnit = CurrencyHelper.GuiCurrencyName;
            var currencyFormat = CurrencyHelper.GetFormat();

            SetCurrencyCaption(column, mainUnit, currencyFormat);
        }

        /// <summary>
        /// Устанавливает заголовок, tooltip формат отображения в ячейке и формат итога колонки, с учётом текущей настройки валюты в системе.
        /// </summary>
        /// <param name="column">колонка</param>
        /// <param name="mainUnit">имя валюты</param>
        /// <param name="currencyFormat">формат отображения значений</param>
        public void SetCurrencyCaption([NotNull] GridColumn column, string mainUnit, string currencyFormat)
        {
            if (column == null)
            {
                return;
            }

            // заголовок
            column.Caption = String.Format(column.Caption, mainUnit);

            // тултип
            if (!string.IsNullOrEmpty(column.ToolTip))
            {
                column.ToolTip = String.Format(column.ToolTip, mainUnit);
            }

            if (column.DisplayFormat.FormatType != FormatType.Numeric)
            {
                return;
            }

            // формат
            column.DisplayFormat.FormatType = FormatType.Numeric;
            column.DisplayFormat.FormatString = currencyFormat;

            var editor = column.ColumnEdit as RepositoryItemTextEdit;
            if (editor != null)
            {
                editor.Mask.UseMaskAsDisplayFormat = true;
                editor.Mask.MaskType = MaskType.Numeric;
                editor.Mask.EditMask = currencyFormat;
            }

            SetCurrencySummary(column, currencyFormat);
            SetGroupCurrencySummary(column, currencyFormat);
        }

        public void SetCurrencySummary([NotNull] GridColumn column, string unitFormat)
        {
            if (column == null)
            {
                return;
            }

            var summaryFormat = column.SummaryItem.DisplayFormat;
            if (!summaryFormat.IsNullOrWhiteSpace())
            {
                var regex = new Regex(@"n{1}\d+", RegexOptions.Compiled);
                column.SummaryItem.DisplayFormat = regex.Replace(summaryFormat, unitFormat);
            }
        }

        private void SetGroupCurrencySummary([NotNull] GridColumn column, string unitFormat)
        {
            foreach (var view in Views)
            {
                var gridView = view as GridView;
                if (gridView == null || gridView.GroupSummary.IsEmpty())
                {
                    continue;
                }

                var regex = new Regex(@"n{1}\d+", RegexOptions.Compiled);
                foreach (var summary in gridView.GroupSummary.OfType<GridGroupSummaryItem>())
                {
                    if (summary.FieldName != column.FieldName)
                    {
                        continue;
                    }

                    var summaryFormat = summary.DisplayFormat;
                    if (summaryFormat.IsNullOrEmpty())
                    {
                        continue;
                    }

                    
                    summary.DisplayFormat = regex.Replace(summaryFormat, unitFormat);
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
                for (var i = 0; i < view.RowCount; i++)
                {
                    var rowHandle = view.GetVisibleRowHandle(i);

                    if (view.IsValidRowHandle(rowHandle))
                    {
                        if (!view.IsGroupRow(rowHandle))
                        {
                            var r = view.GetRow(rowHandle);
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

            var size = e.Graphics.MeasureString(
                emptyGridLabel,
                emptyGridLabelFont);

            var x = (int)(((GridView)sender).GridControl.Bounds.Width - size.Width) / 2;
            var y = (int)(((GridView)sender).GridControl.Bounds.Height - size.Height) / 3;

            e.Graphics.DrawString(
                emptyGridLabel,
                emptyGridLabelFont,
                Brushes.Gray,
                x,
                y);
        }


        private void RestoGrid_FocusedViewChanged(object sender, ViewFocusEventArgs e)
        {
            if (MainView != null && clipboard != null)
            {
                clipboard.GridView = (GridView)MainView;
            }
        }

        private void RestoGrid_KeyDown(object sender, KeyEventArgs e)
        {
            var view = MainView as GridView;
            var allowCopy = false;
            var allowPaste = false;
            var allowCut = false;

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


            if (view == null) return;

            if (e.Control && (e.KeyCode == Keys.Insert || e.KeyCode == Keys.C) &&
                view.FocusedColumn != null && showClipboardMenu && allowCopy)
            {
                if (view.GetFocusedRowCellValue(view.FocusedColumn) != null)
                {
                    if (clipboard == null || MainView == null)
                        return;
                    //else if (clipboard == null && this.MainView != null)
                    //    clipboard = new RestoGridClipboardContainer((GridView)this.MainView);
                    clipboard.CopyToClipboard();
                    //Clipboard.SetText(view.GetFocusedRowCellValue(view.FocusedColumn).ToString());
                    e.Handled = true;
                }
            }
            else if (((e.Shift && e.KeyCode == Keys.Insert) ||
                (e.Control && e.KeyCode == Keys.V)) && showClipboardMenu && allowPaste)
            {
                if (clipboard == null || MainView == null)
                    return;
                MainView.HideEditor();
                clipboard.PasteFromClipBoard();
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.X && showClipboardMenu && allowCut)
            {
                if (clipboard == null || MainView == null)
                    return;
                clipboard.CutToClipBoard();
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
                    ContextAction(this, new ContextMenuActionArgs(view.FocusedRowHandle, ActionType.EDIT));
            }
            else if (view.FocusedColumn != null)
            {
                if (e.KeyCode == Keys.Left)
                {
                    var lastFocusableColumn = 0;

                    for (var i = view.Columns.Count - 1; i >= 0; i--)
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
                    var lastFocusableColumn = 0;

                    for (var i = 0; i < view.Columns.Count; i++)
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
            CheckInitilization();

            //в случае перетаскивания BandedGridColumn, объектом является GridBand
            var isColumn = e.DragObject is GridColumn || e.DragObject is GridBand;
            if (isColumn && e.DropInfo.Index < 0 && !columnsRemovingAvailable)
            {
                e.DropInfo.Valid = false;
            }
        }

        private void view_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            // Встроенный обработчик
            var view = MainView as GridView;
            if (view != null)
            {
                if (!view.IsRowSelected(e.RowHandle))
                {
                    var editable = false;

                    foreach (var column in view.Columns)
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
            }

            // Пользовательский обработчик
            var restoGridView = view as RestoGridView;
            if (restoGridView != null)
            {
                restoGridView.RaiseAfterRowCellStyle(e);
            }
        }

        private void view_MouseDown(object sender, MouseEventArgs e)
        {
            var view = MainView as GridView;
            var info = view.CalcHitInfo(e.Location);

            if (IsUsedFieldChooserInColumnPanel(info))
            {
                return;
            }

            if (e.Button == MouseButtons.Right && showContextMenu && view != null
                && (showDeleteMenuItem || showEditMenuItem || ShowClipboardMenu
                    || showAddMenuItem || (contextMenuItems != null && contextMenuItems.Count > 0)))
            {
                var showingContextMenu = OnShowingContextMenu;
                if (showingContextMenu != null)
                {
                    var cancelEventArgs = new CancelEventArgs(false);
                    showingContextMenu(this, cancelEventArgs);
                    if (cancelEventArgs.Cancel)
                        return;
                }

                menu.Items.Clear();
                RaisePopulateContextMenu(e);

                #region Copy / Paste / Cut

                if (ShowClipboardMenu && info.InRow && Clipboard != null && (MainView is RestoGridView ||
                                                               MainView is RestoBandedGridView))
                {
                    var isShowCopy = true;
                    var isShowPaste = true;
                    var isShowCut = true;

                    if (MainView is RestoGridView)
                    {
                        isShowCopy = (MainView as RestoGridView).AllowCopy;
                        isShowPaste = (MainView as RestoGridView).AllowPaste;
                        isShowCut = (MainView as RestoGridView).AllowCut;
                    }
                    else if (MainView is RestoBandedGridView)
                    {
                        isShowCopy = (MainView as RestoBandedGridView).AllowCopy;
                        isShowPaste = (MainView as RestoBandedGridView).AllowPaste;
                        isShowCut = (MainView as RestoBandedGridView).AllowCut;
                    }

                    if (isShowCopy)
                    {
                        var copyItem = menuItemsFactory.CreateCopyItem();
                        copyItem.Click += delegate
                                              {
                                                  Clipboard.CopyToClipboard();
                                              };
                        menu.Items.Add(copyItem);
                    }
                    if (isShowCut)
                    {
                        var cutItem = menuItemsFactory.CreateCutItem();
                        cutItem.Click += delegate
                                             {
                                                 Clipboard.CutToClipBoard();
                                             };
                        menu.Items.Add(cutItem);
                    }

                    if (isShowPaste)
                    {
                        var pasteItem = menuItemsFactory.CreatePasteItem();
                        pasteItem.Click += delegate
                                               {
                                                   Clipboard.PasteFromClipBoard();
                                               };
                        menu.Items.Add(pasteItem);
                    }
                }

                #endregion Copy / Paste / Cut

                if (showAddMenuItem)
                {
                    if (menu.Items.Count > 0)
                    {
                        menu.Items.Add("-");
                    }
                    var addItem = menuItemsFactory.CreateAddItem();
                    addItem.Click += delegate
                    {
                        if (ContextAction != null)
                            ContextAction(this, new ContextMenuActionArgs(info.RowHandle, ActionType.ADD));
                    };
                    menu.Items.Add(addItem);
                }

                if (info.RowHandle >= 0 && view.GetDataSourceRowIndex(info.RowHandle) >= 0)
                {
                    // Добавляем сепаратор.
                    if (!showAddMenuItem &&
                        menu.Items.Count > 0 &&
                        (showEditMenuItem || showDeleteMenuItem))
                    {
                        menu.Items.Add("-");
                    }

                    #region Add / Edit / Delete

                    if (showEditMenuItem)
                    {
                        var editItem = menuItemsFactory.CreateEditItem();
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
                        var deleteItem = menuItemsFactory.CreateDeleteItem();
                        deleteItem.Click += delegate
                                                {
                                                    if (ContextAction != null)
                                                        ContextAction(this,
                                                                      new ContextMenuActionArgs(info.RowHandle,
                                                                                                ActionType.REMOVE));
                                                };
                        menu.Items.Add(deleteItem);
                    }

                    #endregion Add / Edit / Delete

                    if (menu.Items.Count > 0
                        && contextMenuItems.Count > 0)
                    {
                        menu.Items.Add("-");
                    }
                }

                foreach (ToolStripItem item in contextMenuItems)
                {
                    menu.Items.Add(item);
                }
                var showContextMenuHandle = OnShowContextMenu;
                if (showContextMenuHandle != null)
                    showContextMenuHandle(this, e, menu.Items);
                menu.Show(this, e.Location);

            }
        }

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
                return;
            var info = view.CalcHitInfo(PointToClient(Cursor.Position));
            if (info.InRowCell && RowDoubleClicked != null && info.RowHandle >= 0 &&
                view.GetDataSourceRowIndex(info.RowHandle) >= 0)
                RowDoubleClicked(this, info.RowHandle);
        }

        private void chooser_DefaultLayoutClicked(object sender, EventArgs e)
        {
            if (DefaultLayoutClicked != null)
                DefaultLayoutClicked(sender, e);
            var view = MainView;
            if (view == null || !oldLayouts.ContainsKey(view))
                return;
            LoadLayout(oldLayouts[view], view);
            layoutHelper.SaveLayout();
        }

        private void view_HiddenEditor(object sender, EventArgs e)
        {
            CheckInitilization();
            if (sender is GridView)
            {
                var view = sender as GridView;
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
                var view = sender as GridView;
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
    }

    /// <summary>
    /// Аргумент события проверяющего можно ли перейти на следующую ячйку
    /// </summary>
    public class GoToNextCellArgs : EventArgs
    {
        public GridColumn Column;
        public bool Handled;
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
        public ActionType Action { get; private set; }
        public int RowHandle { get; private set; }

        public ContextMenuActionArgs(int rowHandle, ActionType action)
        {
            RowHandle = rowHandle;
            Action = action;
        }
    }

    public enum ActionType
    {
        ADD,
        EDIT,
        REMOVE,
        COPY,
        CUT,
        PASTE
    }
}