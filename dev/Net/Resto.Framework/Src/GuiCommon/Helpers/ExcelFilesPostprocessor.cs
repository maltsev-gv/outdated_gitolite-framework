using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Threading;
using DevExpress.XtraGrid.Views.Grid;
using Resto.Framework.Common;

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
        /// <param name="onProgress">Делегат обработки прогресса</param>
        /// <param name="rowsInSheet">Количество строк на листе</param>
        /// <param name="masksCount">Количество масок</param>
        /// <param name="curMaskIndex">Индекс текущей маски</param>
        /// <param name="rowNum">Индекс текущей строки</param>
        private static void SetProgress(OnProgressDelegate onProgress, int rowsInSheet, int masksCount, 
            int curMaskIndex, int rowNum)
        {
            if (onProgress == null)
                return;

            if (rowNum%1000 == 0)
            {
                int percentForColumn = 100 / masksCount;
                double percentForRow = (double)100 / rowsInSheet / masksCount;

                onProgress(null, percentForColumn * curMaskIndex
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
        /// <param name="onProgress">Делегат обработки прогресса</param>
        private static void ApplayColumnMaskForMergedColumn(object sheet,
            KeyValuePair<int, string> maskDescriptor, int rowsInSheet,
            int masksCount, int curMaskIndex, OnProgressDelegate onProgress)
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

                    SetProgress(onProgress, rowsInSheet, masksCount, curMaskIndex, rowNum);

                }
                finally
                {
                    ExcelHelper.ReleaseComReference(ref cell);
                }
            }
        }

        /// <summary>
        /// Применить для листа маски исходного GridView
        /// </summary>
        /// <param name="sheet">Лист</param>
        /// <param name="masks">Список масок</param>
        /// <param name="mergedCellsPresent">Присутствуют ли на листе объединенные ячейки</param>
        /// <param name="onProgress">Делегат обработки прогресса</param>
        private static void ApplayColumnsMasks(object sheet, ICollection<KeyValuePair<int, string>> masks,
            bool mergedCellsPresent, OnProgressDelegate onProgress)
        {
            if ((masks == null) || (masks.Count == 0))
                return;

            int rowsInSheet = ExcelHelper.GetSheetRowsCount(sheet);

            if ((mergedCellsPresent) && (onProgress != null))
                onProgress(null, 0);

            int curMaskIndex = 0;
            foreach (KeyValuePair<int, string> maskDescr in masks)
            {
                if (mergedCellsPresent)
                    ApplayColumnMaskForMergedColumn(sheet, maskDescr, rowsInSheet,
                                                    masks.Count, curMaskIndex, onProgress);
                else
                    ApplayColumnMaskForFlatColumn(sheet, maskDescr);

                curMaskIndex++;
            }

            if ((mergedCellsPresent) && (onProgress != null))
                onProgress(null, 100);
        }

        #region Открытие XLS-файлов без Excel
        /// <summary>
        /// Открыть файл Excel с помощью ассоциированной программу
        /// </summary>
        /// <param name="fileName">Имя файла</param>
        internal static bool OpenXlsFileWithoutExcel(string fileName)
        {
            Process process = new Process();
            process.StartInfo.FileName = fileName;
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
        internal static void OpenXlsFilesWithoutExcel(IEnumerable<string> files)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string fileName in files)
            {
                 if (!OpenXlsFileWithoutExcel(fileName))
                 {
                     if (sb.Length == 0)
                         sb.AppendLine("Не удалось открыть файл:");
                     sb.AppendLine("  " + fileName);
                 }
            }
            if (sb.Length != 0)
            {
                sb.AppendLine();
                sb.AppendLine("Возможно, не установлено ни одного приложения, ассоциированного с данным типом файлов");
                GuiUtil.ShowErrorMessage(null, sb.ToString(), "Ошибка");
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
        internal static void ProcessSheet(object appObj, object sheet, Dictionary<int, string> masks,
            bool mergedCellsPresent, int columnsCount, ExportParams exportParams)
        {
            #region Маски
            if ((exportParams.Modes & ExportModes.RestoreMasks) == ExportModes.RestoreMasks)
            {
                ApplayColumnsMasks(sheet, masks, mergedCellsPresent, exportParams.OnProgress);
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

            #region Заголовок
            if (!String.IsNullOrEmpty(exportParams.ReportCaption))
            {
                ExcelHelper.InsertCaption(appObj, sheet, exportParams.ReportCaption);
            }
            #endregion
        }

        private static void ProcessFile(string fileName, ExcelHelper hlp, object appObj,
            Dictionary<int, string> masks, bool mergedCellsPresent, int columnsCount,
            ExportParams exportParams)
        {
            // загружаем результат экспорта
            object workbook = hlp.LoadFile(appObj, fileName, false);
            object sheets = ReflectionHelper.GetProperty(workbook, "Sheets");
            object sheet = ReflectionHelper.GetProperty(sheets, "Item", 1);

            // применяем дополнительное форматирование
            try
            {
                OfficeHelper.SetScreenUpdating(appObj, false);
                ExcelHelper.SetUserControl(appObj, false);
                // обрабатываем файл
                ProcessSheet(appObj, sheet, masks, mergedCellsPresent, columnsCount, exportParams);
                // выравниваем колонки
                ExcelHelper.ActivateFirstCell(sheet);
                // сохраняем изменения
                hlp.SaveChanges(appObj, workbook, fileName);
                ExcelHelper.SetUserControl(appObj, true);
                ExcelHelper.SetScreenUpdating(appObj, true);
            }
            finally
            {
                OfficeHelper.ReleaseComReference(ref sheet);
                OfficeHelper.ReleaseComReference(ref sheets);
                OfficeHelper.ReleaseComReference(ref workbook);
            }
        }

        /// <summary>
        /// Произвести дополнительную обработку экспортированных файлов в соответствии с параметрами
        /// </summary>
        /// <param name="files">Список файлов</param>
        /// <param name="view">GridView с исходными данными</param>
        /// <param name="exportParams">Параметры экспорта</param>
        internal static void ProcessFiles(IEnumerable<string> files, GridView view,
            ExportParams exportParams)
        {
            if (((exportParams.Modes & ExportModes.ShowExcel) == ExportModes.ShowExcel) &&
                (!ExcelHelper.ExcelInstalled()))
            {
                OpenXlsFilesWithoutExcel(files);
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
                // открываем сгенерированные файлы
                appObj = hlp.GetOfficeObject();
                foreach (string fileName in files)
                {
                    ProcessFile(fileName, hlp, appObj, masks, mergedCellsPresent, columnsCount, exportParams);
                }
                // показываем Excel
                if ((exportParams.Modes & ExportModes.ShowExcel) == ExportModes.ShowExcel)
                {
                    ExcelHelper.SetObjectVisible(appObj, true);
                    // Освобождаем COM-ссылку
                    OfficeHelper.ReleaseComReference(ref appObj);
                }
                else
                {
                    hlp.CloseOfficeObj(ref appObj);
                }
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
    }
}