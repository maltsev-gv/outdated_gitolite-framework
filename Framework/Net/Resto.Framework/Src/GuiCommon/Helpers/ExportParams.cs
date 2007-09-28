using System;
using System.Threading;
using System.IO;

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
            if (layoutSettings != null)
                layoutSettings.Dispose();
            if (readyForExportEvent != null)
                readyForExportEvent.Close();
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

        private readonly Stream layoutSettings;
        /// <summary>
        /// Поток, содержащий настройки грида из которого нужно произвести экспорт
        /// </summary>
        public Stream LayoutSettings
        {
            get { return layoutSettings; }
        }

        private readonly object gridData;
        /// <summary>
        /// Источник данных грида
        /// </summary>
        public object GridData
        {
            get { return gridData; }
        }

        private readonly bool selectedOnly;
        /// <summary>
        /// Экспортировать ли только выделенные
        /// </summary>
        public bool SelectedOnly
        {
            get { return selectedOnly; }
        }

        private readonly int selectedRowInd;
        /// <summary>
        /// Индекс выделенной строки в исходном гриде
        /// </summary>
        public int SelectedRowInd
        {
            get { return selectedRowInd; }
        }

        private readonly LongOperationCompleteDelegate completeDelegate;
        /// <summary>
        /// Делегат для оповещения об окончании операции
        /// </summary>
        public LongOperationCompleteDelegate CompleteDelegate
        {
            get { return completeDelegate; }
        }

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
                    exportFileName = Path.GetTempFileName() + "." + OfficeFileExt.ofExcelDocument;
                }
                else
                {
                    string dirName = Path.GetDirectoryName(value);
                    if (String.IsNullOrEmpty(dirName))
                        dirName = Path.GetTempPath();
                    string fileName = Path.GetFileNameWithoutExtension(value);
                    string extension = Path.GetExtension(value);
                    if (String.IsNullOrEmpty(extension))
                    {
                        extension = OfficeFileExt.ofExcelDocument;
                    }
                    exportFileName = String.Concat(
                        dirName,
                        fileName,
                        "_",
                        DateTime.Now.ToString("dd.MM.yy_HH.mm.ss"),
                        extension);
                }
            }
        }

        private readonly OnProgressDelegate onProgress;
        public OnProgressDelegate OnProgress
        {
            get { return onProgress; }
        }

        private readonly bool showExcel;
        public bool ShowExcel
        {
            get { return showExcel; }
        }

        public ExportParams(Stream layoutSettings, object gridData,
            LongOperationCompleteDelegate completeDelegate, OnProgressDelegate onProgress,
            string exportFileName, bool selectedOnly, int selectedRowInd, bool showExcel)
        {
            this.layoutSettings = layoutSettings;
            this.gridData = gridData;
            this.completeDelegate = completeDelegate;
            ExportFileName = exportFileName;
            this.selectedOnly = selectedOnly;
            this.onProgress = onProgress;
            this.selectedRowInd = selectedRowInd;
            this.showExcel = showExcel;
        }
    }
}