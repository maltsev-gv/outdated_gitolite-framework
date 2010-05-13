using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.IO;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common.ExcelExport
{
    /// <summary>
    /// Класс-описатель параметров экспорта в Excel
    /// </summary>
    internal sealed class ExportParams : DisposableObject
    {
        protected override void InternalDispose()
        {
            if (LayoutSettings != null)
                LayoutSettings.Dispose();
            if (readyForExportEvent != null)
                readyForExportEvent.Close();
            if (finishedExportEvent != null)
                finishedExportEvent.Close();
        }

        private readonly AutoResetEvent readyForExportEvent = new AutoResetEvent(false);
        /// <summary>
        /// Событие для оповещения вызывающей нити о готовности к экспорту.
        /// Взводится, когда будет создан хэндл вспомогательной формы 
        /// (для обеспечения работоспосбности Invoke)
        /// </summary>
        public AutoResetEvent ReadyForExportEvent
        {
            get { return readyForExportEvent; }
        }

        private readonly AutoResetEvent finishedExportEvent = new AutoResetEvent(false);
        /// <summary>
        /// Событие для оповещения о том, что экспорт закончился.
        /// </summary>
        public AutoResetEvent FinishedExportEvent
        {
            get { return finishedExportEvent; }
        }

        /// <summary>
        /// Поток, содержащий настройки грида из которого нужно произвести экспорт
        /// </summary>
        public Stream LayoutSettings { get; private set;}

        /// <summary>
        /// Источник данных грида
        /// </summary>
        public ICollection<IList> GridData { get; private set; }

        /// <summary>
        /// Индекс выделенной строки в исходном гриде
        /// </summary>
        public int SelectedRowInd { get; private set;}

        /// <summary>
        /// Делегат для оповещения об окончании операции
        /// </summary>
        public LongOperationCompleteDelegate CompleteDelegate { get; private set;}

        /// <summary>
        /// Изменять ли имя файла при экспорте
        /// </summary>
        public static bool ChangeFileName { get; set; }

        /// <summary>
        /// Сбрасывать ли ожидание окончания экспорта
        /// </summary>
        public bool IsWaitFinishedExport { get; set; }

        /// <summary>
        /// Тип грида
        /// </summary>
        public bool IsBandedGridView { get; set; }

        private string exportFileName;
        /// <summary>
        /// Имя экспортного файла. Если не задано - генерируется случайным образом.
        /// Если задано - добавляется дата/время для обеспечения уникальности
        /// </summary>
        public string ExportFileName
        {
            get { return exportFileName; }
            set
            {
                if (String.IsNullOrEmpty(value))
                {
                    exportFileName = OfficeHelper.TEMP_FOLDER_RESTO + GuidGenerator.Next() + OfficeFileExt.ofExcelDocument;
                }
                else if (ChangeFileName)
                {
                    string dirName = Path.GetDirectoryName(value) + "\\";
                    if (String.IsNullOrEmpty(dirName))
                        dirName = OfficeHelper.TEMP_FOLDER_RESTO;
                    string fileName = Path.GetFileNameWithoutExtension(value);
                    string extension = Path.GetExtension(value);
                    if (String.IsNullOrEmpty(extension))
                    {
                        extension = OfficeFileExt.ofExcelDocument;
                    }
                    exportFileName = String.Concat(
                        dirName,
                        fileName,
                        " ",
                        DateTime.Now.ToString("dd.MM.yyyy HH.mm.ss"),
                        extension);
                }
                else
                {
                    exportFileName = value;
                }
            }
        }

        /// <summary>
        /// Делегат для обработки прогресса
        /// </summary>
        public OnProgressDelegate OnProgress { get; private set; }

        /// <summary>
        /// Показывать ли Excel после экспорта
        /// </summary>
        public bool ShowExcel { get; private set; }

        private ExportModes modes = ExportModes.Default;
        /// <summary>
        /// Режим экспорта (набор флагов из ExportModes)
        /// </summary>
        public ExportModes Modes
        {
            get { return modes; }
            set { modes = value; }
        }

        public CustomColumnSortEventHandler CustomSortDelegate { get; private set;}

        public CustomColumnDataEventHandler UnboundDataDelegate { get; private set;}

        public RowCellStyleEventHandler CellStyleDelegate { get; private set;}

        public CustomSummaryEventHandler CustomSummaryDelegate { get; private set; }

        public RowCellCustomDrawEventHandler CellCustomDrawDelegate { get; private set; }

        public CustomColumnDisplayTextEventHandler CustomColumnDisplayTextDelegate { get; private set; }

        public Dictionary<string, object> ColumnsTags { get; private set; }

        public IList<string> ReportsCaptions { get; private set;}

        public IList<IList<string>> ReportsCaptionDetails { get; private set; }

        /// <summary>
        /// Дополнительный заголовок для экспорта табеля учета рабочего времени для системы "Босс-Кадровик".
        /// Может быть null, если этот заголовок не нужен. 
        /// </summary>
        public ExcelTimesheetHeader ReportsCaptionAdditionalDetails { get; private set; }

        public IList<string> ExportedFilesName { get; set; }

        /// <summary>
        /// Конструктор класса
        /// </summary>
        /// <param name="layoutSettings">Поток с настройками исходного GridView</param>
        /// <param name="gridData">Данные исходного GridView</param>
        /// <param name="reportsCaptions">Заголовки страниц отчета</param>
        /// <param name="reportsCaptionDetails">Шапки страниц отчета</param>
        /// <param name="reportsCaptionAdditionalDetails">
        /// Дополнительный заголовок для экспорта табеля учета рабочего времени для системы "Босс-Кадровик".
        /// </param>
        /// <param name="completeDelegate">Делегат обработки окончания экспорта</param>
        /// <param name="onProgress">Делегат обрботки прогресса</param>
        /// <param name="exportFileName">Имя файла экспорта</param>
        /// <param name="modes">Режимы экспорта (набор флагов из ExportModes)</param>
        /// <param name="selectedRowInd">Индекс выделенной строки</param>
        /// <param name="showExcel">Показывать ли Excel после окончания экспорта</param>
        /// <param name="customSortDelegate">Обработчик пользовательской соратировки гриде (для сложных случаев)</param>
        /// <param name="unboundDataDelegate">Обработчик пользовательского получения данных грида (для сложных случаев)</param>
        /// <param name="cellStyleDelegate">Обработчик пользовательского определения стиля ячейки (для сложных случаев)</param>
        /// <param name="customSummaryDelegate">Обработчик пользовательского вычисления строк-сумм</param>
        /// <param name="cellCustomDrawDelegate">Обработчик пользовательской отрисовки ячеек</param>
        /// <param name="customColumnDisplayTextDelegate">Обработчик пользовательского переопределения текста ячеек</param>
        /// <param name="columnsTags">Пользовательские тэги колонок (для сложных случаев)</param>
        public ExportParams(
            Stream layoutSettings, 
            bool isBandedGridView,
            ICollection<IList> gridData,
            IList<string> reportsCaptions,
            IList<IList<string>> reportsCaptionDetails,
            ExcelTimesheetHeader reportsCaptionAdditionalDetails,
            LongOperationCompleteDelegate completeDelegate, 
            OnProgressDelegate onProgress,
            string exportFileName, 
            ExportModes modes, 
            int selectedRowInd, 
            bool showExcel,
            CustomColumnSortEventHandler customSortDelegate, 
            CustomColumnDataEventHandler unboundDataDelegate,
            RowCellStyleEventHandler cellStyleDelegate,
            CustomSummaryEventHandler customSummaryDelegate,
            RowCellCustomDrawEventHandler cellCustomDrawDelegate,
            CustomColumnDisplayTextEventHandler customColumnDisplayTextDelegate,
            Dictionary<string, object> columnsTags)
        {
            LayoutSettings = layoutSettings;
            IsBandedGridView = isBandedGridView;
            ReportsCaptions = reportsCaptions;
            ReportsCaptionDetails = reportsCaptionDetails;
            ReportsCaptionAdditionalDetails =  reportsCaptionAdditionalDetails;
            GridData = gridData;
            CompleteDelegate = completeDelegate;
            ExportFileName = exportFileName;
            Modes = modes;
            OnProgress = onProgress;
            SelectedRowInd = selectedRowInd;
            ShowExcel = showExcel;
            CustomSortDelegate = customSortDelegate;
            UnboundDataDelegate = unboundDataDelegate;
            ColumnsTags = columnsTags;
            CellStyleDelegate = cellStyleDelegate;
            CustomSummaryDelegate = customSummaryDelegate;
            CellCustomDrawDelegate = cellCustomDrawDelegate;
            CustomColumnDisplayTextDelegate = customColumnDisplayTextDelegate;
        }
    }
}