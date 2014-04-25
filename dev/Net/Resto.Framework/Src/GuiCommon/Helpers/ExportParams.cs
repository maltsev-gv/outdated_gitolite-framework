using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.IO;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using JetBrains.Annotations;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common.ExcelExport
{
    /// <summary>
    /// Класс-описатель параметров экспорта в Excel.
    /// </summary>
    internal sealed class ExportParams
    {
        public ExportParams()
        {
            Modes = ExportModes.Default;
        }

        public CancellationTokenSource CancellationTokenSource { get; set; }

        /// <summary>
        /// Поток, содержащий настройки грида из которого нужно произвести экспорт
        /// </summary>
        public Stream LayoutSettings { get; set; }

        /// <summary>
        /// Источник данных грида
        /// </summary>
        public ICollection<IList> GridData { get; set; }

        /// <summary>
        /// Индекс выделенной строки в исходном гриде
        /// </summary>
        public int SelectedRowInd { get; set; }

        /// <summary>
        /// Изменять ли имя файла при экспорте
        /// </summary>
        public static bool ChangeFileName { get; set; }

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
                    exportFileName = GetFileNameWithDateTime(value);
                }
                else
                {
                    exportFileName = value;
                }
            }
        }

        /// <summary>
        /// Прогресс-бар
        /// </summary>
        public IProgressForm Progress { get; set; }

        /// <summary>
        /// Показывать ли Excel после экспорта
        /// </summary>
        public bool ShowExcel { get; set; }

        /// <summary>
        /// Режим экспорта (набор флагов из ExportModes)
        /// </summary>
        public ExportModes Modes { get; set; }

        public CustomColumnSortEventHandler CustomSortDelegate { get; set; }

        public CustomColumnDataEventHandler UnboundDataDelegate { get; set; }

        public RowCellStyleEventHandler CellStyleDelegate { get; set; }

        public CustomSummaryEventHandler CustomSummaryDelegate { get; set; }

        public RowCellCustomDrawEventHandler CellCustomDrawDelegate { get; set; }

        public CustomColumnDisplayTextEventHandler CustomColumnDisplayTextDelegate { get; set; }

        public Dictionary<string, object> ColumnsTags { get; set; }

        public Dictionary<string, IFormatProvider> ColumnsFormatProviders { get; set; }

        public IList<string> ReportsCaptions { get; set; }

        public IList<IList<string>> ReportsCaptionDetails { get; set; }

        /// <summary>
        /// Коллекция дополнительных обработчиков книг Excel.
        /// Если коллекция непустая, входящие в нее обработчики будут применены к полученному
        /// файлу книги Excel.
        /// </summary>
        public IEnumerable<IWorkbookPostProcessor> AdditionalProcessors { get; set; }

        public IList<string> ExportedFilesName { get; set; }

        /// <summary>
        /// К имени файла добавляем время для обеспечения уникальности.
        /// </summary>
        public static string GetFileNameWithDateTime([NotNull] string pathToFile)
        {
            var dirName = Path.GetDirectoryName(pathToFile) + "\\";
            if (String.IsNullOrEmpty(dirName))
                dirName = OfficeHelper.TEMP_FOLDER_RESTO;
            var fileName = Path.GetFileNameWithoutExtension(pathToFile);
            var extension = Path.GetExtension(pathToFile);
            if (String.IsNullOrEmpty(extension))
            {
                extension = OfficeFileExt.ofExcelDocument;
            }
            return String.Concat(
                dirName,
                fileName,
                " ",
                DateTime.Now.ToString("dd.MM.yyyy HH.mm.ss"),
                extension);
        }

    }
}