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
using Resto.Framework.Common;
using Resto.Framework.Properties;
using Resto.Framework.UI.Common.ExcelExport;
using log4net;

namespace Resto.Framework.UI.Common
{
    public delegate void ExcelExportCallback(string filename);
    public delegate void BeforeExport();
    public delegate void AfterExport();

    public enum ExcelExportControlMode
    {
        SINGLE_BUTTON,
        MENU
    }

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
        private static readonly ILog LOG = LogManager.GetLogger(typeof(ExcelExportControl));

        private GridControl _grid;
        private TreeList _list;

        private IPrintable dataSource;

        private readonly IList<GridView> additionalDataSources = new List<GridView>();

        private readonly PrintingSystem ps = new PrintingSystem();
        private PrintableComponentLink link;
        public event CreateAreaEventHandler Link_CreateDetailArea;
        public event CreateAreaEventHandler Link_CreateDetailFooterArea;
        public event CreateAreaEventHandler Link_CreateDetailHeaderArea;
        public event CreateAreaEventHandler Link_CreateInnerPageFooterArea;
        public event CreateAreaEventHandler Link_CreateInnerPageHeaderArea;
        public event CreateAreaEventHandler Link_CreateReportFooterArea;
        public event CreateAreaEventHandler Link_CreateReportHeaderArea;
        public event BeforeExport BeforeExport;
        public event AfterExport AfterExport;

        public ExcelExportControl()
        {
            InitializeComponent();
            DoSetMode(ExcelExportControlMode.SINGLE_BUTTON);
            Load += ExcelExportControl_Load;
        }

        void ExcelExportControl_Load(object sender, EventArgs e)
        {
            Button.Enabled = true;
        }

        [Localizable(true)]
        public string Caption
        {
            get { return Button.Text; }
            set { Button.Text = value; }
        }

        #region Constructor(s)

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

        #region events

        private void link_CreateReportFooterArea(object sender, CreateAreaEventArgs e)
        {
            if (Link_CreateReportFooterArea != null)
                Link_CreateReportFooterArea(sender, e);
        }

        private void link_CreateInnerPageHeaderArea(object sender, CreateAreaEventArgs e)
        {
            if (Link_CreateInnerPageHeaderArea != null)
                Link_CreateInnerPageHeaderArea(sender, e);
        }

        private void link_CreateInnerPageFooterArea(object sender, CreateAreaEventArgs e)
        {
            if (Link_CreateInnerPageFooterArea != null)
                Link_CreateInnerPageFooterArea(sender, e);
        }

        private void link_CreateDetailHeaderArea(object sender, CreateAreaEventArgs e)
        {
            if (Link_CreateDetailHeaderArea != null)
                Link_CreateDetailHeaderArea(sender, e);
        }

        private void link_CreateDetailFooterArea(object sender, CreateAreaEventArgs e)
        {
            if (Link_CreateDetailFooterArea != null)
                Link_CreateDetailFooterArea(sender, e);
        }

        private void link_CreateDetailArea(object sender, CreateAreaEventArgs e)
        {
            if (Link_CreateDetailArea != null)
                Link_CreateDetailArea(sender, e);
        }

        #endregion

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

        private ExcelExportControlMode mode = ExcelExportControlMode.SINGLE_BUTTON;

        [DefaultValue(ExcelExportControlMode.SINGLE_BUTTON)]
        public ExcelExportControlMode Mode {
            get { return mode; }
            set
            {
                if (mode == value) return;
                DoSetMode(value);
            }
        }

        private void DoSetMode(ExcelExportControlMode newValue)
        {
            switch (newValue)
            {
                case ExcelExportControlMode.SINGLE_BUTTON:
                    if (Button != null)
                    {
                        Button.Image = Resources.Excel;
                        Button.ImageLocation = ImageLocation.Default;
                        Button.Click -= Button_Click_MenuMode;
                        Button.Click += Button_Click_SingleMode;
                        popupMenu = null;
                    }
                    break;
                case ExcelExportControlMode.MENU:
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
                    throw new NotSupportedException("Unsupported ExcelExportControlMode: " + newValue);
            }

            mode = newValue;
        }

        private void InitPopupMenu()
        {
            popupMenu = new ContextMenuStrip();
            popupMenu.Items.Add(new ToolStripMenuItem(Resources.ExcelExportToXLS, null, (s, e) => Export()));
            popupMenu.Items.Add(new ToolStripMenuItem(Resources.ExcelExportToXLSX, null, (s, e) => Export(true)));
        }

        [DefaultValue(null)]
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Obsolete("Use ExcelExportControl.DataSource property")]
        public TreeList List
        {
            get { return _list; }
            set { _list = value; }
        }

        [DefaultValue(null)]
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Obsolete("Use ExcelExportControl.DataSource property")]
        public GridControl Grid
        {
            get { return _grid; }
            set { _grid = value; }
        }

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
        /// Задает набор пост-обработчиков книг Excel, которые будут выполнены после экспорта.
        /// Может быть null, если дополнительная обработка не нужна.
        /// </summary>
        [DefaultValue(null)]
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IEnumerable<IWorkbookPostProcessor> AdditionalProcessors { get; set; }

        [Localizable(true)]
        public string Header { get; set; }
        /// <summary>
        /// Функция, определяющая фильтрацию выводимых данных
        /// (фильтрация дополнительная к той что отображает грид)
        /// </summary>
        public Func<object, bool> Filter { get; set; }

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
        /// Признак использования форматирования при экспорте в старом формате.
        /// </summary>
        [DefaultValue(false)]
        public bool UseCurrentFormat { get; set; }

        /// <summary>
        /// Признак использования только старого экспорта.
        /// </summary>
        [DefaultValue(false)]
        public bool UseDefaultExport { get; set; }

        private void link_CreateReportHeaderArea(object sender, CreateAreaEventArgs e)
        {
            if (!String.IsNullOrEmpty(Header))
            {
                //e.Graph.StringFormat = new BrickStringFormat(StringAlignment.Near);
                //e.Graph.Font = new Font("Tahoma", 14, FontStyle.Bold);
                //RectangleF rec = new RectangleF(0, 0, e.Graph.ClientPageSize.Width, 30);
                //e.Graph.DrawString(Header, Color.Black, rec, BorderSide.None);
            }
            else if (Link_CreateReportHeaderArea != null)
                Link_CreateReportHeaderArea(sender, e);
        }

        private void Button_Click_SingleMode(object sender, EventArgs e)
        {
            Export();
        }

        private ContextMenuStrip popupMenu;

        private void Button_Click_MenuMode(object sender, EventArgs e)
        {
            popupMenu.Show(Button, 0, Button.Height);
        }

        private static bool CtrlShiftPressed()
        {
            return
                ((ModifierKeys & Keys.Shift) == Keys.Shift) &&
                ((ModifierKeys & Keys.Control) == Keys.Control);
        }

        private const string exportFileNameWithDateTimeFormat = "{0}{{{1}}}{2}";
        private const string exportFileNameFormat = "{0}{1}";

        public static string GetExportFileName(bool fileNameWithDateTime = false)
        {
            string fileName;
            try
            {
                if (fileNameWithDateTime)
                    fileName = string.Format(exportFileNameWithDateTimeFormat,
                        TabManager.INSTANCE.GetTabCaption(TabManager.INSTANCE.GetCurrentTabId()),
                        DateTime.Now.ToString("yyyy-MM-dd HH.mm"), Resources.ExcelExportControlDefaultExcelFileExtension);
                else
                    fileName = string.Format(exportFileNameFormat,
                        TabManager.INSTANCE.GetTabCaption(TabManager.INSTANCE.GetCurrentTabId()),
                        Resources.ExcelExportControlDefaultExcelFileExtension);
            }
            catch
            {
                if (fileNameWithDateTime)
                    fileName =
                        string.Format(exportFileNameWithDateTimeFormat,
                        GuidGenerator.Next(), DateTime.Now.ToString("yyyy-MM-dd HH.mm"), Resources.ExcelExportControlDefaultExcelFileExtension);
                else
                    fileName = string.Format(exportFileNameFormat,
                        GuidGenerator.Next(), Resources.ExcelExportControlDefaultExcelFileExtension);
            }
            return OfficeHelper.GetNormalizeFilePath(OfficeHelper.TEMP_FOLDER_RESTO, fileName);
        }

        private string GetExportFileNameForCurrentControl()
        {
            return GetExportFileName(ExportFileNameWithDateTime);
        }

        /// <summary>
        /// Задаем имя экспортируемого отчета в виде 'НАЗВАНИЕ_ТАБА{ДАТА_С_МИНУТАМИ}.xls'
        /// </summary>
        [DefaultValue(false)]
        public bool ExportFileNameWithDateTime { get; set; }

        private void CheckObsoleteDataSources()
        {
            if (DataSource == null)
            {
                DataSource = _list;
            }
            if (dataSource == null)
            {
                DataSource = _grid;
            }
            if (dataSource == null)
            {
                throw new RestoException("ExcelExportControl.DataSource property must be defined.");
            }
        }

        private GridView CastDataSourceToGridView()
        {
            if ((link.Component is GridControl) ||
                (link.Component.GetType().IsSubclassOf(typeof(GridControl))))
            {
                return ((GridControl)link.Component).DefaultView as GridView;
            }
            return link.Component as GridView;
        }

        private void PerformGridExport(GridView view, string exportFilePath, ICollection<GridView> additionalViews, bool showProgressForm)
        {
            if (additionalViews == null)
                throw new ArgumentNullException("additionalViews");

            if (view.VisibleColumns.Count > ExcelHelper.MAX_XLS_COLUMNS_COUNT)
            {
                GuiUtil.ShowWarningMessage(this, Resources.ExcelExportControlMaxColumnErrorMessage);
                return;                
            }

            string header = Header;
            if (String.IsNullOrEmpty(header))
            {
                string tabId = TabManager.INSTANCE.GetCurrentTabId();
                header = TabManager.INSTANCE.GetTabCaption(tabId);
            }
            List<string> captionDetails = HeaderDetails == null ? null : new List<string>(HeaderDetails);
            // .. вызываем механизм экпорта для гридов
            bool showExcel = !(additionalViews.Count > 0) && showProgressForm;
            ExportModes exportModes = !showExcel ? ExportModes.RestoreMasks |
                ExportModes.HorzAutoFit | ExportModes.VertAutoFit | ExportModes.AutoScale : ExportModes.Default;

            IList<string> exportedFiles = ExcelExportHelper.ExportToExcel(
                view,
                GetVisibleData(view),
                exportFilePath,
                header,
                captionDetails,
                exportModes,
                showExcel,
                MainFormInstance.MainForm,
                showProgressForm,
                AdditionalProcessors
                );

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
                return; // нет дополнительных гридов - выходим

            // берем последний файл для добавления
            List<string> addViewFiles = new List<string> {exportedFiles[exportedFiles.Count - 1]};
            int i = 0;
            foreach (GridView addView in additionalViews)
            {
                string addViewFilePath = GetAdditionalFileName(++i);

                exportedFiles = ExcelExportHelper.ExportToExcel(
                    addView,
                    GetVisibleData(addView),
                    addViewFilePath,
                    "",
                    null,
                    ExportModes.RestoreMasks | ExportModes.HorzAutoFit | ExportModes.VertAutoFit | ExportModes.AutoScale,
                    false,
                    MainFormInstance.MainForm,
                    showProgressForm,
                    AdditionalProcessors);
                addViewFiles.AddRange(exportedFiles);
            }

            if(!ExcelHelper.ExcelInstalled())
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

        private string GetAdditionalFileName(int num)
        {
            string pathToFile = GetExportFileNameForCurrentControl();
            string mainFileName = Path.GetFileNameWithoutExtension(pathToFile);
            string ext = Path.GetExtension(pathToFile);
            string path = Path.GetDirectoryName(pathToFile);
            return ExcelHelper.ExcelInstalled() ? Path.GetTempFileName() : Path.Combine(path, string.Format("{0}({1}){2}", mainFileName, num, ext));
        }

        private IList GetVisibleData(GridView view)
        {
            if (view.DataSource == null || !(view.DataSource is IList))
            {
                return new List<object>();
            }
            var dataSource = (IList)view.DataSource;
            var src = dataSource
                .Cast<object>()
                .Where(data => view.GetRowHandle(dataSource.IndexOf(data)) > -1 && (Filter == null || Filter(data)));

            Type type = view.DataSource.GetType();
            if (type.IsGenericType)
            {
                var collectionType = typeof (List<>).MakeGenericType(type.GetGenericArguments());
                var typedCollection = (IList)Activator.CreateInstance(collectionType);
                src.ForEach(c => typedCollection.Add(c));
                return typedCollection;
            }
            return src.ToList();
        }


        private void PerformDefaultExport(string exportFilePath, bool exportToXlsx = false)
        {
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
                    LOG.Error(e);
                GuiUtil.ShowErrorMessage(this, Resources.ExcelExportControlDefaultExportErrorMessage);
                return;
            }

            // .. если Excel установлен
            if (ExcelHelper.ExcelInstalled())
            {
                // .. открываем полученный файл
                // создаем объект Excel
                ExcelHelper hlp = new ExcelHelper(false);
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
                    // .. пытаемся применить автовыравнивание
                    ExcelHelper.AutofitColumns(excelObj, sheet);
                    ExcelHelper.AutofitRows(excelObj, sheet);
                    // .. выбираем ориентацию страницы
                    ExcelHelper.PerformAutoScale(excelObj, sheet);
                    ExcelHelper.ActivateFirstCell(sheet);
                    // .. вставляем заголовок
                    if (!string.IsNullOrEmpty(Header))
                    {
                        if (HeaderDetails == null)
                            HeaderDetails = new[] {string.Empty};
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
                // .. если Excel не установлен
            else
            {
                // .. пытаемся открыть файл с помощью ассоциированной программы
                ExcelFilesPostprocessor.OpenXlsFilesWithoutExcel(new[] {exportFilePath});
            }

        }

        /// <summary>
        /// Выполнить экспорт в Excel
        /// </summary>
        public void Export(bool exportToXlsx = false)
        {
            // формируем имя файла для экпорта
            ExportParams.ChangeFileName = true;
            DoExport(GetExportFileNameForCurrentControl(), true, exportToXlsx);
        }

        /// <summary>
        /// Выполнить экспорт в Excel с указанием имени файла
        /// </summary>
        public void Export(string path, bool showProgressForm, bool exportToXlsx = false)
        {
            ExportParams.ChangeFileName = false;
            DoExport(path, showProgressForm, exportToXlsx);
        }

        private void DoExport(string path, bool showProgressForm, bool exportToXlsx = false)
        {
            OfficeHelper.CreateTempFolderResto();

            // вызываем пользовательский обработчик подготовки исходного объекта к экспорту
            if (BeforeExport != null)
                BeforeExport();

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
                    PerformDefaultExport(path, exportToXlsx);
                }                
            }
            finally
            {
                // вызываем пользовательский обработчик завершения экспорта
                if (AfterExport != null)
                    AfterExport();
            }
        }

        public SimpleButton ExportButton
        {
            get { return Button; }
        }
    }

}