// TODO 
// 1) сделать запись в лог
// 2) пригодится ли ExportPageDescriptor.HeaderRows ?

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.IO;
using System.Windows.Forms;
using System.Threading;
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
    #region Режимы экспорта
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

    #region Прототипы делегатов
    public delegate void VoidDelegate();
    public delegate void LongOperationCompleteDelegate(string message, object parameter);
    internal delegate void DoExportDelegate(ExportParams exportParams);
    internal delegate void OnProgressDelegate(object sender, int position);
    #endregion

    #region Вспомогательная форма
    internal partial class excelExportHelperDummyForm : Form
    {
        public excelExportHelperDummyForm(ExportParams exportParams)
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
                if (components != null)
                    components.Dispose();
                if (ExportParams != null)
                    ExportParams.Dispose();
            }
            base.Dispose(disposing);
        }

        private void excelExportHelperDummyForm_Load(object sender, EventArgs e)
        {
            Width = Screen.PrimaryScreen.Bounds.Width;
            Height = Screen.PrimaryScreen.Bounds.Height;
        }

        internal ExportParams ExportParams { get; private set;}

        /// <summary>
        /// Перекрытый метод предка, просигнализируем вызывающей нити о готовности к экспорту
        /// </summary>
        protected override void CreateHandle()
        {
            base.CreateHandle();
            if (ExportParams != null)
            {
                // форма создана, параметры установлены - взводим событие готовности к экспорту
                ExportParams.ReadyForExportEvent.Set();
            }
        }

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
            if (ExportParams.OnProgress == null)
                return;

            // линк вызывает собтие OnProgress несколько раз на одну позицию
            // будем обрабатывать только отличающиеся
            if (curProgressPosition != e.Position)
            {
                curProgressPosition = e.Position;
                // Экспорт идет в две фазы - фаза линка и фаза провайдера,
                // отведем на фазу линка 75%, на фазу провайдера 25%
                int normalizedPosition;

                if (e.Phase == ExportPhase.Provider)
                {
                    normalizedPosition = curProgressPosition / 4 * 1 + 75;
                }
                else
                {
                    normalizedPosition = curProgressPosition / 4 * 3;
                }
                // скорректируем позицию в соответсвии с текущим дескриптором
                normalizedPosition = descrInd * positionsForDescriptor + normalizedPosition / descrCount;
                // оповестим вызывающую сторону об изменении позиции прогресса
                ExportParams.OnProgress(this, normalizedPosition);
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
            if (ExportParams.OnProgress != null)
                ExportParams.OnProgress(this, 0);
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
                    link.ExportCellsAsDisplayText = (ExportParams.Modes | ExportModes.ExportAsText) == ExportModes.ExportAsText;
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
                    if (ExportParams.ColumnsTags.ContainsKey(clmn.Name))
                        clmn.Tag = ExportParams.ColumnsTags[clmn.Name];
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
                        int bestFitWidth = curWidth;
                        try
                        {
                            bestFitWidth = clmn.GetBestWidth() + EXCEL_FONT_SHIFT_DELTA;
                        }
                        catch
                        {
                        }

                        if ((curWidth != 0) &&
                            (bestFitWidth > curWidth))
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

                // показываем результаты
                ExcelFilesPostprocessor.ProcessFiles(generatedFilesNames, mainView, ExportParams);

                if (ExportParams.ReportsCaptionAdditionalDetails != null)
                {
                    ExcelFilesPostprocessor.ApplyCellNamesForBossKadrovikTimeSheets(
                        generatedFilesNames[0], ExportParams.ReportsCaptionAdditionalDetails.EmployeeAmount);
                    ExcelFilesPostprocessor.AddMacrosToWorkbook(generatedFilesNames[0]);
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

                ExportParams.ExportedFilesName = generatedFilesNames;

                if (ExportParams.OnProgress != null)
                {
                    ExportParams.OnProgress(this, 100);
                }

                // объемы большие, сборка мусора не помешает
                GC.GetTotalMemory(true);

                // нотифицируем вызывающую сторону о завершении процесса
                if (ExportParams.CompleteDelegate != null)
                {
                    ExportParams.CompleteDelegate(
                        String.Format("Завершен экспорт в файл '{0}'", ExportParams.ExportFileName),
                        generatedFilesNames
                    );
                }
            }
            catch (ThreadAbortException)
            {
                gridExportDummy.DataSource = null;
            }
            finally
            {
                Close();
                
            }
        }

    }
    #endregion

    #region ExcelExportHelper
    /// <summary>
    /// Класс для экспорта данных из xtraGrid в Excel
    /// </summary>
    [Serializable]
    public class ExcelExportHelper
    {
        private static readonly object syncObj = new object();
        private static readonly object runningInstancesSyncObj = new object();

        #region Статические свойства и методы
        // список запущенных опреаций экспорта
        private static readonly List<ExcelExportHelper> runningInstances = new List<ExcelExportHelper>();

        /// <summary>
        /// Зарегистрировать процесс экспорта в списке выполняющихся 
        /// </summary>
        /// <param name="instance"></param>
        private static void RegisterRunningInstance(ExcelExportHelper instance)
        {
            lock (runningInstancesSyncObj)
            {
                if (instance == null)
                    return;
                runningInstances.Add(instance);
            }
        }

        /// <summary>
        /// Удалить процесс экспорта из списка выполняющихся
        /// </summary>
        /// <param name="instance"></param>
        private static void UnregisterRunningInstance(ExcelExportHelper instance)
        {
            lock (runningInstancesSyncObj)
            {
                if (instance == null)
                    return;
                if (runningInstances.Contains(instance))
                    runningInstances.Remove(instance);
            }
        }

        /// <summary>
        /// Экстренное завершение всех выполняющихся процессов экспорта
        /// </summary>
        public static void TerminateAll()
        {
            lock (runningInstancesSyncObj)
            {
                foreach (ExcelExportHelper hlp in runningInstances)
                {
                    hlp.InternalTerminateThread(false);
                }
                runningInstances.Clear();
            }
        }

        /// <summary>
        /// Выполнить экспорт в Excel данных GridView в синхронном режиме
        /// </summary>
        /// <param name="view">GridView</param>
        /// <param name="viewData">Данные GridView</param>
        /// <param name="filename">Имя файла экспорта</param>
        /// <param name="reportCaption">Заголовок отчета</param>
        /// <param name="reportCaptionDetails">Шапка отчета</param>
        /// <param name="reportsCaptionAdditionalDetails"></param>
        /// <param name="modes">Режимы экспорта</param>
        /// <param name="showExcel">Показывать ли Excel после эскпорта</param>
        /// <param name="parentWnd">Родительское окно</param>
        /// <param name="showProgressForm">Показывать ли прогресс бар при экспорте файла</param>        
        public static IList<string> ExportToExcel(
            GridView view,
            IList viewData,
            String filename,
            String reportCaption,
            IList<string> reportCaptionDetails,
            ExcelTimesheetHeader reportsCaptionAdditionalDetails,
            ExportModes modes,
            bool showExcel,
            IWin32Window parentWnd,
            bool showProgressForm
            )
        {
            lock (syncObj)
            {
                return InternalExportToExcel(view, new[] {viewData}, filename, new[] {reportCaption},
                                             new[] { reportCaptionDetails }, reportsCaptionAdditionalDetails, 
                                             showProgressForm, modes, showExcel, null,
                                             parentWnd);
            }
        }

        public static IList<string> ExportToExcel(
            GridView view,
            ICollection<IList> dataSources,
            String filename,
            IList<string> reportsCaptions,
            IList<IList<string>> reportsCaptionDetails,
            ExcelTimesheetHeader reportsCaptionAdditionalDetails,
            ExportModes modes,
            bool showExcel,
            IWin32Window parentWnd
            )
        {
            lock (syncObj)
            {
                return InternalExportToExcel(view, dataSources, filename, reportsCaptions,
                                             reportsCaptionDetails, reportsCaptionAdditionalDetails, 
                                             true, modes, showExcel, null, parentWnd);
            }
        }

        /// <summary>
        /// Выполнить экспорт в Excel данных GridView в асинхронном режиме
        /// </summary>
        /// <param name="view">GridView</param>
        /// <param name="viewData">Данные GridView</param>
        /// <param name="filename">Имя файла экспорта</param>
        /// <param name="reportCaption">Заголовок отчета</param>
        /// <param name="reportCaptionDetails"></param>
        /// <param name="modes">Режимы экспорта</param>
        /// <param name="showExcel">Показывать ли Excel после эскпорта</param>
        /// <param name="onComplete">Делегат завершения операции эскпорта</param>
        public static IList<string> ExportToExcelAsync(
            GridView view,
            IList viewData,
            String filename,
            String reportCaption,
            IList<String> reportCaptionDetails,
            ExcelTimesheetHeader reportsCaptionAdditionalDetails,
            ExportModes modes,
            bool showExcel,
            LongOperationCompleteDelegate onComplete
            )
        {
            lock (syncObj)
            {
                return InternalExportToExcel(view, new[] {viewData}, filename, new[] {reportCaption},
                                             new[] { reportCaptionDetails }, reportsCaptionAdditionalDetails, false,
                                             modes, showExcel, onComplete, null);
            }
        }

        private static FieldInfo GetKeyObjectField(Type type, string keyName)
        {
            if (type == null) return null;
            FieldInfo keyObjectField = null;
            try
            {
                keyObjectField = type.GetField(keyName, BindingFlags.Static | BindingFlags.NonPublic);
            }
            catch
            {
            }
            return keyObjectField ?? GetKeyObjectField(type.BaseType, keyName);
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
            ExcelTimesheetHeader reportsCaptionAdditionalDetails,
            bool showProgressForm,
            ExportModes modes,
            bool showExcel,
            LongOperationCompleteDelegate onComplete,
            IWin32Window parentWnd
            )
        {
            lock (syncObj)
            {
                // копируем настройки исходного грида 
                MemoryStream ms = null;
                Dictionary<string, object> columnsTags = new Dictionary<string, object>();
                if (view != null)
                {
                    ms = new MemoryStream(1024);
                    view.SaveLayoutToStream(ms, OptionsLayoutBase.FullLayout);
                    //view.SaveLayoutToXml("c:\\test_layout.xml", OptionsLayoutGrid.FullLayout);
                    ms.Position = 0;
                    foreach (GridColumn clmn in view.Columns)
                    {
                        if (columnsTags.ContainsKey(clmn.Name))
                            columnsTags[clmn.Name] = clmn.Tag;
                        else
                            columnsTags.Add(clmn.Name, clmn.Tag);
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

                return InternalExportToExcel(
                    ms,
                    (view is BandedGridView),
                    viewData,
                    filename,
                    reportsCaptions,
                    reportsCaptionDetails,
                    reportsCaptionAdditionalDetails,
                    showProgressForm,
                    selectedOnly ? modes : modes & ~ExportModes.SelectedOnly,
                    selectedRowInd, showExcel, onComplete,
                    GetEventDelegate(view, "customColumnSort") as CustomColumnSortEventHandler,
                    GetEventDelegate(view, "customUnboundColumnData") as CustomColumnDataEventHandler,
                    GetEventDelegate(view, "rowCellStyle") as RowCellStyleEventHandler,
                    GetEventDelegate(view, "customSummaryCalculate") as CustomSummaryEventHandler,
                    //GetEventDelegate(view, "customDrawCell") as RowCellCustomDrawEventHandler,
                    null,
                    GetEventDelegate(view, "customColumnDisplayText") as CustomColumnDisplayTextEventHandler,
                    columnsTags,
                    parentWnd);
            }
        }

        private static IList<string> InternalExportToExcel(
            Stream viewSettings,
            bool isBandedGridView,
            ICollection<IList> viewData,
            String filename,
            IList<String> reportsCaptions,
            IList<IList<string>> reportsCaptionDetails,
            ExcelTimesheetHeader reportsCaptionAdditionalDetails,
            bool showProgressForm,
            ExportModes modes,
            int selectedRowInd, 
            bool showExcel,
            LongOperationCompleteDelegate onComplete,
            CustomColumnSortEventHandler customSortDelegate,
            CustomColumnDataEventHandler unboundDataDelegate,
            RowCellStyleEventHandler cellStyleDelegate, 
            CustomSummaryEventHandler customSummaryDelegate,
            RowCellCustomDrawEventHandler cellCustomDrawDelegate,
            CustomColumnDisplayTextEventHandler сustomColumnDisplayTextDelegate,
            Dictionary<string, object> columnsTags,
            IWin32Window parentWnd
            )
        {
            lock (syncObj)
            {
                // создаем новый инстанс объекта-экспортера
                ExcelExportHelper instance = new ExcelExportHelper(onComplete);
                // регистрируем его в списке выполняющихся
                RegisterRunningInstance(instance);

                OnProgressDelegate onProgress = null;
                if (showProgressForm)
                {
                    instance.formProgress = new ProgressBarForm();
                    onProgress = instance.formProgress.SetProgress;
                    // progressForm.OnCancel = new OnCancelDelegate(instance.TerminateThread);
                }

                if (viewSettings != null)
                {
                    viewSettings.Position = 0;
                }

                // создаем объект для хранения параметров экспорта
                ExportParams prms = new ExportParams(
                    viewSettings,
                    isBandedGridView,
                    viewData,
                    reportsCaptions,
                    reportsCaptionDetails,
                    reportsCaptionAdditionalDetails,
                    instance.InnerExportComplete,
                    onProgress,
                    filename,
                    modes,
                    selectedRowInd,
                    showExcel,
                    customSortDelegate,
                    unboundDataDelegate,
                    cellStyleDelegate,
                    customSummaryDelegate,
                    cellCustomDrawDelegate,
                    сustomColumnDisplayTextDelegate,
                    columnsTags
                    );
                prms.IsWaitFinishedExport = !showProgressForm && !showExcel;

                // запускаем нить экспорта с низким приоритетом
                instance.exportThread = new Thread(instance.ExportThreadEntry) {Priority = ThreadPriority.BelowNormal};
                instance.exportThread.Start(prms);

                //ждем пока загрузится нить и создастся вспомогательная форма экспорта
                prms.ReadyForExportEvent.WaitOne();

                // Отдельный GUI поток создан, форма загружена, параметры установлены.
                // Запускаем процесс импорта
                instance.DummyForm.BeginInvoke(new VoidDelegate(instance.DummyForm.DoExport));

                // Заглушка - до тех пор пока не будет полноценного мэнэджера фоновых процессов,
                // форма прогресса будет блокировать главную форму приложения
                if ((showProgressForm) &&
                    (instance.formProgress.ShowDialog(parentWnd) == DialogResult.Cancel))
                {
                    instance.TerminateThread();
                }
                else if (prms.IsWaitFinishedExport)
                {
                    prms.FinishedExportEvent.WaitOne();
                }

                return prms.ExportedFilesName;
            }
        }
        #endregion

        #region Экземплярные свойства и методы
        // рабочая нить
        private Thread exportThread;
        private ProgressBarForm formProgress;

        private readonly LongOperationCompleteDelegate onExportComplete;
        // внутренний делегат завершения операции экспорта
        internal ExcelExportHelper(LongOperationCompleteDelegate onExportComplete)
        {
            this.onExportComplete = onExportComplete;
        }


        public void Cancel()
        {
            TerminateThread();
            // уведомляем вызывающий объект
            if (onExportComplete != null)
                onExportComplete("Действие отменено пользователем", new List<string>());
        }

        public void TerminateThread()
        {
            InternalTerminateThread(true);
        }
        
        private void InternalTerminateThread(bool unregister)
        {
            lock (syncObj)
            {
                if ((exportThread != null) && (exportThread.ThreadState == ThreadState.Running))
                {
                    exportThread.Abort();
                    if (unregister)
                        UnregisterRunningInstance(this);
                }
            }
        }

        private delegate void VoidDelegate();

        /// <summary>
        /// Внутренний метод обработки завершения операции экспорта. Удаляет операцию из списка выполняющихся,
        /// нотифицирует вызывающую сторону и освобобждает ресурсы Instance
        /// </summary>
        /// <param name="msg">Текстовое сообщени о результатах операции</param>
        /// <param name="generatedFiles">Имена сгенерированных файлов</param>
        private void InnerExportComplete(string msg, object generatedFiles)
        {
            // закрываем форму прогресса
            if (formProgress != null)
            {
                formProgress.Invoke(new VoidDelegate(formProgress.CloseNormal));
            }
            // удаляем себя из списка выполняющихся процессов
            UnregisterRunningInstance(this);
            // уведомляем вызывающий объект
            if (onExportComplete != null)
                onExportComplete(msg, generatedFiles);
        }


        private excelExportHelperDummyForm DummyForm { get; set;}

        /// <summary>
        /// Точка входа в поток экспорта
        /// </summary>
        /// <param name="param">Параметры экспорта</param>
        private void ExportThreadEntry(object param)
        {
            // создаем вспомогательную форму
            DummyForm = new excelExportHelperDummyForm((ExportParams)param);
            // запускаем цикл обработки сообщений
            Application.Run(DummyForm);

            if (((ExportParams)param).IsWaitFinishedExport)
            {
                ((ExportParams) param).FinishedExportEvent.Set();
            }
            // когда форма будет закрыта - корректно выходим из потока
            Application.ExitThread();
        }

        #endregion

    }


    #endregion
}
