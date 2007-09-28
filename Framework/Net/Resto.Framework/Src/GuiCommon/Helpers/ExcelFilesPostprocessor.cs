using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;

namespace Resto.Framework.UI.Common.ExcelExport
{
    internal  static class ExcelFilesPostprocessor
    {
        private static readonly object syncObj = new object();

        private static void ApplayColumnMaskForFlatColumn(object sheet, 
            KeyValuePair<int, string> maskDescriptor)
        {
            lock (syncObj)
            {
                ExcelHelper.SetColumnMask(sheet, maskDescriptor.Key, maskDescriptor.Value);
            }
        }

        private static void ApplayColumnMaskForMergedColumn(object sheet, 
            KeyValuePair<int, string> maskDescriptor, int rowsInSheet,
            int filtersCount, int curFilterIndex, OnProgressDelegate onProgress)
        {
            lock (syncObj)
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

                        if (onProgress != null)
                        {
                            if (rowNum % 1000 == 0)
                            {
                                int percentForColumn = 100 / filtersCount;
                                double percentForRow = (double)100 / rowsInSheet / filtersCount;

                                onProgress(null, percentForColumn * curFilterIndex
                                                 + (int)Math.Round(rowNum * percentForRow));
                            }
                        }
                    }
                    finally
                    {
                        ExcelHelper.ReleaseComReference(ref cell);
                    }
                }
            }
        }

        private static void ApplayColumnsMasks(object appObj, object workbook, 
            ICollection<KeyValuePair<int, string>> masks,
            bool mergedCellsPresent, int columnsCount, OnProgressDelegate onProgress)
        {
            lock (syncObj)
            {
                if ((masks == null) || (masks.Count == 0))
                    return;

                object sheets = ReflectionHelper.GetProperty(workbook, "Sheets");
                object sheet = ReflectionHelper.GetProperty(sheets, "Item", 1);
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

                // выравниваем колонки
                ExcelHelper.AutofitColumns(appObj, sheet, 1, columnsCount);
                ExcelHelper.ActivateFirstCell(sheet);

                if ((mergedCellsPresent) && (onProgress != null))
                    onProgress(null, 100);

                Marshal.ReleaseComObject(sheet);
                Marshal.ReleaseComObject(sheets);
            }
        }
        

        internal static void ProcessFiles(IEnumerable<string> files, 
            ICollection<KeyValuePair<int, string>> masks, 
            bool mergedCellsPresent, int columnsCount, bool showExcel, 
            OnProgressDelegate onProgress)
        {
            lock (syncObj)
            {
                CultureInfo oldCulture = Thread.CurrentThread.CurrentCulture;
                Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
                try
                {
                    // открываем сгенерированные файлы
                    using (ExcelHelper hlp = new ExcelHelper())
                    {
                        object appObj = hlp.GetOfficeObject();
                        foreach (string fileName in files)
                        {
                            // загружаем результат экспорта
                            object workbook = hlp.LoadFile(appObj, fileName, false);

                            // применяем маски
                            try
                            {
                                OfficeHelper.SetScreenUpdating(appObj, false);
                                ExcelHelper.SetUserControl(appObj, false);
                                ApplayColumnsMasks(appObj, workbook, masks, mergedCellsPresent, columnsCount, onProgress);
                                // сохраняем изменения
                                hlp.SaveChanges(appObj, workbook, fileName);
                            }
                            finally
                            {
                                ExcelHelper.SetUserControl(appObj, true);
                                ExcelHelper.SetScreenUpdating(appObj, true);
                            }

                            Marshal.ReleaseComObject(workbook);
                            // показываем Excel
                            if (showExcel)
                                ExcelHelper.SetObjectVisible(appObj, true);
                        }
                        // Освобождаем COM-ссылку
                        OfficeHelper.ReleaseComReference(ref appObj);
                    }
                }
                finally
                {
                    Thread.CurrentThread.CurrentCulture = oldCulture;
                }
            }
        }
        
  
    }
}