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
        public Stream LayoutSettings { get; set;}

        /// <summary>
        /// Источник данных грида
        /// </summary>
        public ICollection<IList> GridData { get; set; }

        /// <summary>
        /// Индекс выделенной строки в исходном гриде
        /// </summary>
        public int SelectedRowInd { get; set;}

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

        public CustomColumnSortEventHandler CustomSortDelegate { get; set;}

        public CustomColumnDataEventHandler UnboundDataDelegate { get; set;}

        public RowCellStyleEventHandler CellStyleDelegate { get; set;}

        public CustomSummaryEventHandler CustomSummaryDelegate { get; set; }

        public RowCellCustomDrawEventHandler CellCustomDrawDelegate { get; set; }

        public CustomColumnDisplayTextEventHandler CustomColumnDisplayTextDelegate { get; set; }

        public Dictionary<string, object> ColumnsTags { get; set; }

        public Dictionary<string, IFormatProvider> ColumnsFormatProviders { get; set; }

        public IList<string> ReportsCaptions { get; set;}

        public IList<IList<string>> ReportsCaptionDetails { get; set; }

        /// <summary>
        /// Коллекция дополнительных обработчиков книг Excel.
        /// Если коллекция непустая, входящие в нее обработчики будут применены к полученному
        /// файлу книги Excel.
        /// </summary>
        public IEnumerable<IWorkbookPostProcessor> AdditionalProcessors { get; set; }

        public IList<string> ExportedFilesName { get; set; }

    }
}