using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Threading;
using DevExpress.XtraGrid.Views.Grid;
using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common.ExcelExport
{
    /// <summary>
    /// Вспомогательный класс для дополнительной обработки файлов эскпорта
    /// </summary>
    internal  static class ExcelFilesPostprocessor
    {
        /// <summary>
        /// Установить маску для колонки, не содержащей объединенных ячеек
        /// </summary>
        /// <param name="sheet">Лист</param>
        /// <param name="maskDescriptor">Описатель маски [индекс колонки, маска]</param>
        private static void ApplayColumnMaskForFlatColumn(object sheet, 
            KeyValuePair<int, string> maskDescriptor)
        {
            ExcelHelper.SetColumnMask(sheet, maskDescriptor.Key, maskDescriptor.Value);
        }

        /// <summary>
        /// Установить статус прогресса
        /// </summary>
        /// <param name="progress">Прогресс</param>
        /// <param name="rowsInSheet">Количество строк на листе</param>
        /// <param name="masksCount">Количество масок</param>
        /// <param name="curMaskIndex">Индекс текущей маски</param>
        /// <param name="rowNum">Индекс текущей строки</param>
        private static void SetProgress(IProgressForm progress, int rowsInSheet, int masksCount, 
            int curMaskIndex, int rowNum)
        {
            if (progress == null)
                return;

            if (rowNum%1000 == 0)
            {
                int percentForColumn = 100 / masksCount;
                double percentForRow = (double)100 / rowsInSheet / masksCount;

                progress.SetProgress(percentForColumn * curMaskIndex
                    + (int) Math.Round(rowNum * percentForRow));
            }                                
        }
        
        /// <summary>
        /// Установить маску для колонки, содержащей объединенные ячейки
        /// </summary>
        /// <param name="sheet">Лист</param>
        /// <param name="maskDescriptor">Описатель маски [индекс колонки, маска]</param>
        /// <param name="rowsInSheet">Количество строк на листе</param>
        /// <param name="masksCount">Количество масок</param>
        /// <param name="curMaskIndex">Индекс текущей маски</param>
        /// <param name="progress">Прогресс</param>
        private static void ApplayColumnMaskForMergedColumn(object sheet,
            KeyValuePair<int, string> maskDescriptor, int rowsInSheet,
            int masksCount, int curMaskIndex, IProgressForm progress)
        {
            for (int rowNum = 1; rowNum <= rowsInSheet; rowNum++)
            {
                object cell = null;
                try
                {
                    cell = ReflectionHelper.GetProperty(sheet, "Cells", rowNum, maskDescriptor.Key);
                    bool mergeCells = (bool) ReflectionHelper.GetProperty(cell, "MergeCells");
                    if (!mergeCells)
                        ReflectionHelper.SetProperty(cell, "NumberFormat", maskDescriptor.Value);

                    SetProgress(progress, rowsInSheet, masksCount, curMaskIndex, rowNum);

                }
                finally
                {
                    OfficeHelper.ReleaseComReference(ref cell);
                }
            }
        }

        /// <summary>
        /// Применить для листа маски исходного GridView
        /// </summary>
        /// <param name="sheet">Лист</param>
        /// <param name="masks">Список масок</param>
        /// <param name="mergedCellsPresent">Присутствуют ли на листе объединенные ячейки</param>
        /// <param name="progress">Прогресс</param>
        private static void ApplayColumnsMasks(object sheet, ICollection<KeyValuePair<int, string>> masks,
            bool mergedCellsPresent, IProgressForm progress)
        {
            if ((masks == null) || (masks.Count == 0))
                return;

            int rowsInSheet = ExcelHelper.GetSheetRowsCount(sheet);

            if ((mergedCellsPresent) && (progress != null))
                progress.SetProgress(0);

            int curMaskIndex = 0;
            foreach (KeyValuePair<int, string> maskDescr in masks)
            {
                if (mergedCellsPresent)
                    ApplayColumnMaskForMergedColumn(sheet, maskDescr, rowsInSheet,
                                                    masks.Count, curMaskIndex, progress);
                else
                    ApplayColumnMaskForFlatColumn(sheet, maskDescr);

                curMaskIndex++;
            }

            if ((mergedCellsPresent) && (progress != null))
                progress.SetProgress(100);
        }

        #region Открытие XLS-файлов без Excel
        /// <summary>
        /// Открыть файл Excel с помощью ассоциированной программу
        /// </summary>
        /// <param name="fileName">Имя файла</param>
        private static bool OpenXlsFileWithoutExcel(string fileName)
        {
            Process process = new Process {StartInfo = {FileName = fileName}};
            try
            {
                process.Start();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Открыть файлы Excel с помощью ассоциированной программы
        /// </summary>
        /// <param name="files">Список имен файлов</param>
        public static void OpenXlsFilesWithoutExcel(IEnumerable<string> files)
        {
            StringBuilder sb = new StringBuilder();
            string pathToFile = string.Empty;

            foreach (string fileName in files)
            {
                 if (!OpenXlsFileWithoutExcel(fileName))
                 {
                     if (sb.Length == 0)
                     {
                         sb.AppendLine(Resources.ExcelFilesPostprocessorFailedOpenFile);
                     }
                     sb.AppendLine("  " + fileName);
                     pathToFile = fileName;
                 }
            }
            if (sb.Length != 0)
            {
                OfficeHelper.OpenTempFolderResto(null, sb.ToString(), pathToFile);
            }                
        }

        #endregion

        /// <summary>
        /// Обработать лист экспортированной книги в соответствии с параметрами экспорта
        /// </summary>
        /// <param name="appObj">Объект приложения Excel</param>
        /// <param name="sheet">Лист</param>
        /// <param name="masks">Список масок</param>
        /// <param name="mergedCellsPresent">Есть ли на листе объединенные ячейки</param>
        /// <param name="columnsCount">Количество колонок грида</param>
        /// <param name="exportParams">Параметры экспорта</param>
        /// <param name="fileIndex">Индекс обрабатываемого файла</param>
        internal static void ProcessSheet(object appObj, object sheet, Dictionary<int, string> masks,
            bool mergedCellsPresent, int columnsCount, ExportParams exportParams, int fileIndex)
        {
            #region Маски
            if ((exportParams.Modes & ExportModes.RestoreMasks) == ExportModes.RestoreMasks)
            {
                ApplayColumnsMasks(sheet, masks, mergedCellsPresent, exportParams.Progress);
            }
            #endregion

            #region Автовыравнивание по горизонтали
            if ((exportParams.Modes & ExportModes.HorzAutoFit) == ExportModes.HorzAutoFit)
            {
                ExcelHelper.AutofitColumns(appObj, sheet);
            }
            #endregion

            #region Автовыравнивание по высоте
            if ((exportParams.Modes & ExportModes.VertAutoFit) == ExportModes.VertAutoFit)
            {
                ExcelHelper.AutofitRows(appObj, sheet);
            }
            #endregion

            #region Подбор размера
            if ((exportParams.Modes & ExportModes.AutoScale) == ExportModes.AutoScale)
            {
                ExcelHelper.PerformAutoScale(appObj, sheet);
            }
            #endregion

            #region Заголовок и название листа
            if ((exportParams.ReportsCaptions != null) && 
                (exportParams.ReportsCaptions.Count > 0) &&
                (fileIndex < exportParams.ReportsCaptions.Count) && 
                (!String.IsNullOrEmpty(exportParams.ReportsCaptions[fileIndex])))
            {
                ExcelHelper.InsertCaption(appObj, sheet, 
                    exportParams.ReportsCaptions[fileIndex], 
                    exportParams.ReportsCaptionDetails[fileIndex]);                

                if (!ExcelHelper.SetSheetName(sheet, exportParams.ReportsCaptions[fileIndex]))
                {
                    // TODO что-то нужно делать при совпадении имен листов
                }
            }
            #endregion
        }

        private static void ProcessFile(string fileName, int fileIndex, OfficeHelper hlp, object appObj,
            Dictionary<int, string> masks, bool mergedCellsPresent, int columnsCount,
            ExportParams exportParams)
        {
            // загружаем результат экспорта
            object workbook = hlp.LoadFile(appObj, fileName, false);
            object sheet = ExcelHelper.GetSheet(workbook, 1);
            // применяем дополнительное форматирование
            try
            {
                // обрабатываем файл
                ProcessSheet(appObj, sheet, masks, mergedCellsPresent, columnsCount, exportParams, fileIndex);
                ApplyAdditionalProcessors(appObj, workbook, exportParams);
            }
            finally
            {
                OfficeHelper.ReleaseComReference(ref sheet);
                OfficeHelper.ReleaseComReference(ref workbook);
            }
        }

        /// <summary>
        /// Применяет дополнительные пост-обработчики к книге Excel.
        /// </summary>
        private static void ApplyAdditionalProcessors(object appObj, object workbook, ExportParams exportParams)
        {
            if (exportParams.AdditionalProcessors != null)
            {
                exportParams.AdditionalProcessors.ForEach(processor 
                                                          => processor.ProcessSheet(appObj, workbook));
            }
        }

        internal static void MergeWorkbooks(IList<string> files, object appObj)
        {
            // .. мерджим все открытые книги в одну (первую)
            ExcelHelper.MergeWorkbooks(appObj, false);

            // .. удаляем все экспортные файлы, кроме одного (первого)
            for (int i = 1; i < files.Count; i++)
            {
                try
                {
                    System.IO.File.Delete(files[i]);
                }
                catch { }
            }
            
        }

        /// <summary>
        /// Произвести дополнительную обработку экспортированных файлов в соответствии с параметрами
        /// </summary>
        /// <param name="files">Список файлов</param>
        /// <param name="view">GridView с исходными данными</param>
        /// <param name="exportParams">Параметры экспорта</param>
        internal static void ProcessFiles(List<string> files, GridView view,
            ExportParams exportParams)
        {
            exportParams.CancellationTokenSource.Token.ThrowIfCancellationRequested();
            if (!ExcelHelper.ExcelInstalled())
            {
                if ((exportParams.Modes & ExportModes.ShowExcel) == ExportModes.ShowExcel)
                {
                    OpenXlsFilesWithoutExcel(files);
                }
                return;
            }

            Dictionary<int, string> masks = XtraMasksHelper.BuildExcelMasksForGridView(view);
            bool mergedCellsPresent = view.GroupedColumns.Count > 0;
            int columnsCount = view.VisibleColumns.Count;

            CultureInfo oldCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            ExcelHelper hlp = new ExcelHelper(false);
            object appObj = null;
            try
            {
                // создаем объект Excel
                appObj = hlp.GetOfficeObject();
                OfficeHelper.SetScreenUpdating(appObj, false);
                ExcelHelper.SetUserControl(appObj, false);

                // .. применяем форматирование
                for (int fileIndex = 0; fileIndex < files.Count; fileIndex++ )
                    //foreach (string fileName in files)
                {
                    exportParams.CancellationTokenSource.Token.ThrowIfCancellationRequested();
                    string fileName = files[fileIndex];
                    ProcessFile(fileName, fileIndex, hlp, appObj, masks, mergedCellsPresent, columnsCount, exportParams);
                }
                // мерджим все открытые книги в одну (первую)
                MergeWorkbooks(files, appObj);

                ExcelHelper.ActivateFirstSheet(appObj);
                object firstWorkbook = ExcelHelper.GetFirstWorkbook(appObj);
                hlp.SaveChanges(appObj, firstWorkbook, files[0]);
                OfficeHelper.ReleaseComReference(ref firstWorkbook);

                ExcelHelper.SetUserControl(appObj, true);
                OfficeHelper.SetScreenUpdating(appObj, true);

                // показываем Excel
                if ((exportParams.Modes & ExportModes.ShowExcel) == ExportModes.ShowExcel)
                {
                    OfficeHelper.SetObjectVisible(appObj, true);
                    // Освобождаем COM-ссылку
                    OfficeHelper.ReleaseComReference(ref appObj);
                }
                else
                {
                    hlp.CloseOfficeObj(ref appObj);
                }
            }
            catch (OperationCanceledException)
            {
                hlp.CloseOfficeObj(ref appObj);
                throw;
            }
            finally
            {
                hlp.Dispose();
                Thread.CurrentThread.CurrentCulture = oldCulture;
            }
        }
    }
}

