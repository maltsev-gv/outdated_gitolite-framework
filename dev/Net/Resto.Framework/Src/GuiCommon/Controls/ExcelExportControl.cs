using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using DevExpress.XtraTreeList;

using log4net;

using Resto.Framework.Common;
using Resto.Framework.Properties;
using Resto.Framework.UI.Common.ExcelExport;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Позволяет экспортировать данные в файл Microsoft Excel.
    /// 
    /// <para>
    /// Для экспорта в книгу Excel необходимо установить экземпляру класса data source 
    /// и вызвать один из public методов экспорта.
    /// </para>
    /// 
    /// <para>
    /// Для применения дополнительных пост-обработчиков к полученным книгам Excel 
    /// используйте свойство <see cref="AdditionalProcessors"/>.
    /// </para>
    /// 
    /// </summary>
    public partial class ExcelExportControl : XtraUserControl
    {
        #region Enums

        public enum ButtonViewMode
        {
            /// <summary>
            /// Элемент отображается в виде кнопки
            /// </summary>
            SingleButton,

            /// <summary>
            /// Элемен отображается в виде выпадающего меню
            /// </summary>
            Menu
        }

        #endregion

        #region Fields

        private static readonly ILog LOG = LogManager.GetLogger(typeof (ExcelExportControl));

        private readonly IList<GridView> additionalDataSources = new List<GridView>();

        private readonly PrintingSystem ps = new PrintingSystem();

        private IPrintable dataSource;

        private GridControl grid;

        private PrintableComponentLink link;

        private TreeList list;

        private ButtonViewMode mode = ButtonViewMode.SingleButton;

        /// <summary>
        /// Контекстное меню. Отображается в режиме элемента <see cref="Menu"/>
        /// </summary>
        private ContextMenuStrip popupMenu;

        #endregion

        #region Constructors

        public ExcelExportControl()
        {
            InitializeComponent();
            DoSetMode(ButtonViewMode.SingleButton);
            Load += ExcelExportControl_Load;
        }

        [Obsolete("Use ExcelExportControl(IPrintable dataSource, string header) constructor")]
        public ExcelExportControl(GridControl grid, string header)
            : this()
        {
            Grid = grid;
            Header = header;
        }

        [Obsolete("Use ExcelExportControl(IPrintable dataSource, string header) constructor")]
        public ExcelExportControl(TreeList list, string header)
            : this()
        {
            List = list;
            Header = header;
        }

        public ExcelExportControl(IPrintable dataSource, string header)
        {
            DataSource = dataSource;
            Header = header;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Текст, отображаемый на кнопке
        /// </summary>
        [Browsable(true)]
        [Category("Айко")]
        [Localizable(true)]
        [Description("Текст, отображаемый на кнопке")]
        public string Caption
        {
            get { return Button.Text; }
            set { Button.Text = value; }
        }

        /// <summary>
        /// Режим отображения компонента (кнопка или выпадающее меню)
        /// </summary>
        [Browsable(true)]
        [Category("Айко")]
        [DefaultValue(ButtonViewMode.SingleButton)]
        [Description("Режим отображения компонента (кнопка или выпадающее меню)")]
        public ButtonViewMode Mode
        {
            get { return mode; }
            set
            {
                if (mode == value)
                {
                    return;
                }
                DoSetMode(value);
            }
        }

        /// <summary>
        /// Элемент печати "Дерево"
        /// </summary>
        [DefaultValue(null)]
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Obsolete("Use ExcelExportControl.DataSource property")]
        public TreeList List
        {
            get { return list; }
            set { list = value; }
        }

        /// <summary>
        /// Элемент печати "Таблица"
        /// </summary>
        [DefaultValue(null)]
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Obsolete("Use ExcelExportControl.DataSource property")]
        public GridControl Grid
        {
            get { return grid; }
            set { grid = value; }
        }

        /// <summary>
        /// Источник данных 
        /// </summary>
        [DefaultValue(null)]
        public IPrintable DataSource
        {
            get { return dataSource; }
            set
            {
                dataSource = value;
                InitPrintableLink(dataSource);
            }
        }

        /// <summary>
        /// Коллекция наборов данных, которые будут представлены на отдельных
        /// листах Excel (sheet). Вид представления указывается через <see cref="DataSource"/>
        /// </summary>
        [DefaultValue(null)]
        public IList<ExcelSheetInfo> Sheets { get; set; }

        /// <summary>
        /// Задает набор пост-обработчиков книг Excel, которые будут выполнены после экспорта.
        /// Может быть null, если дополнительная обработка не нужна.
        /// </summary>
        [DefaultValue(null)]
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IEnumerable<IWorkbookPostProcessor> AdditionalProcessors { get; set; }

        /// <summary>
        /// Текст, отображаемый в шапке отчета
        /// </summary>
        [Browsable(true)]
        [Category("Айко")]
        [Localizable(true)]
        [Description("Текст, отображаемый в шапке отчета")]
        public string Header { get; set; }

        /// <summary>
        /// Функция, определяющая фильтрацию выводимых данных
        /// (фильтрация дополнительная к той что отображает грид)
        /// </summary>
        public Func<object, bool> Filter { get; set; }

        /// <summary>
        /// Дополнительные строки, выводимые в шапке отчета
        /// В отличие от <see cref="Header"/> печатаются более мелким шрифтом
        /// </summary>
        [DefaultValue(null)]
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string[] HeaderDetails { get; set; }

        /// <summary>
        /// Дополнительные гриды с данными.
        /// </summary>
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IList<GridView> AdditionalDataSources
        {
            get { return additionalDataSources; }
        }

        /// <summary>
        /// Признак использования форматирования при экспорта в старом формате.
        /// </summary>
        [DefaultValue(false)]
        public bool UseCurrentFormat { get; set; }

        /// <summary>
        /// Признак использования только старого экспорта.
        /// </summary>
        [DefaultValue(false)]
        public bool UseDefaultExport { get; set; }

        /// <summary>
        /// Кнопка элемента 
        /// Добавлена в свойства для возможности дополнительной настройки при необходимости
        /// </summary>
        public SimpleButton ExportButton
        {
            get { return Button; }
        }

        #endregion

        #region Events

        /// <summary>
        /// Событие генерируется перед формированием отчета
        /// </summary>
        public event Action AfterExport;

        /// <summary>
        /// Событие генерируется после формирования отчета
        /// </summary>
        public event Action BeforeExport;

        public event CreateAreaEventHandler LinkCreateDetailArea;

        public event CreateAreaEventHandler LinkCreateDetailFooterArea;

        public event CreateAreaEventHandler LinkCreateDetailHeaderArea;

        public event CreateAreaEventHandler LinkCreateInnerPageFooterArea;

        public event CreateAreaEventHandler LinkCreateInnerPageHeaderArea;

        public event CreateAreaEventHandler LinkCreateReportFooterArea;

        public event CreateAreaEventHandler LinkCreateReportHeaderArea;

        #endregion

        #region Methods

        /// <summary>
        /// Завершена инициализация элемента WinForms 
        /// </summary>
        private void ExcelExportControl_Load(object sender, EventArgs e)
        {
            Button.Enabled = true;
        }

        /// <summary>
        /// Генерация события "LinkCreateReportFooterArea"
        /// </summary>
        private void link_CreateReportFooterArea(object sender, CreateAreaEventArgs e)
        {
            if (LinkCreateReportFooterArea != null)
            {
                LinkCreateReportFooterArea(sender, e);
            }
        }

        /// <summary>
        /// Генерация события "LinkCreateInnerPageHeaderArea"
        /// </summary>
        private void link_CreateInnerPageHeaderArea(object sender, CreateAreaEventArgs e)
        {
            if (LinkCreateInnerPageHeaderArea != null)
            {
                LinkCreateInnerPageHeaderArea(sender, e);
            }
        }

        /// <summary>
        /// Генерация события "LinkCreateInnerPageFooterArea"
        /// </summary>
        private void link_CreateInnerPageFooterArea(object sender, CreateAreaEventArgs e)
        {
            if (LinkCreateInnerPageFooterArea != null)
            {
                LinkCreateInnerPageFooterArea(sender, e);
            }
        }

        /// <summary>
        /// Генерация события "LinkCreateDetailHeaderArea"
        /// </summary>
        private void link_CreateDetailHeaderArea(object sender, CreateAreaEventArgs e)
        {
            if (LinkCreateDetailHeaderArea != null)
            {
                LinkCreateDetailHeaderArea(sender, e);
            }
        }

        /// <summary>
        /// Генерация события "LinkCreateDetailFooterArea"
        /// </summary>
        private void link_CreateDetailFooterArea(object sender, CreateAreaEventArgs e)
        {
            if (LinkCreateDetailFooterArea != null)
            {
                LinkCreateDetailFooterArea(sender, e);
            }
        }

        /// <summary>
        /// Генерация события "LinkCreateDetailArea"
        /// </summary>
        private void link_CreateDetailArea(object sender, CreateAreaEventArgs e)
        {
            if (LinkCreateDetailArea != null)
            {
                LinkCreateDetailArea(sender, e);
            }
        }

        /// <summary>
        /// Инициализация модуля генерации печати DevExpress
        /// </summary>
        private void InitPrintableLink(IPrintable printable)
        {
            link = new PrintableComponentLink(ps) { Component = printable };
            link.CreateReportHeaderArea += link_CreateReportHeaderArea;
            link.CreateDetailArea += link_CreateDetailArea;
            link.CreateDetailFooterArea += link_CreateDetailFooterArea;
            link.CreateDetailHeaderArea += link_CreateDetailHeaderArea;
            link.CreateInnerPageFooterArea += link_CreateInnerPageFooterArea;
            link.CreateInnerPageHeaderArea += link_CreateInnerPageHeaderArea;
            link.CreateReportFooterArea += link_CreateReportFooterArea;
            link.Margins = new Margins(10, 10, 10, 10);
            link.Landscape = true;
        }

        /// <summary>
        /// Установка режима отображения компонента
        /// </summary>
        private void DoSetMode(ButtonViewMode newValue)
        {
            switch (newValue)
            {
                case ButtonViewMode.SingleButton:
                    if (Button != null)
                    {
                        Button.Image = Resources.Excel;
                        Button.ImageLocation = ImageLocation.Default;
                        Button.Click -= Button_Click_MenuMode;
                        Button.Click += Button_Click_SingleMode;
                        popupMenu = null;
                    }
                    break;
                case ButtonViewMode.Menu:
                    if (Button != null)
                    {
                        Button.Image = Resources.Down;
                        Button.ImageLocation = ImageLocation.MiddleRight;
                        Button.Click -= Button_Click_SingleMode;
                        Button.Click += Button_Click_MenuMode;

                        InitPopupMenu();
                    }
                    break;
                default:
                    throw new NotSupportedException("Unsupported ButtonViewMode: " + newValue);
            }

            mode = newValue;
        }

        /// <summary>
        /// Инициализация контекстного меню
        /// </summary>
        private void InitPopupMenu()
        {
            popupMenu = new ContextMenuStrip();
            popupMenu.Items.Add(new ToolStripMenuItem(Resources.ExcelExportToXLS, null, (s, e) => Export()));
            popupMenu.Items.Add(new ToolStripMenuItem(Resources.ExcelExportToXLSX, null, (s, e) => Export(true)));
        }

        /// <summary>
        /// Обработка события "CreateReportHeaderArea"
        /// </summary>
        private void link_CreateReportHeaderArea(object sender, CreateAreaEventArgs e)
        {
            if (!String.IsNullOrEmpty(Header))
            {
                //e.Graph.StringFormat = new BrickStringFormat(StringAlignment.Near);
                //e.Graph.Font = new Font("Tahoma", 14, FontStyle.Bold);
                //RectangleF rec = new RectangleF(0, 0, e.Graph.ClientPageSize.Width, 30);
                //e.Graph.DrawString(Header, Color.Black, rec, BorderSide.None);
            }
            else if (LinkCreateReportHeaderArea != null)
            {
                LinkCreateReportHeaderArea(sender, e);
            }
        }

        /// <summary>
        /// Обработка события "Нажата кнопка 'Печать'"
        /// </summary>
        private void Button_Click_SingleMode(object sender, EventArgs e)
        {
            Export();
        }

        /// <summary>
        /// Обработка события "Нажата кнопка выпадающего меню"
        /// </summary>
        private void Button_Click_MenuMode(object sender, EventArgs e)
        {
            // Отображение выпадающего меню под кнопкой
            popupMenu.Show(Button, 0, Button.Height);
        }

        /// <summary>
        /// Проверка нажатия кнопки "Shift"
        /// Используется при проверке режима печати. Если нажат "Shift", 
        /// то печать выполняется в режиме совместимости со старыми версиями
        /// </summary>
        private static bool CtrlShiftPressed()
        {
            return
                ((ModifierKeys & Keys.Shift) == Keys.Shift) &&
                ((ModifierKeys & Keys.Control) == Keys.Control);
        }

        /// <summary>
        /// Генерация имени файла экспрота
        /// </summary>
        public static string GetExportFileName()
        {
            string fileName;

            try
            {
                fileName = TabManager.INSTANCE.GetTabCaption(TabManager.INSTANCE.GetCurrentTabId()) + Resources.ExcelExportControlDefaultExcelFileExtension;
            }
            catch
            {
                fileName = GuidGenerator.Next() + Resources.ExcelExportControlDefaultExcelFileExtension;
            }

            return OfficeHelper.GetNormalizeFilePath(OfficeHelper.TEMP_FOLDER_RESTO, fileName);
        }

        /// <summary>
        /// Генерация имен файлов для дополнительных (по отношении к основному) таблиц Grid
        /// настроенных в <see cref="AdditionalDataSources"/>
        /// </summary>
        private string GetAdditionalFileName(int num)
        {
            string pathToFile = GetExportFileName();
            string mainFileName = Path.GetFileNameWithoutExtension(pathToFile);
            string ext = Path.GetExtension(pathToFile);
            string path = Path.GetDirectoryName(pathToFile);

            return ExcelHelper.ExcelInstalled() ?
                Path.GetTempFileName() :
                Path.Combine(path, string.Format("{0}({1}){2}", mainFileName, num, ext));
        }

        /// <summary>
        /// Проверка прикрепленных к компоненту источников данных
        /// </summary>
        private void CheckObsoleteDataSources()
        {
            if (DataSource == null)
            {
                DataSource = list;
            }
            if (dataSource == null)
            {
                DataSource = grid;
            }
            if (dataSource == null)
            {
                throw new RestoException("ExcelExportControl.DataSource property must be defined.");
            }
        }

        /// <summary>
        /// Приведение типа источника данных к GridView
        /// </summary>
        private GridView CastDataSourceToGridView()
        {
            if ((link.Component is GridControl) ||
                (link.Component.GetType().IsSubclassOf(typeof (GridControl))))
            {
                return ((GridControl)link.Component).DefaultView as GridView;
            }

            return link.Component as GridView;
        }

        /// <summary>
        /// Извлечение из view таблицы данных в виде списка
        /// </summary>
        private IList GetVisibleData(GridView view)
        {
            if (view == null || view.DataSource == null || !(view.DataSource is IList))
            {
                return new List<object>();
            }

            var localDataSource = (IList)view.DataSource;

            var src = localDataSource
                .Cast<object>()
                .Where(data => view.GetRowHandle(localDataSource.IndexOf(data)) > -1 && (Filter == null || Filter(data)));

            var type = view.DataSource.GetType();

            if (type.IsGenericType)
            {
                var collectionType = typeof (List<>).MakeGenericType(type.GetGenericArguments());
                var typedCollection = (IList)Activator.CreateInstance(collectionType);
                src.ForEach(c => typedCollection.Add(c));
                return typedCollection;
            }

            return src.ToList();
        }

        /// <summary> 
        /// Выполнение экспорта в Excel (с использованием <see cref="ExcelExportHelper"/>
        /// </summary>
        /// <remarks>
        /// Более гибкий вариант настройки внешнего вида результирующего отчета, по отношению к экспорту с 
        /// использованием всроенных механизнов DevExpress
        /// </remarks>
        private void PerformGridExport(GridView view, string exportFilePath, ICollection<GridView> additionalViews, bool showProgressForm)
        {
            if (additionalViews == null)
            {
                throw new ArgumentNullException("additionalViews");
            }

            if (view.VisibleColumns.Count > ExcelHelper.MAX_XLS_COLUMNS_COUNT)
            {
                GuiUtil.ShowWarningMessage(this, Resources.ExcelExportControlMaxColumnErrorMessage);
                return;
            }

            // .. вызываем механизм экпорта для гридов
            bool showExcel = !(additionalViews.Count > 0) && showProgressForm;

            ExportModes exportModes = !showExcel ? ExportModes.RestoreMasks |
                                                   ExportModes.HorzAutoFit | ExportModes.VertAutoFit | ExportModes.AutoScale : ExportModes.Default;

            // Если "Sheets" настроены внешним приложением, то используются они, иначе, формируются на основании
            // собирательных данных: view (data), header, captionDetail
            IList<ExcelSheetInfo> sheets;

            if (Sheets == null)
            {
                string header = Header;
                if (String.IsNullOrEmpty(header))
                {
                    string tabId = TabManager.INSTANCE.GetCurrentTabId();
                    header = TabManager.INSTANCE.GetTabCaption(tabId);
                }
                List<string> captionDetails = HeaderDetails == null ? null : new List<string>(HeaderDetails);

                // Упаковка данных в объекты "Sheet"
                sheets = new List<ExcelSheetInfo>
                {
                    new ExcelSheetInfo
                    {
                        Data = GetVisibleData(view),
                        Caption = header,
                        CaptionDetails = captionDetails
                    }
                };
            }
            else
            {
                // Данные настроены внешним модулем
                sheets = Sheets;
            }

            IList<string> exportedFiles = ExcelExportHelper.ExportToExcel(
                exportFilePath,
                view,
                sheets,
                exportModes,
                showExcel,
                MainFormInstance.MainForm,
                showProgressForm,
                AdditionalProcessors);

            // нет информации о сгенерированых файлах - выходим без добавления
            if ((exportedFiles == null) || (exportedFiles.Count == 0))
            {
                if (showExcel)
                {
                    GuiUtil.ShowErrorMessage(this, Resources.ExcelExportControlNoDataForExport);
                }
                return;
            }

            if (additionalViews.Count == 0)
            {
                return; // нет дополнительных гридов - выходим
            }

            // берем последний файл для добавления
            List<string> addViewFiles = new List<string> { exportedFiles[exportedFiles.Count - 1] };
            int i = 0;
            foreach (GridView addView in additionalViews)
            {
                string addViewFilePath = GetAdditionalFileName(++i);

                var sheetInfo = new ExcelSheetInfo
                {
                    Data = GetVisibleData(addView),
                    Caption = string.Empty,
                };

                exportedFiles = ExcelExportHelper.ExportToExcel(
                    addViewFilePath, 
                    addView,
                    new [] {sheetInfo},
                    ExportModes.RestoreMasks | ExportModes.HorzAutoFit | ExportModes.VertAutoFit | ExportModes.AutoScale,
                    false,
                    MainFormInstance.MainForm,
                    showProgressForm,
                    AdditionalProcessors);

                addViewFiles.AddRange(exportedFiles);
            }

            if (!ExcelHelper.ExcelInstalled())
            {
                ExcelFilesPostprocessor.OpenXlsFilesWithoutExcel(addViewFiles);
                return;
            }
            CultureInfo oldCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            ExcelHelper hlp = new ExcelHelper(false);
            object appObj = null;
            try
            {
                appObj = hlp.GetOfficeObject();
                OfficeHelper.SetScreenUpdating(appObj, false);
                ExcelHelper.SetUserControl(appObj, false);

                foreach (var fileName in addViewFiles)
                {
                    object workbook = hlp.LoadFile(appObj, fileName, false);
                    OfficeHelper.ReleaseComReference(ref workbook);
                }
                // мерджим все открытые книги в одну (первую)
                ExcelHelper.MergeWorkbooks(appObj, true);

                ExcelHelper.ActivateFirstSheet(appObj);
                object firstWorkbook = ExcelHelper.GetFirstWorkbook(appObj);
                hlp.SaveChanges(appObj, firstWorkbook, addViewFiles[0]);
                OfficeHelper.ReleaseComReference(ref firstWorkbook);

                ExcelHelper.SetUserControl(appObj, true);
                OfficeHelper.SetScreenUpdating(appObj, true);

                // показываем Excel
                OfficeHelper.SetObjectVisible(appObj, true);
                // Освобождаем COM-ссылку
                OfficeHelper.ReleaseComReference(ref appObj);
            }
            catch (ThreadAbortException)
            {
                hlp.CloseOfficeObj(ref appObj);
            }
            finally
            {
                hlp.Dispose();
                Thread.CurrentThread.CurrentCulture = oldCulture;
            }
        }

        /// <summary>
        /// Выполнение экспорта в Excel (стандартные средства DevExpress)
        /// </summary>
        private void PerformDefaultExport(string exportFilePath, bool isGridView, bool exportToXlsx = false)
        {
            if (ExportParams.ChangeFileName)
                exportFilePath = ExportParams.GetFileNameWithDateTime(exportFilePath);

            // .. экпортируем с помощью стандартного механизма DevExpress
            link.CreateDocument();
            try
            {
                if (exportToXlsx)
                {
                    link.PrintingSystem.ExportToXlsx(exportFilePath, new XlsxExportOptions { TextExportMode = !UseCurrentFormat ? TextExportMode.Value : TextExportMode.Text });
                }
                else
                {
                    link.PrintingSystem.ExportToXls(exportFilePath, new XlsExportOptions { TextExportMode = !UseCurrentFormat ? TextExportMode.Value : TextExportMode.Text });
                }
            }
            catch (Exception e)
            {
                if (LOG.IsErrorEnabled)
                {
                    LOG.Error(e);
                }
                GuiUtil.ShowErrorMessage(this, Resources.ExcelExportControlDefaultExportErrorMessage);
                return;
            }

            // Если Excel установлен
            if (ExcelHelper.ExcelInstalled())
            {
                // .. открываем полученный файл
                // создаем объект Excel
                var hlp = new ExcelHelper(false);
                object excelObj = null;
                object workbook = null;
                object sheet = null;
                CultureInfo oldCulture = Thread.CurrentThread.CurrentCulture;
                try
                {
                    excelObj = hlp.OpenFile(exportFilePath, false, false);
                    Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");

                    workbook = ExcelHelper.GetFirstWorkbook(excelObj);
                    sheet = ExcelHelper.GetSheet(workbook, 1);

                    // Автовыравнивание в Excel работает только для необъединенных ячеек (http://support.microsoft.com/kb/212010/ru)
                    // При экспорте TreeView формируются объединенные ячейки, после применения автовыравнивание к котором, получается 
                    // не наглядный вид
                    if (isGridView)
                    {
                        // .. пытаемся применить автовыравнивание
                        ExcelHelper.AutofitColumns(excelObj, sheet);
                        ExcelHelper.AutofitRows(excelObj, sheet);
                    }

                    // .. выбираем ориентацию страницы
                    ExcelHelper.PerformAutoScale(excelObj, sheet);
                    ExcelHelper.ActivateFirstCell(sheet);
                    // .. вставляем заголовок
                    if (!string.IsNullOrEmpty(Header))
                    {
                        if (HeaderDetails == null)
                        {
                            HeaderDetails = new[] { string.Empty };
                        }
                        ExcelHelper.InsertCaption(excelObj, sheet, Header, new List<string>(HeaderDetails));
                    }

                    OfficeHelper.SetObjectVisible(excelObj, true);

                    hlp.SaveChanges(excelObj, workbook, exportFilePath);
                }
                finally
                {
                    OfficeHelper.ReleaseComReference(ref sheet);
                    OfficeHelper.ReleaseComReference(ref workbook);
                    OfficeHelper.ReleaseComReference(ref excelObj);
                    hlp.Dispose();
                    Thread.CurrentThread.CurrentCulture = oldCulture;
                }
            }
            else
            {
                // Если Excel не установлен пытаемся открыть файл с помощью ассоциированной программы
                ExcelFilesPostprocessor.OpenXlsFilesWithoutExcel(new[] { exportFilePath });
            }
        }

        /// <summary>
        /// Выполнить экспорт в Excel
        /// </summary>
        public void Export(bool exportToXlsx = false)
        {
            // формируем имя файла для экпорта
            ExportParams.ChangeFileName = true;
            DoExport(GetExportFileName(), true, exportToXlsx);
        }

        /// <summary>
        /// Выполнить экспорт в Excel с указанием имени файла
        /// </summary>
        public void Export(string path, bool showProgressForm, bool exportToXlsx = false)
        {
            ExportParams.ChangeFileName = false;
            DoExport(path, showProgressForm, exportToXlsx);
        }

        /// <summary>
        /// Выполнение экспорта
        /// </summary>
        private void DoExport(string path, bool showProgressForm, bool exportToXlsx = false)
        {
            OfficeHelper.CreateTempFolderResto();

            // вызываем пользовательский обработчик подготовки исходного объекта к экспорту
            if (BeforeExport != null)
            {
                BeforeExport();
            }

            try
            {
                // *** пока старые свойства присутсвуют - их нужно учитывать
                // Убрать после удаления obsolete свойств!
                CheckObsoleteDataSources();

                // пытаемся преобразовать компонент с данными для экспорта к типу GridView
                // (для этого типа доступные наиболее продвинутые опции экспорта)
                GridView view = CastDataSourceToGridView();

                // если нужно проэкпортировать GridView и не запрошено использование старого режима
                // (не нажато Ctrl + Shift + Pressed)..
                if ((view != null) && (!CtrlShiftPressed()) && !UseDefaultExport)
                {
                    PerformGridExport(view, path, additionalDataSources, showProgressForm);
                }
                    // если нужно проэкспортировать не GridView или запрошено использование старого режима
                else
                {
                    PerformDefaultExport(path, view != null, exportToXlsx);
                }
            }
            finally
            {
                // вызываем пользовательский обработчик завершения экспорта
                if (AfterExport != null)
                {
                    AfterExport();
                }
            }
        }

        #endregion
    }
}