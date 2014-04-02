// TODO 
// 1) сделать запись в лог
// 2) пригодится ли ExportPageDescriptor.HeaderRows ?

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.XtraExport;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Export;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Utils;

using Resto.Framework.Common;
using DevExpress.XtraGrid.Views.BandedGrid;

namespace Resto.Framework.UI.Common.ExcelExport
{
    #region ExportModes

    /// <summary>
    /// Возможные режимы экспорта (флаги)
    /// </summary>
    [Flags]
    public enum ExportModes
    {
        /// <summary>
        /// Значение не определено 
        /// </summary>
        Undefined = 0,
        /// <summary>
        /// Показывать ли Excel после завершения экспорта
        /// </summary>
        ShowExcel = 1,
        /// <summary>
        /// Экспортировать только выделенные строки
        /// </summary>
        SelectedOnly = 2,
        /// <summary>
        /// Экспортировать данные грида как текст (не рекомендуется)
        /// </summary>
        ExportAsText = 4,
        /// <summary>
        /// Применить маски GridView к полученному документу Excel
        /// </summary>
        RestoreMasks = 8,
        /// <summary>
        /// Выполнить автовыравнивание для столбцов
        /// </summary>
        HorzAutoFit = 16,
        /// <summary>
        /// Выполнить автовыравнивание для строк
        /// </summary>
        VertAutoFit = 32,
        /// <summary>
        /// Выполнить автоматический подбор размеров для печати
        /// </summary>
        AutoScale = 64,
        /// <summary>
        /// Значение по умолчанию
        /// </summary>
        Default = ShowExcel | RestoreMasks | HorzAutoFit | VertAutoFit | AutoScale
    }

    #endregion

    #region ExcelExportHelperDummyForm

    internal partial class ExcelExportHelperDummyForm : Form
    {
        public ExcelExportHelperDummyForm(ExportParams exportParams)
        {
            if (exportParams == null)
                throw new RestoException("Export params must be defined");
            ExportParams = exportParams;
            InitializeComponent();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ExportParams = null;
                if (components != null)
                    components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void excelExportHelperDummyForm_Load(object sender, EventArgs e)
        {
            Width = Screen.PrimaryScreen.Bounds.Width;
            Height = Screen.PrimaryScreen.Bounds.Height;
            DoExport();
        }

        internal ExportParams ExportParams { get; private set;}

        private static void GetFileIndex(ICollection<string> generatedFilesNames, string fileName, ref int? fileIndex)
        {
            string tmpName = fileIndex == null ? fileName : fileName + "_" + (int) fileIndex;

            if (!generatedFilesNames.Contains(tmpName))
                return;

            fileIndex = fileIndex == null ? 1 : (int) fileIndex + 1;
            GetFileIndex(generatedFilesNames, fileName, ref fileIndex);
        }

        /// <summary>
        /// Сгенерировать имя файла для экспорта (в случае необходимости генерации 
        /// нескольких файлов, к первоначальному названию приписывается индекс)
        /// </summary>
        /// <param name="baseFileName">Исходное название</param>
        /// <param name="page">Номер текущего фрагмента</param>
        /// <param name="generatedFilesNames">Список сгенерированных имен файлов</param>
        /// <returns>Название сгенерированного файла</returns>
        private static string GenerateNextFileName(string baseFileName, int page, ICollection<string> generatedFilesNames)
        {
            string generatedFileName;
            if (page != -1)
            {
                string filePath = Path.GetDirectoryName(baseFileName);
                string fileName = Path.GetFileNameWithoutExtension(baseFileName);
                string fileExt = Path.GetExtension(baseFileName);
                generatedFileName = String.Concat(filePath, "\\", fileName, "_", page, fileExt);
            }
            else
            {
                generatedFileName = baseFileName;
            }
            int? fileIndex = null;
            GetFileIndex(generatedFilesNames, generatedFileName, ref fileIndex);
            generatedFileName = fileIndex == null ? generatedFileName : generatedFileName + "_" + (int) fileIndex;
            generatedFilesNames.Add(generatedFileName);
            return generatedFileName;
        }

        #region Обработка прогресса

        #region Поля класса для обеспечения правильного расчета прогресса. Используются несколькими методами
        private int curProgressPosition = -1;
        private int descrInd;
        private int descrCount;
        private int positionsForDescriptor;
        #endregion

        private void ExportProgressHandler(object sender, ProgressEventArgs e)
        {
            // если не задан обработчик прогресса - ничего считать не будем
            if (ExportParams.Progress == null)
                return;

            // линк вызывает собтие OnProgress несколько раз на одну позицию
            // будем обрабатывать только отличающиеся
            if (curProgressPosition != e.Position)
            {
                ExportParams.CancellationTokenSource.Token.ThrowIfCancellationRequested();
                curProgressPosition = e.Position;
                // Экспорт идет в две фазы - фаза линка и фаза провайдера,
                // отведем на фазу линка 75%, на фазу провайдера 25%
                int normalizedPosition = (e.Phase == ExportPhase.Provider) 
                    ? curProgressPosition / 4 * 1 + 75
                    : curProgressPosition / 4 * 3;
                // скорректируем позицию в соответсвии с текущим дескриптором
                normalizedPosition = descrInd * positionsForDescriptor + normalizedPosition / descrCount;
                // оповестим вызывающую сторону об изменении позиции прогресса
                ExportParams.Progress.SetProgress(normalizedPosition);
            }
        }
        #endregion

        /// <summary>
        /// Внутренний метод экспорта
        /// </summary>
        /// <param name="generatedFilesNames">Список имен сгенерированных файлов</param>
        private void InnerExportToExcel(ICollection<string> generatedFilesNames)
        {
            // обнуляем прогресс
            if (ExportParams.Progress != null)
                ExportParams.Progress.SetProgress(0);
            GridView mainView = (GridView)gridExportDummy.MainView;
            if (mainView == null)
                return;

            // строим список описателей правил экспорта
            ExportMode mode;
            List<ExportPageDescriptor> descriptors = ExportPageDescriptorsBuilder.BuildDescriptors(mainView, ExportParams, out mode);
            // TODO вставить корректировку ExportParams.ReportsCaptions для многострочных гридов
            descrCount = descriptors.Count == 0 ? 1 : descriptors.Count;
            positionsForDescriptor = 100 / descrCount;

            // для каждого дескриптора
            descrInd = 0;
            foreach (ExportPageDescriptor descriptor in descriptors)
            {
                ExportParams.CancellationTokenSource.Token.ThrowIfCancellationRequested();
                // 1) формируем имя файла
                string fileName = GenerateNextFileName(
                    ExportParams.ExportFileName,
                    descriptors.Count == 1 ? -1 : descrInd, 
                    generatedFilesNames);
                // 2) сбрасываем предыдущее выделение 
                mainView.ClearSelection();
                // 3) выделяем нужный диапазон
                descriptor.SelectRows(mainView);
                // 4) создаем кастомизированный линк      
                GridViewExportLink link = (GridViewExportLink)mainView.CreateExportLink(new ExportXlsProvider(fileName));
                    /*
                    new OverrideGridViewExportLink(
                        gridExportDummyView,
                        new ExportXlsProvider(fileName),
                        descriptor);        
                                           */ 

                link.Progress += ExportProgressHandler;
                try
                {
                    // 5) устанавливаем общие параметры экспорта
                    link.ExpandAll = true;
                    link.ExportDetails = true;
                    link.ExportAll = (mode == ExportMode.Simple);
                    link.ExportCellsAsDisplayText = (ExportParams.Modes & ExportModes.ExportAsText) == ExportModes.ExportAsText;
                    // 6) экспортируем
                    link.ExportTo(true);
                }
                finally
                {
                    link.Progress -= ExportProgressHandler;
                }
                descrInd++;
            }
        }

        private const int MAX_BESTFIT_WIDTH = 500;
        private const int EXCEL_FONT_SHIFT_DELTA = 50;

        /// <summary>
        /// Метод начала экспорта для вызывающей нити
        /// </summary>
        internal void DoExport()
        {
            if (ExportParams == null)
                throw new RestoException("Internal error: not defined ExportParams");

            try
            {
                if (ExportParams.IsBandedGridView)
                {
                    BandedGridView bandedGridView = new BandedGridView(gridExportDummy);
                    gridExportDummy.ViewCollection.Add(bandedGridView);
                    gridExportDummy.MainView = bandedGridView;
                }
                GridView mainView = (GridView) gridExportDummy.MainView;
                if (mainView == null)
                    return;
                // Настраиваем вспомогательный грид так же как исходный
                if (ExportParams.CustomSortDelegate != null)
                    mainView.CustomColumnSort += ExportParams.CustomSortDelegate;
                if (ExportParams.UnboundDataDelegate != null)
                    mainView.CustomUnboundColumnData += ExportParams.UnboundDataDelegate;
                if (ExportParams.CellStyleDelegate != null)
                    mainView.RowCellStyle += ExportParams.CellStyleDelegate;
                if (ExportParams.CustomSummaryDelegate != null)
                    mainView.CustomSummaryCalculate += ExportParams.CustomSummaryDelegate;
                //if (ExportParams.CellCustomDrawDelegate != null)
                //    gridExportDummyView.CustomDrawCell += ExportParams.CellCustomDrawDelegate;
                //if (ExportParams.CustomColumnDisplayTextDelegate != null)
                //    gridExportDummyView.CustomColumnDisplayText += ExportParams.CustomColumnDisplayTextDelegate;

                if (ExportParams.LayoutSettings != null)
                    mainView.RestoreLayoutFromStream(ExportParams.LayoutSettings, OptionsLayoutBase.FullLayout);

                foreach (GridColumn clmn in mainView.Columns)
                {
                    object tag;
                    if (ExportParams.ColumnsTags.TryGetValue(clmn.Name, out tag))
                    {
                        clmn.Tag = tag;
                    }

                    IFormatProvider formatProvider;
                    if (ExportParams.ColumnsFormatProviders.TryGetValue(clmn.Name, out formatProvider))
                        clmn.DisplayFormat.Format = formatProvider;
                }

                List<string> generatedFilesNames = new List<string>();
                foreach (IList dataSource in ExportParams.GridData)
                {
                    gridExportDummy.DataSource = dataSource;

                    #region Отключение авторавнивания колонок грида. Нужно ли это?

                    mainView.OptionsView.ColumnAutoWidth = false;
                    foreach (GridColumn clmn in mainView.Columns)
                    {
                        if (!clmn.Visible) continue;
                        int curWidth = clmn.Width;
                        int bestFitWidth = clmn.GetBestWidth() + EXCEL_FONT_SHIFT_DELTA;
                        if ((curWidth != 0) && (bestFitWidth > curWidth))
                            clmn.Width = Math.Min(bestFitWidth, MAX_BESTFIT_WIDTH);
                    }

                    #endregion

                    mainView.ExpandAllGroups();
                    mainView.OptionsSelection.MultiSelect = true;

                    //#warning Убрать после тестирования
                    /*Top = 0;
                    Left = 0;
                    Visible = true;
                    MessageBox.Show("Grid prepared");
                    DateTime start = DateTime.Now;
                    while (DateTime.Now.Subtract(start) < new TimeSpan(0, 1, 0))
                    {
                        Thread.Sleep(10);
                        Application.DoEvents();
                    }
                    */

                    // производим экспорт
                    InnerExportToExcel(generatedFilesNames);
                }

                gridExportDummy.DataSource = null;
                if (ExportParams.CustomSortDelegate != null)
                    mainView.CustomColumnSort -= ExportParams.CustomSortDelegate;
                if (ExportParams.UnboundDataDelegate != null)
                    mainView.CustomUnboundColumnData -= ExportParams.UnboundDataDelegate;
                if (ExportParams.CellStyleDelegate != null)
                    mainView.RowCellStyle -= ExportParams.CellStyleDelegate;
                if (ExportParams.CustomSummaryDelegate != null)
                    mainView.CustomSummaryCalculate -= ExportParams.CustomSummaryDelegate;
                //if (ExportParams.CellCustomDrawDelegate != null)
                //    gridExportDummyView.CustomDrawCell -= ExportParams.CellCustomDrawDelegate;
                //if (ExportParams.CustomColumnDisplayTextDelegate != null)
                //    gridExportDummyView.CustomColumnDisplayText -= ExportParams.CustomColumnDisplayTextDelegate;

                // показываем результаты
                ExcelFilesPostprocessor.ProcessFiles(generatedFilesNames, mainView, ExportParams);

                ExportParams.ExportedFilesName = generatedFilesNames;

                if (ExportParams.Progress != null)
                {
                    ExportParams.Progress.SetProgress(100);
                    ExportParams.Progress.CloseProgress();
                }
            }
            catch (Exception)
            {
                if (ExportParams.Progress != null)
                {
                    ExportParams.Progress.CloseProgress();
                }
                throw;
            }
            finally
            {
                Close();
            }
        }
    }

    #endregion

    #region ThreadPerTaskScheduler

    /// <summary>
    /// Шедулер, всегда создающий задачи в другом потоке
    /// из http://code.msdn.microsoft.com/ParExtSamples/Release/ProjectReleases.aspx?ReleaseId=4179
    /// </summary>
    internal sealed class ThreadPerTaskScheduler : TaskScheduler
    {
        protected override IEnumerable<Task> GetScheduledTasks() { return Enumerable.Empty<Task>(); }

        protected override void QueueTask(Task task)
        {
            new Thread(() => TryExecuteTask(task)) { IsBackground = true }.Start();
        }

        protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
        {
            return false;
        }
    }

    #endregion ThreadPerTaskScheduler

    #region ExcelExportHelper


    /// <summary>
    /// Класс для экспорта данных из xtraGrid в Excel
    /// </summary>
    public static class ExcelExportHelper
    {
        private static readonly ThreadPerTaskScheduler exportTaskScheduler = new ThreadPerTaskScheduler();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filename">Имя файла экспорта</param>
        /// <param name="view">Вид отображения данных (на основе GridView)</param>
        /// <param name="sheetsList">Данные с дополнительной информацией</param>
        /// <param name="modes">Режимы экспорта</param>
        /// <param name="showExcel">Показывать ли Excel после экспорта</param>
        /// <param name="parentWnd">Handle родительского окна</param>
        /// <param name="showProgressForm">Показывать ли ProgressBar при экспорте</param>
        /// <param name="additionalProcessors">Дополнительные обработчики файла, или Null, если они не нужны</param>
        /// <returns></returns>
        public static IList<string> ExportToExcel(
            String filename,
            GridView view,
            IList<ExcelSheetInfo> sheetsList,
            ExportModes modes,
            bool showExcel,
            IWin32Window parentWnd,
            bool showProgressForm,
            IEnumerable<IWorkbookPostProcessor> additionalProcessors)
        {
            return InternalExportToExcel(
                view,
                sheetsList.Select(sheet => sheet.Data).ToList(),
                filename,
                sheetsList.Select(sheet => sheet.Caption).ToList(),
                sheetsList.Select(sheet => sheet.CaptionDetails).ToList(),
                showProgressForm, 
                modes, 
                showExcel,
                parentWnd, 
                additionalProcessors);
        }

        private static FieldInfo GetKeyObjectField(Type type, string keyName)
        {
            if (type == null) return null;
            return type.GetField(keyName, BindingFlags.Static | BindingFlags.NonPublic) 
                ?? GetKeyObjectField(type.BaseType, keyName);
        }

        private static object GetEventDelegate(Component cmp, string keyName)
        {
            FieldInfo keyInfo = GetKeyObjectField(cmp.GetType(), keyName);
            if (keyInfo == null) return null;
            object keyObject = keyInfo.GetValue(cmp);

            EventHandlerList events = (EventHandlerList) cmp.GetType().InvokeMember("Events",
                BindingFlags.GetProperty | BindingFlags.NonPublic | BindingFlags.Instance,
                null, cmp, null);

            return events[keyObject];
        }

        private static IList<string> InternalExportToExcel(
            ColumnView view,
            ICollection<IList> viewData,
            String filename,
            IList<String> reportsCaptions,
            IList<IList<string>> reportsCaptionDetails,
            bool showProgressForm,
            ExportModes modes,
            bool showExcel,
            IWin32Window parentWnd,
            IEnumerable<IWorkbookPostProcessor> additionalProcessors
            )
        {
            if (!viewData.Any()) return null;
            // копируем настройки исходного грида 
            MemoryStream viewSettings = null;
            Dictionary<string, object> columnsTags = new Dictionary<string, object>();
            var columnsFormatProviders = new Dictionary<string, IFormatProvider>();
            if (view != null)
            {
                viewSettings = new MemoryStream(1024);
                view.SaveLayoutToStream(viewSettings, OptionsLayoutBase.FullLayout);
                //view.SaveLayoutToXml("c:\\test_layout.xml", OptionsLayoutGrid.FullLayout);
                viewSettings.Position = 0;
                foreach (GridColumn clmn in view.Columns)
                {
                    columnsTags[clmn.Name] = clmn.Tag;
                    columnsFormatProviders[clmn.Name] = clmn.DisplayFormat.Format;
                }
            }

            int selectedRowInd = XtraGridHelper.BAD_ROW_INDEX;
            // настройка "экспортировать только выделенные" работает только для сгруппированных гридов
            bool selectedOnly = (modes & ExportModes.SelectedOnly) == ExportModes.SelectedOnly;
            selectedOnly = (selectedOnly) && (view != null) && (view.GroupedColumns.Count > 0);
            if (selectedOnly)
            {
                int[] selectedRows = view.GetSelectedRows();
                selectedOnly = (selectedRows != null);
                if (selectedOnly)
                {
                    selectedRowInd = selectedRows[0];
                }
            }

            ProgressBarForm progress = showProgressForm ? new ProgressBarForm() : null;
            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

            // создаем объект для хранения параметров экспорта
            ExportParams prms =
                new ExportParams
                {
                    LayoutSettings = viewSettings,
                    CancellationTokenSource = cancellationTokenSource,
                    IsBandedGridView = (view is BandedGridView),
                    GridData = viewData,
                    ReportsCaptions = reportsCaptions,
                    ReportsCaptionDetails = reportsCaptionDetails,
                    ExportFileName = filename,
                    Modes = selectedOnly ? modes : modes & ~ExportModes.SelectedOnly,
                    SelectedRowInd = selectedRowInd,
                    ShowExcel = showExcel,
                    Progress = progress,
                    CustomSortDelegate = GetEventDelegate(view, "customColumnSort") as CustomColumnSortEventHandler,
                    UnboundDataDelegate = GetEventDelegate(view, "customUnboundColumnData") as CustomColumnDataEventHandler,
                    CellStyleDelegate = GetEventDelegate(view, "rowCellStyle") as RowCellStyleEventHandler,
                    CustomSummaryDelegate = GetEventDelegate(view, "customSummaryCalculate") as CustomSummaryEventHandler,
                    CustomColumnDisplayTextDelegate = GetEventDelegate(view, "customColumnDisplayText") as CustomColumnDisplayTextEventHandler,
                    ColumnsTags = columnsTags,
                    ColumnsFormatProviders = columnsFormatProviders,
                    AdditionalProcessors = additionalProcessors
                };

            // Стандартный шедулер может выполнить задачу в том же потоке - этого делать нельзя, нужен новый GUI-поток
            // Поэтому для создания задач используем свой шедулер, гарантированно запускающий каждую задачу в новом потоке
            TaskFactory factory = new TaskFactory(cancellationTokenSource.Token, TaskCreationOptions.LongRunning,
                                                  TaskContinuationOptions.LongRunning, exportTaskScheduler);
            try
            {
                Task exportTask = factory.StartNew(() => ExportTask(prms));
                if ((progress != null) && (progress.ShowDialog(parentWnd) == DialogResult.Cancel))
                {
                    cancellationTokenSource.Cancel();
                }
                exportTask.Wait();
                if (progress != null)
                    progress.CloseProgress();
            }
            catch (AggregateException e)
            {
                if ((e.InnerExceptions.Count > 1)
                    || (!e.InnerExceptions[0].GetType().IsSubclassOf(typeof(OperationCanceledException))))
                {
                    throw;
                }
            }
            finally
            {
                if (viewSettings != null)
                    viewSettings.Dispose();
                if (progress != null)
                    progress.Dispose();                
            }

            return prms.ExportedFilesName;
        }

        /// <summary>
        /// Точка входа в поток экспорта
        /// </summary>
        /// <param name="exportParam">Параметры экспорта</param>
        private static void ExportTask(ExportParams exportParam)
        {
            Exception unhandledException = null;
            ThreadExceptionEventHandler unhandledExceptionHandler = (sender, e) =>
            {
                unhandledException = e.Exception;
            };
            Application.ThreadException += unhandledExceptionHandler;
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException, true);

            Thread.CurrentThread.CurrentUICulture =
                Thread.CurrentThread.CurrentCulture = ExcelHelper.CurrentCulture;

            try
            {
                WindowsFormsSynchronizationContext.AutoInstall = false;
                Application.Run(new ExcelExportHelperDummyForm(exportParam));
                if (unhandledException != null)
                    throw unhandledException;
            }
            catch(OperationCanceledException)
            {
                throw;
            }
            catch (Exception)
            {
                if (exportParam.Progress != null)
                {
                    exportParam.Progress.CloseProgress();
                }
                throw;
            }
            finally
            {
                Application.ThreadException -= unhandledExceptionHandler;
                Application.ExitThread();
            }
        }
    }

    #endregion

    #region ExcelSheetInfo

    /// <summary>
    /// Контейнер данных отображаемых на странице Excel (sheet)
    /// </summary>
    public class ExcelSheetInfo
    {
        /// <summary>
        /// Выводимые на закладке данные
        /// </summary>
        public IList Data { get; set; }

        /// <summary>
        /// Заголовок данных (располагается выше таблицы)
        /// </summary>
        public string Caption { get; set; }

        /// <summary>
        /// Дополнительная информация заголовка
        /// </summary>
        /// <remarks>
        /// Располагается выше данных и ниже заголовка. Отображается шрифтом, чуть меньше шрифта заголовка
        /// </remarks>
        public IList<string> CaptionDetails { get; set; }

        public ExcelSheetInfo()
        {
        }

        public ExcelSheetInfo(IList data, string caption, IList<string> captionDetails)
        {
            Data = data;
            Caption = caption;
            CaptionDetails = captionDetails;
        }
    }

    #endregion ExcelSheetInfo
}