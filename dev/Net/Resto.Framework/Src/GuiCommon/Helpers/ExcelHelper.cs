using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Globalization;
using System.Text;

using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Класс для работы с MS Excel
    /// </summary>
    public class ExcelHelper : OfficeHelper
    {
        private static bool excelInstalled;
        private static bool excelInstalledChecked;

        private const int SHEET_NAME_LENGTH = 28;
        public const int MAX_XLS_COLUMNS_COUNT = 256;

        public ExcelHelper()
        {
        }

        public ExcelHelper(bool connectToExistingObject)
            : base(connectToExistingObject)
        {
        }

        /// <summary>
        /// Культура для потока.
        /// </summary>
        public static CultureInfo CurrentCulture
        {
            get; set; 
        }

        /// <summary>
        /// Инсталлирован ли Excel?
        /// </summary>
        /// <returns>true/false</returns>
        public static bool ExcelInstalled()
        {
            lock (staticSyncObj)
            {
                if (excelInstalledChecked)
                    return excelInstalled;

                using (ExcelHelper hlp = new ExcelHelper())
                {
                    excelInstalled = hlp.Installed();
                    excelInstalledChecked = true;
                    return excelInstalled;
                }
            }
        }

        // явное обозначение формата файла (XLS), актуально дя Office 2007
        private const int xlWorkbookNormal = -4143;

        private const string EXCEL_PROGID = "Excel.Application";

        /// <summary>
        /// ProgID Excel
        /// </summary>
        /// <returns>ProgID</returns>
        protected override string GetProgID()
        {
            return EXCEL_PROGID;
        }

        /// <summary>
        /// Закрытие объекта Excel
        /// </summary>
        /// <param name="obj"></param>
        public override void CloseOfficeObj(ref object obj)
        {
            if (obj == null)
                return;
            // если Excel еще не закрыт - пытаемся закрыть
            try
            {
                // отключаем предупреждения 
                SetDisplayAlert(obj, false);
                // вызываем метод Quit
                ReflectionHelper.CallMethod(obj, "Quit");
            }
            catch { }
            base.CloseOfficeObj(ref obj);
        }

        public bool IsExcel2010OrAbove(object appObj)
        {
            var version = GetVersion(appObj);
            var majorNumber = int.Parse(version.Split('.')[0]);
            return majorNumber >= 14;
        }

        /// <summary>
        /// Отключение различных предупреждений
        /// </summary>
        /// <param name="appObj">объект Excel</param>
        /// <param name="displayAlert">включить/выключить предупрежения</param>
        public override void SetDisplayAlert(object appObj, bool displayAlert)
        {
            ReflectionHelper.SetProperty(appObj, "DisplayAlerts", displayAlert);
        }

        /// <summary>
        /// Отключение реакции Excel на действия пользователя
        /// </summary>
        /// <param name="appObj">объект Excel</param>
        /// <param name="userControl">включить/отключить</param>
        public static void SetUserControl(object appObj, bool userControl)
        {
            ReflectionHelper.SetProperty(appObj, "UserControl", userControl);
        }

        /// <summary>
        /// Расширение для файлов Excel
        /// </summary>
        /// <returns>расширение</returns>
        public override string GetFileExt()
        {
            return OfficeFileExt.ofExcelDocument;
        }

        /// <summary>
        /// получение коллекции Workbooks
        /// </summary>
        /// <param name="applicationObject">объект Excel</param>
        /// <returns>коллекция Workbooks</returns>
        public static object GetWorkbooks(object applicationObject)
        {
            return ReflectionHelper.GetProperty(applicationObject, "Workbooks");
        }

        /// <summary>
        /// Загрузить документ
        /// </summary>
        /// <param name="appObj">объект Excel</param>
        /// <param name="fileName">имя файла документа</param>
        /// <param name="openReadOnly">открыть только для чтения</param>
        public override object LoadFile(object appObj, string fileName, bool openReadOnly)
        {
            object workbooksObj = null;
            try
            {
                // Новая фича Excel 2010 (Office File Validation), не открывает файлы, сгенерированные DevExpress.
                // Отключаем проверку нашего файла
                if (IsExcel2010OrAbove(appObj))
                {
                    ReflectionHelper.SetProperty(appObj, "FileValidation", 1);
                }

                // получаем коллекцию Workbooks
                workbooksObj = GetWorkbooks(appObj);
                // Пробуем открыть книгу
                return ReflectionHelper.CallMethod(workbooksObj, "Open",
                  fileName, Type.Missing, openReadOnly, Type.Missing, Type.Missing, Type.Missing,
                  Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing,
                  Type.Missing, Type.Missing, Type.Missing);
            }
            catch (Exception e)
            {
                throw new RestoException(String.Format("Can not open file '{0}'", fileName), e);
            }
            finally
            {
                ReleaseComReference(ref workbooksObj);
            }
        }

        /// <summary>
        /// Сохранить файл
        /// </summary>
        /// <param name="workbook">Книга Excel</param>
        /// <param name="fileName">Имя файла</param>
        private static void InternalSaveChanges(object workbook, string fileName)
        {
            // сохраняем в файл
            try
            {
                ReflectionHelper.CallMethod(workbook, "_SaveAs",
                                            fileName, // Filename: OleVariant; 
                                            xlWorkbookNormal, // FileFormat: OleVariant; 
                                            Missing.Value, // Password: OleVariant; 
                                            Missing.Value, // WriteResPassword: OleVariant; 
                                            Missing.Value, // ReadOnlyRecommended: OleVariant; 
                                            Missing.Value, // CreateBackup: OleVariant; 
                                            Missing.Value, // AccessMode: XlSaveAsAccessMode; 
                                            Missing.Value, // ConflictResolution: OleVariant; 
                                            Missing.Value, // AddToMru: OleVariant; 
                                            Missing.Value, // TextCodepage: OleVariant; 
                                            Missing.Value // TextVisualLayout: OleVariant; 
                    );
            }
            catch (Exception e)
            {
                throw new RestoException(String.Format("Can not save changes to file {0}", fileName), e);
            }
        }

        /// <summary>
        /// Получить первую книгу
        /// </summary>
        /// <param name="excelObj">объект Application</param>
        /// <returns>первая книга</returns>
        public static object GetFirstWorkbook(object excelObj)
        {
            return GetWorkbook(excelObj, 1);
        }

        /// <summary>
        /// Получить книгу
        /// </summary>
        /// <param name="excelObj">объект Application</param>
        /// <param name="workbookInd">индекс книги</param>
        /// <returns>книга</returns>
        public static object GetWorkbook(object excelObj, int workbookInd)
        {
            object workbooks = null;
            try
            {
                workbooks = GetWorkbooks(excelObj);
                return ReflectionHelper.GetProperty(workbooks, "Item", workbookInd);
            }
            finally
            {
                ReleaseComReference(ref workbooks);
            }
        }

        /// <summary>
        /// Получить кол-во открытых книг
        /// </summary>
        /// <param name="excelObj">объект Application</param>
        /// <returns>кол-во открытых книг</returns>
        public static int GetWorkbooksCount(object excelObj)
        {
            object workbooks = null;
            try
            {
                workbooks = GetWorkbooks(excelObj);
                return (int)ReflectionHelper.GetProperty(workbooks, "Count");
            }
            finally
            {
                ReleaseComReference(ref workbooks);
            }
        }

        /// <summary>
        /// Сохранить изменения
        /// </summary>
        /// <param name="appObj">объект Application</param>
        /// <param name="docObj">документ</param>
        /// <param name="fileName">имя файла</param>
        public override void SaveChanges(object appObj, object docObj, string fileName)
        {
            object document = docObj;
            try
            {
                if (document == null)
                    document = GetFirstWorkbook(appObj);
                SetDisplayAlert(appObj, false);
                InternalSaveChanges(document, fileName);
                SetDisplayAlert(appObj, true);
            }
            finally
            {
                ReleaseComReference(ref document);
            }
        }

        /// <summary>
        /// Закрыть коллекцию книг
        /// </summary>
        /// <param name="excelObj">объект Excel</param>
        public static void CloseWorkBooks(object excelObj)
        {
            object workbooks = null;
            try
            {
                workbooks = GetWorkbooks(excelObj);
                ReflectionHelper.CallMethod(workbooks, "Close");
            }
            finally
            {
                ReleaseComReference(ref workbooks);
            }
        }

        /// <summary>
        /// Создать пустой документ
        /// </summary>
        /// <param name="excelObject">объект Application</param>
        /// <param name="fileName">имя файла</param>
        /// <returns>новый документ (workbook)</returns>
        public override object CreateEmptyDocument(object excelObject, string fileName)
        {
            object workbooks = null;
            try
            {
                // добавляем пустую книгу
                workbooks = GetWorkbooks(excelObject);
                object workbook = ReflectionHelper.CallMethod(workbooks, "Add");
                InternalSaveChanges(workbook, fileName);
                return workbook;
            }
            finally
            {
                ReleaseComReference(ref workbooks);
            }
        }

        /// <summary>
        /// Получить текущую выделенную область
        /// </summary>
        /// <param name="appObj">Объект приложения</param>
        /// <returns>Выделенная область</returns>
        private static object GetSelection(object appObj)
        {
            return ReflectionHelper.GetProperty(appObj, "Selection");
        }

        /// <summary>
        /// Выделить содержимое листа
        /// </summary>
        /// <param name="appObj">Объект приложения</param>
        /// <param name="sheet">Лист</param>
        /// <returns>Выделенная область</returns>
        private static object SelectAll(object appObj, object sheet)
        {
            object cells = null;
            try
            {
                cells = ReflectionHelper.GetProperty(sheet, "Cells");
                ReflectionHelper.CallMethod(cells, "Select");
                return GetSelection(appObj);
            }
            finally
            {
                ReleaseComReference(ref cells);
            }
        }

        /// <summary>
        /// Произвести автовыравнивание
        /// </summary>
        /// <param name="appObj">Объект приложения</param>
        /// <param name="sheet">Лист</param>
        /// <param name="propName">Название свойства объектной модели для которого нужно вызвать метод автовыравнивания</param>
        private static void AutofitRangeProp(object appObj, object sheet, string propName)
        {
            object selection = SelectAll(appObj, sheet);
            object prop = null;
            try
            {
                prop = ReflectionHelper.GetProperty(selection, propName);
                ReflectionHelper.CallMethod(prop, "AutoFit");
            }
            finally
            {
                ReleaseComReference(ref prop);
                ReleaseComReference(ref selection);
            }
        }

        /// <summary>
        /// Выполнить автовыравнивание для столбцов
        /// </summary>
        /// <param name="appObj">объект Excel</param>
        /// <param name="sheet">лист</param>
        public static void AutofitColumns(object appObj, object sheet)
        {
            AutofitRangeProp(appObj, sheet, "Columns");
        }

        /// <summary>
        /// Выполнить автовыравнивание для строк
        /// </summary>
        /// <param name="appObj">объект Excel</param>
        /// <param name="sheet">лист</param>
        public static void AutofitRows(object appObj, object sheet)
        {
            AutofitRangeProp(appObj, sheet, "Rows");
        }

        /// <summary>
        /// Выбрать оптимальную ориентации страницы
        /// </summary>
        /// <param name="appObj">приложение Excel</param>
        /// <param name="sheet">лист</param>
        public static void PerformAutoScale(object appObj, object sheet)
        {
            object usedRange = null;
            object pageSetup = null;
            try
            {
                pageSetup = ReflectionHelper.GetProperty(sheet, "PageSetup");

                #region RMS-31139 workaround

                try
                {
                    ReflectionHelper.SetProperty(pageSetup, "Orientation", ReflectionHelper.GetProperty(pageSetup, "Orientation"));
                }
                catch (System.Reflection.TargetInvocationException exc)
                {
                    if (exc.InnerException is System.Runtime.InteropServices.COMException)
                    {
                        // Логика такая: если мы не смогли установить свойство Orientation по причине того, 
                        // что Excel не поддерживает установку данного свойства в текущих условиях, то выходим
                        // (все равно оптимальную ориентацию страницы нам установить не удастся)
                        return;
                    }
                    else
                    {
                        throw;
                    }
                }

                #endregion

                object pageShift = ReflectionHelper.CallMethod(appObj, "InchesToPoints", 0.5);
                ReflectionHelper.SetProperty(pageSetup, "HeaderMargin", 0);
                ReflectionHelper.SetProperty(pageSetup, "FooterMargin", 0);
                ReflectionHelper.SetProperty(pageSetup, "TopMargin", pageShift);
                ReflectionHelper.SetProperty(pageSetup, "BottomMargin", pageShift);
                ReflectionHelper.SetProperty(pageSetup, "RightMargin", pageShift);
                ReflectionHelper.SetProperty(pageSetup, "LeftMargin", pageShift);
                ReflectionHelper.SetProperty(pageSetup, "PrintHeadings", false);
                XlPaperSize paperSize = (XlPaperSize)Convert.ToInt32(ReflectionHelper.GetProperty(pageSetup, "PaperSize"));
                SizeF? inchSize;
                if ((PageSizeHelper.TryParsePaperSize(paperSize, out inchSize)) && (inchSize != null))
                {
                    usedRange = ReflectionHelper.GetProperty(sheet, "UsedRange");
                    double tableWidth = (double)ReflectionHelper.GetProperty(usedRange, "Width");

                    double fullWidth = (double)ReflectionHelper.CallMethod(appObj, "InchesToPoints", inchSize.Value.Width);
                    double leftMargin = (double)ReflectionHelper.GetProperty(pageSetup, "LeftMargin");
                    double rightMargin = (double)ReflectionHelper.GetProperty(pageSetup, "RightMargin");
                    double printAreaWidth = fullWidth - leftMargin - rightMargin;

                    XlPageOrientation orientation = (tableWidth > printAreaWidth)
                                                        ? XlPageOrientation.xlLandscape
                                                        : XlPageOrientation.xlPortrait;
                    ReflectionHelper.SetProperty(pageSetup, "Orientation", orientation);
                }

                ReflectionHelper.SetProperty(pageSetup, "Zoom", false);
                ReflectionHelper.SetProperty(pageSetup, "FitToPagesWide", 1);
                ReflectionHelper.SetProperty(pageSetup, "FitToPagesTall", false);
            }
            finally
            {
                ReleaseComReference(ref usedRange);
                ReleaseComReference(ref pageSetup);
            }
        }

        /// <summary>
        /// Выбрать оптимальную ориентацию страницу для всех листов всенх открытых книг
        /// </summary>
        /// <param name="appObj">Приложение Excel</param>
        public static void PerformAutoScale(object appObj)
        {
            object workbooks = null;
            try
            {
                workbooks = GetWorkbooks(appObj);
                int workbooksCount = GetWorkbooksCount(appObj);
                for (int curWorkbookInd = 1; curWorkbookInd <= workbooksCount; curWorkbookInd++)
                {
                    object workbook = GetWorkbook(appObj, curWorkbookInd);
                    int sheetsCount = GetSheetsCount(workbook);
                    for (int curSheetInd = 1; curSheetInd <= sheetsCount; curSheetInd++)
                    {
                        object sheet = GetSheet(workbook, curSheetInd);
                        PerformAutoScale(appObj, sheet);
                        ReleaseComReference(ref sheet);
                    }
                    ReleaseComReference(ref workbook);
                }
            }
            finally
            {
                ReleaseComReference(ref workbooks);
            }
        }

        /// <summary>
        /// Вставить в начало листа строку текста
        /// </summary>
        /// <param name="appObj">Объект приложения</param>
        /// <param name="sheet">Лист</param>
        /// <param name="fontName">Название шрифта</param>
        /// <param name="fontSize">Размер шрифта</param>
        /// <param name="isBold">true - жирный / false - обычный</param>
        /// <param name="text">Содержимое строки</param>
        private static void InsertTopRow(object appObj, object sheet,
            string fontName, int fontSize, bool isBold, string text)
        {
            ActivateFirstCell(sheet);
            object firstCell = null;
            object entireRow = null;
            object font = null;
            try
            {
                firstCell = GetSelection(appObj);
                entireRow = ReflectionHelper.GetProperty(firstCell, "EntireRow");
                ReleaseComReference(ref firstCell);
                ReflectionHelper.CallMethod(entireRow, "Insert");
                ActivateFirstCell(sheet);
                firstCell = GetSelection(appObj);
                ReflectionHelper.SetProperty(firstCell, "NumberFormat", "@");
                font = ReflectionHelper.GetProperty(firstCell, "Font");
                ReflectionHelper.SetProperty(font, "Name", fontName);
                ReflectionHelper.SetProperty(font, "Size", fontSize);
                ReflectionHelper.SetProperty(font, "Bold", isBold);
                ReflectionHelper.SetProperty(firstCell, "FormulaR1C1", text);
            }
            finally
            {
                ReleaseComReference(ref entireRow);
                ReleaseComReference(ref font);
                ReleaseComReference(ref firstCell);
            }
        }

        /// <summary>
        /// Вставить заголовок отчета
        /// </summary>
        /// <param name="appObj">Объект приложения</param>
        /// <param name="sheet">Лист</param>
        /// <param name="caption">Заголовок</param>
        /// <param name="captionDetails">Шапка</param>
        public static void InsertCaption(object appObj, object sheet,
            string caption, IList<string> captionDetails)
        {
            // если заданы строки шапки - вставляем их, начиная с последней (так удобней в реализации)
            if ((captionDetails != null) && (captionDetails.Count > 0))
            {
                // .. пустая строка
                InsertTopRow(appObj, sheet, "Tahoma", 10, false, String.Empty);
                // .. строки шапки
                for (int i = captionDetails.Count - 1; i >= 0; i--)
                {
                    InsertTopRow(appObj, sheet, "Tahoma", 10, false, captionDetails[i]);
                }
                // .. пустая строка
                InsertTopRow(appObj, sheet, "Tahoma", 10, false, String.Empty);
            }
            // вставляем заголовок
            InsertTopRow(appObj, sheet, "Tahoma", 14, true, caption);
        }

        /// <summary>
        /// Устанавливает значение ячейки листа Excel.
        /// </summary>
        /// <param name="appObj">Объект приложения.</param>
        /// <param name="sheet">Лист с ячейкой для установки значения.</param>
        /// <param name="targetCell">Ячейка для установки значения.</param>
        /// <param name="value">Значение для применения к ячейке.</param>
        public static void SetCellValue(object appObj, object sheet, string targetCell, string value)
        {
            object cellToEdit = null;
            try
            {
                SelectRange(sheet, targetCell);
                cellToEdit = GetSelection(appObj);
                ReflectionHelper.SetProperty(cellToEdit, "Value", value);
            }
            finally
            {
                ReleaseComReference(ref cellToEdit);
            }
        }

        /// <summary>
        /// Установить маску для ячеек колонки (работает непправильно если в листе присутствуют объединенные ячейки)
        /// </summary>
        /// <param name="sheet">лист</param>
        /// <param name="columnIndex">индекс колонки</param>
        /// <param name="mask">маска</param>
        public static void SetColumnMask(object sheet, int columnIndex, string mask)
        {
            object range = null;
            try
            {
                range = ReflectionHelper.GetProperty(sheet, "Columns", columnIndex);
                ReflectionHelper.SetProperty(range, "NumberFormat", mask);
            }
            finally
            {
                ReleaseComReference(ref range);
            }
        }

        /// <summary>
        /// Получить количество строк на листе
        /// </summary>
        /// <param name="sheet">лист</param>
        /// <returns>количество строк</returns>
        public static int GetSheetRowsCount(object sheet)
        {
            object range = null;
            object rows = null;
            try
            {
                range = ReflectionHelper.GetProperty(sheet, "UsedRange");
                rows = ReflectionHelper.GetProperty(range, "Rows");
                int rowsCount = (int)ReflectionHelper.GetProperty(rows, "Count");
                return rowsCount;
            }
            finally
            {
                ReleaseComReference(ref rows);
                ReleaseComReference(ref range);
            }
        }

        /// <summary>
        /// Активировать первую ячейку на листе
        /// </summary>
        /// <param name="sheet">лист</param>
        public static void ActivateFirstCell(object sheet)
        {
            object range = null;
            try
            {
                range = ReflectionHelper.GetProperty(sheet, "Range", "A1");
                ReflectionHelper.CallMethod(range, "Select");
            }
            finally
            {
                ReleaseComReference(ref range);
            }
        }

        /// <summary>
        /// Выделяет данный диапазон ячеек на листе.
        /// </summary>
        /// <param name="sheet">Лист.</param>
        /// <param name="rangeToActivate">Диапазон ячеек для выделения.</param>
        public static void SelectRange(object sheet, string rangeToActivate)
        {
            object range = null;
            try
            {
                range = ReflectionHelper.GetProperty(sheet, "Range", rangeToActivate);
                ReflectionHelper.CallMethod(range, "Select");
            }
            finally
            {
                ReleaseComReference(ref range);
            }
        }

        /// <summary>
        /// Возвращает первую незанятую (сверху вниз, справа налево) ячейку листа 
        /// </summary>
        /// <param name="sheet">Лист</param>
        public static object GetFirstUnusedCell(object sheet)
        {
            object range = null;
            object rows = null;
            object offset = null;
            object cells = null;

            try
            {
                range = ReflectionHelper.GetProperty(sheet, "UsedRange");
                rows = ReflectionHelper.GetProperty(range, "Rows");
                int rowsCount = (int) ReflectionHelper.GetProperty(rows, "Count");
                offset = ReflectionHelper.GetProperty(range, "Offset", rowsCount + 1, 0);
                cells = ReflectionHelper.GetProperty(offset, "Cells", 1, 1);
            }
            finally
            {
                ReleaseComReference(ref offset);
                ReleaseComReference(ref rows);
                ReleaseComReference(ref range);
            }

            return cells;
        }

        /// <summary>
        /// Активировать первый лист первой книги.
        /// </summary>
        /// <param name="appObj">Объект приложения</param>
        public static void ActivateFirstSheet(object appObj)
        {
            object firstWorkbook = null;
            try
            {
                firstWorkbook = GetFirstWorkbook(appObj);
                ActivateFirstSheet(appObj, firstWorkbook);
            }
            finally
            {
                ReleaseComReference(ref firstWorkbook);
            }
        }

        /// <summary>
        /// Активировать первый лист данной книги.
        /// </summary>
        /// <param name="appObj">Объект приложения.</param>
        /// <param name="workbook">Книга для активации первого листа.</param>
        public static void ActivateFirstSheet(object appObj, object workbook)
        {
            object firstSheet = null;
            try
            {
                firstSheet = GetSheet(workbook, 1);
                ReflectionHelper.CallMethod(firstSheet, "Activate");
                ActivateFirstCell(firstSheet);
            }
            finally
            {
                ReleaseComReference(ref firstSheet);
            }
        }

        /// <summary>
        /// Получить лист
        /// </summary>
        /// <param name="workbook">Книга</param>
        /// <param name="sheetIndex">Индекс листа</param>
        /// <returns>Лист</returns>
        public static object GetSheet(object workbook, int sheetIndex)
        {
            object sheets = null;
            try
            {
                sheets = ReflectionHelper.GetProperty(workbook, "Sheets");
                return ReflectionHelper.GetProperty(sheets, "Item", sheetIndex);
            }
            finally
            {
                ReleaseComReference(ref sheets);
            }
        }

        /// <summary>
        /// Получить кол-во листов в книге
        /// </summary>
        /// <param name="workbook">Книга</param>
        /// <returns>Кол-во листов</returns>
        public static int GetSheetsCount(object workbook)
        {
            object sheets = null;
            try
            {
                sheets = ReflectionHelper.GetProperty(workbook, "Sheets");
                return (int)ReflectionHelper.GetProperty(sheets, "Count");
            }
            finally
            {
                ReleaseComReference(ref sheets);
            }
        }

        /*public static void SwithToNormalView(object appObj)
        {
            object window = null;
            try
            {
                window = ReflectionHelper.GetProperty(appObj, "ActiveWindow");
                ReflectionHelper.SetProperty(window, "View", 1);
            }
            finally
            {
                ReleaseComReference(ref window);
            }
        }*/

        /// <summary>
        /// Закрыть все листы книги, за исключением первого
        /// </summary>
        /// <param name="workbook">Книга</param>
        public static void CloseAllSheetsExcludeFirst(object workbook)
        {
            int sheetsCount = GetSheetsCount(workbook);
            for (int curSheetInd = sheetsCount; curSheetInd > 1; curSheetInd--)
            {
                CloseSheet(workbook, curSheetInd);
            }
        }

        /// <summary>
        /// Закрыть первый лист
        /// </summary>
        /// <param name="workbook">книга</param>
        public static void CloseFirstSheet(object workbook)
        {
            CloseSheet(workbook, 1);
        }

        /// <summary>
        /// Закрыть лист
        /// </summary>
        /// <param name="workbook">книга</param>
        /// <param name="sheetIndex">индекс книги</param>
        private static void CloseSheet(object workbook, int sheetIndex)
        {
            object sheet = null;
            try
            {
                sheet = GetSheet(workbook, sheetIndex);
                ReflectionHelper.CallMethod(sheet, "Delete");
            }
            finally
            {
                ReleaseComReference(ref sheet);
            }            
        }

        public static bool SetSheetName(object sheet, string sheetName)
        {
            try
            {
                if (sheetName.Length > SHEET_NAME_LENGTH)
                    sheetName = sheetName.Substring(0, SHEET_NAME_LENGTH) + "...";
                ReflectionHelper.SetProperty(sheet, "Name", sheetName);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Скопировать все листы открытых книг в первую книгу. Остальные книги закрыть.
        /// </summary>
        /// <param name="appObj">объект Application</param>
        [Obsolete("Рассмотрите возможность использования перегруженной версии MergeWorkbooks с параметром sameSheet")]
        public static void MergeWorkbooks(object appObj)
        {
            object workbooks = null;
            object firstWorkbook = null;
            object currentWorkbook = null;
            object firstWorkbookSheets = null;
            object firstSheet = null;
            try
            {
                workbooks = GetWorkbooks(appObj);
                int workbooksCount = GetWorkbooksCount(appObj);
                if (workbooksCount == 1)
                    return;

                firstWorkbook = ReflectionHelper.GetProperty(workbooks, "Item", 1);
                firstWorkbookSheets = ReflectionHelper.GetProperty(firstWorkbook, "Sheets");
                firstSheet = ReflectionHelper.GetProperty(firstWorkbookSheets, "Item", 1);
                for (int curIndex = workbooksCount; curIndex > 1; curIndex--)
                {
                    currentWorkbook = ReflectionHelper.GetProperty(workbooks, "Item", curIndex);

                    object firstSheetOfCurrentBook = null;
                    object cells = null;
                    object selection = null;
                    object newSheet = null;

                    try
                    {
                        // получаем первый лист в текущей книге
                        firstSheetOfCurrentBook = GetSheet(currentWorkbook, 1);
                        // активируем
                        ReflectionHelper.CallMethod(firstSheetOfCurrentBook, "Activate");
                        string sheetName = (string)ReflectionHelper.GetProperty(firstSheetOfCurrentBook, "Name");
                        cells = ReflectionHelper.GetProperty(firstSheetOfCurrentBook, "Cells");
                        // полностью выделяем его и копируем в буфер
                        ReflectionHelper.CallMethod(cells, "Select");
                        selection = GetSelection(appObj);
                        ReflectionHelper.CallMethod(selection, "Copy");

                        // добавляем новый лист в первую книгу и вставляем в него содержимое буфера
                        newSheet = ReflectionHelper.CallMethod(firstWorkbookSheets, "Add");
                        ReflectionHelper.CallMethod(newSheet, "Paste");
                        // очищаем буфер обмена
                        ReflectionHelper.SetProperty(appObj, "CutCopyMode", false);
                        // перемещаем лист в конец списка (создается он первым)
                        ReflectionHelper.CallMethod(newSheet, "Move", Type.Missing, firstSheet);
                        // снимаем выделение
                        ActivateFirstCell(newSheet);
                        // пытаемся переименовать
                        if (!SetSheetName(newSheet, sheetName))
                        {
                            // TODO что-то нужно делать при совпадении имен
                        }
                    }
                    finally
                    {
                        ReleaseComReference(ref newSheet);
                        ReleaseComReference(ref selection);
                        ReleaseComReference(ref cells);
                        ReleaseComReference(ref firstSheetOfCurrentBook);
                    }
                    // закрываем текущую книгу - она уже скопирована
                    ReflectionHelper.CallMethod(currentWorkbook, "Close", false);
                    ReleaseComReference(ref currentWorkbook);
                }
            }
            finally
            {
                ReleaseComReference(ref workbooks);
                ReleaseComReference(ref firstWorkbook);
                ReleaseComReference(ref currentWorkbook);
                ReleaseComReference(ref firstWorkbookSheets);
                ReleaseComReference(ref firstSheet);
            }
        }

        /// <summary>
        /// Скопировать все листы открытых книг в первую книгу. Остальные книги закрыть.
        /// </summary>
        /// <param name="appObj">объект Application</param>
        /// <param name="sameSheet">Использовать тот же лист, что и в первой книге.</param>
        public static void MergeWorkbooks(object appObj, bool sameSheet)
        {
            object workbooks = null;
            object firstWorkbook = null;
            object currentWorkbook = null;
            object firstWorkbookSheets = null;
            object firstSheet = null;
            try
            {
                workbooks = GetWorkbooks(appObj);
                int workbooksCount = GetWorkbooksCount(appObj);
                if (workbooksCount == 1)
                    return;

                firstWorkbook = ReflectionHelper.GetProperty(workbooks, "Item", 1);
                firstWorkbookSheets = ReflectionHelper.GetProperty(firstWorkbook, "Sheets");                
                firstSheet = ReflectionHelper.GetProperty(firstWorkbookSheets, "Item", 1);                
                for (int curIndex = workbooksCount; curIndex > 1; curIndex--)
                {
                    currentWorkbook = ReflectionHelper.GetProperty(workbooks, "Item", curIndex);

                    object firstSheetOfCurrentBook = null;
                    object cells = null;
                    object newSheet = null;
                    object destinationCell = null;
                    object lastSheet = null;

                    try
                    {
                        // получаем первый лист в текущей книге
                        firstSheetOfCurrentBook = GetSheet(currentWorkbook, 1);
                        // активируем
                        ReflectionHelper.CallMethod(firstSheetOfCurrentBook, "Activate");
                        string sheetName = (string)ReflectionHelper.GetProperty(firstSheetOfCurrentBook, "Name");

                        if (sameSheet)
                        {
                            destinationCell = GetFirstUnusedCell(firstSheet);
                        }
                        else
                        {
                            // определяем лист, который является последним на данный момент
                            int sheetsCount = (int) ReflectionHelper.GetProperty(firstWorkbookSheets, "Count");
                            lastSheet = ReflectionHelper.GetProperty(firstWorkbookSheets, "Item", sheetsCount);
                            // добавляем новый лист в конец (после текущего последнего листа)
                            newSheet = ReflectionHelper.CallMethod(firstWorkbookSheets, "Add", Type.Missing, lastSheet);

                            destinationCell = ReflectionHelper.GetProperty(newSheet, "Cells", 1, 1);

                            // пытаемся переименовать
                            if (!SetSheetName(newSheet, sheetName))
                            {
                                // TODO что-то нужно делать при совпадении имен
                            }
                        }

                        // берем используемый диапазон первого листа обрабатываемой книги и копируем в целевую ячейку
                        cells = ReflectionHelper.GetProperty(firstSheetOfCurrentBook, "UsedRange");
                        ReflectionHelper.CallMethod(cells, "Copy", destinationCell);

                        // очищаем буфер обмена
                        ReflectionHelper.SetProperty(appObj, "CutCopyMode", false);
                    }
                    finally
                    {
                        ReleaseComReference(ref newSheet);
                        ReleaseComReference(ref lastSheet);
                        ReleaseComReference(ref destinationCell);
                        ReleaseComReference(ref cells);
                        ReleaseComReference(ref firstSheetOfCurrentBook);
                    }
                    // закрываем текущую книгу - она уже скопирована
                    ReflectionHelper.CallMethod(currentWorkbook, "Close", false);
                    ReleaseComReference(ref currentWorkbook);
                }
            }
            finally
            {
                ReleaseComReference(ref workbooks);
                ReleaseComReference(ref firstWorkbook);
                ReleaseComReference(ref currentWorkbook);
                ReleaseComReference(ref firstWorkbookSheets);
                ReleaseComReference(ref firstSheet);
            }
        }

        #region Открытие Html отчетов

        private delegate void SheetProcessingDelegate(object appObj, object sheet);

        /// <summary>
        /// Открыть Html-отчет
        /// </summary>
        /// <param name="appObj">приложение Excel</param>
        /// <param name="fileCaption">название отчета (будет использоваено для заголовка листа)</param>
        /// <param name="fileName">имя файла</param>
        /// <param name="additionalSheetProcesssing">делегат дополнительной обработки листа</param>
        private void OpenHtmlReport(object appObj, string fileCaption, string fileName,
            SheetProcessingDelegate additionalSheetProcesssing)
        {
            object workbook = null;
            object firstSheet = null;
            try
            {
                // загружаем файл в новую книгу
                workbook = LoadFile(appObj, fileName, false);
                // закрываем все листы кроме первого
                CloseAllSheetsExcludeFirst(workbook);
                firstSheet = GetSheet(workbook, 1);
                // переименовываем первый лист
                SetSheetName(firstSheet, fileCaption);
                // если нужно - вызываем дополнительный обработчик
                if (additionalSheetProcesssing != null)
                    additionalSheetProcesssing(appObj, firstSheet);
            }
            finally
            {
                ReleaseComReference(ref firstSheet);
                ReleaseComReference(ref workbook);
            }
        }

        /// <summary>
        /// Сформировать полное имя для временного файла отчета
        /// </summary>
        /// <param name="masterName">обязательная часть названия файла</param>
        /// <returns>Полное имя для временного файла отчета</returns>
        private static string GetReportName(string masterName)
        {
            masterName = Path.GetFileNameWithoutExtension(masterName);
            return
                String.Format(
                    "{0}{1}_{2:dd.MM.yyyy_HH.mm.ss}{3}",
                    TEMP_FOLDER_RESTO, masterName, DateTime.Now,
                    OfficeFileExt.ofExcelDocument);
        }

        private static object PrepareEmptyWorkbook(object appObj)
        {
            object workbooks = null;
            try
            {
                workbooks = GetWorkbooks(appObj);
                object workbook = ReflectionHelper.CallMethod(workbooks, "Add");
                CloseAllSheetsExcludeFirst(workbook);
                return workbook;
            }
            finally
            {
                ReleaseComReference(ref workbooks);
            }
        }

        /// <summary>
        /// Открыть Html-отчеты с помощью Excel
        /// </summary>
        /// <param name="compositeReportName">название группы отчетов</param>
        /// <param name="reports">список отчетов (название отчета - данные отчета)</param>
        public static void OpenHtmlReports(string compositeReportName, Dictionary<string, string> reports)
        {
            // если Excel не инсталлирован - ничего не делаем
            if (!ExcelInstalled()) return;

            object excelObj = null;
            CultureInfo oldCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            ExcelHelper hlp = new ExcelHelper(false);
            object emptyWorkbook = null;
            try
            {
                // создаем объект приложения
                excelObj = hlp.GetOfficeObject();
                // отключаем все перерисовки, предупреждения и пользовательские обработчики
                SetObjectVisible(excelObj, false);
                SetScreenUpdating(excelObj, false);
                SetUserControl(excelObj, false);
                //SetObjectVisible(excelObj, true);
                hlp.SetDisplayAlert(excelObj, false);

                emptyWorkbook = PrepareEmptyWorkbook(excelObj);

                List<string> generatedFiles = new List<string>();
                // открываем каждый отчет в своей книге
                foreach (KeyValuePair<string, string> report in reports)
                {
                    string filePath = Path.GetTempFileName();
                    generatedFiles.Add(filePath);
                    File.WriteAllText(filePath, report.Value, Encoding.GetEncoding("Windows-1251"));
                    hlp.OpenHtmlReport(excelObj, report.Key, filePath, null);
                }
                // сливаем все отчеты в одну книгу
                MergeWorkbooks(excelObj);
                // удаляем фиктивный лист
                CloseFirstSheet(emptyWorkbook);
                // настраиваем ориентацию страниц для печати
                PerformAutoScale(excelObj);
                // активируем первый лист
                ActivateFirstSheet(excelObj);
                // переименовываем полноценный файл в соответствии с именем группы отчетов
                string repName = GetReportName(compositeReportName);
                hlp.SaveChanges(excelObj, null, repName);
                // удаляем временные файлы
                foreach (string generatedFile in generatedFiles)
                {
                    try
                    {
                        File.Delete(generatedFile);
                    }
                    catch { }
                }
                // показываем Excel
                hlp.SetDisplayAlert(excelObj, true);
                SetUserControl(excelObj, true);
                SetScreenUpdating(excelObj, true);
                SetObjectVisible(excelObj, true);
            }
            catch
            {
                hlp.CloseOfficeObj(ref excelObj);
            }
            finally
            {
                ReleaseComReference(ref emptyWorkbook);
                ReleaseComReference(ref excelObj);
                hlp.Dispose();
                Thread.CurrentThread.CurrentCulture = oldCulture;
            }
        }

        #endregion

        #region Вспомогательные объекты для работы с ориентацией страницы

        /// <summary>
        /// Ориентация страницы
        /// </summary>
        public enum XlPageOrientation
        {
            xlLandscape = 2,
            xlPortrait = 1
        }

        /// <summary>
        /// Размер бумаги
        /// </summary>
        public enum XlPaperSize
        {
            xlPaper10x14 = 0x10,
            xlPaper11x17 = 0x11,
            xlPaperA3 = 8,
            xlPaperA4 = 9,
            xlPaperA4Small = 10,
            xlPaperA5 = 11,
            xlPaperB4 = 12,
            xlPaperB5 = 13,
            xlPaperCsheet = 0x18,
            xlPaperDsheet = 0x19,
            xlPaperEnvelope10 = 20,
            xlPaperEnvelope11 = 0x15,
            xlPaperEnvelope12 = 0x16,
            xlPaperEnvelope14 = 0x17,
            xlPaperEnvelope9 = 0x13,
            xlPaperEnvelopeB4 = 0x21,
            xlPaperEnvelopeB5 = 0x22,
            xlPaperEnvelopeB6 = 0x23,
            xlPaperEnvelopeC3 = 0x1d,
            xlPaperEnvelopeC4 = 30,
            xlPaperEnvelopeC5 = 0x1c,
            xlPaperEnvelopeC6 = 0x1f,
            xlPaperEnvelopeC65 = 0x20,
            xlPaperEnvelopeDL = 0x1b,
            xlPaperEnvelopeItaly = 0x24,
            xlPaperEnvelopeMonarch = 0x25,
            xlPaperEnvelopePersonal = 0x26,
            xlPaperEsheet = 0x1a,
            xlPaperExecutive = 7,
            xlPaperFanfoldLegalGerman = 0x29,
            xlPaperFanfoldStdGerman = 40,
            xlPaperFanfoldUS = 0x27,
            xlPaperFolio = 14,
            xlPaperLedger = 4,
            xlPaperLegal = 5,
            xlPaperLetter = 1,
            xlPaperLetterSmall = 2,
            xlPaperNote = 0x12,
            xlPaperQuarto = 15,
            xlPaperStatement = 6,
            xlPaperTabloid = 3,
            xlPaperUser = 0x100
        }

        /// <summary>
        /// Вспомогательный класс для парсинга размеров страницы
        /// </summary>
        internal static class PageSizeHelper
        {
            // коэффициент перевода миллиметров в дюймы
            private const double MILLIMETER_TO_INCH_KOEFF = 0.0393700787;

            // маппинг "Размер бумаги из перечисления Excel" - "Размер в дюймах"
            private static readonly Dictionary<XlPaperSize, SizeF> papperSizeMapping =
                new Dictionary<XlPaperSize, SizeF>();

            static PageSizeHelper()
            {
                // заполняем мапинг размеров страниц

                // xlPaper10x14                10 in. x 14 in.
                // xlPaper11x17                11 in. x 17 in.
                // xlPaperA3                   A3 (297 mm x 420 mm)
                // xlPaperA4                   A4 (210 mm x 297 mm)
                // xlPaperA4Small              A4 Small (210 mm x 297 mm)
                // xlPaperA5                   A5 (148 mm x 210 mm)
                // xlPaperB4                   B4 (250 mm x 354 mm)
                // xlPaperB5                   A5 (148 mm x 210 mm)
                // xlPaperCsheet               C size sheet
                // xlPaperDsheet               D size sheet
                // xlPaperEnvelope10           Envelope #10 (4-1/8 in. x 9-1/2 in.)
                // xlPaperEnvelope11           Envelope #11 (4-1/2 in. x 10-3/8 in.)
                // xlPaperEnvelope12           Envelope #12 (4-1/2 in. x 11 in.)
                // xlPaperEnvelope14           Envelope #14 (5 in. x 11-1/2 in.)
                // xlPaperEnvelope9            Envelope #9 (3-7/8 in. x 8-7/8 in.)
                // xlPaperEnvelopeB4           Envelope B4 (250 mm x 353 mm)
                // xlPaperEnvelopeB5           Envelope B5 (176 mm x 250 mm)
                // xlPaperEnvelopeB6           Envelope B6 (176 mm x 125 mm)
                // xlPaperEnvelopeC3           Envelope C3 (324 mm x 458 mm)
                // xlPaperEnvelopeC4           Envelope C4 (229 mm x 324 mm)
                // xlPaperEnvelopeC5           Envelope C5 (162 mm x 229 mm)
                // xlPaperEnvelopeC6           Envelope C6 (114 mm x 162 mm)
                // xlPaperEnvelopeC65          Envelope C65 (114 mm x 229 mm)
                // xlPaperEnvelopeDL           Envelope DL (110 mm x 220 mm)
                // xlPaperEnvelopeItaly        Envelope (110 mm x 230 mm)
                // xlPaperEnvelopeMonarch      Envelope Monarch (3-7/8 in. x 7-1/2 in.)
                // xlPaperEnvelopePersonal     Envelope (3-5/8 in. x 6-1/2 in.)
                // xlPaperEsheet               E size sheet
                // xlPaperExecutive            Executive (7-1/2 in. x 10-1/2 in.)
                // xlPaperFanfoldLegalGerman   German Legal Fanfold (8-1/2 in. x 13 in.)
                // xlPaperFanfoldStdGerman     German Legal Fanfold (8-1/2 in. x 13 in.)
                // xlPaperFanfoldUS            U.S. Standard Fanfold (14-7/8 in. x 11 in.)
                // xlPaperFolio                Folio (8-1/2 in. x 13 in.)
                // xlPaperLedger               Ledger (17 in. x 11 in.)
                // xlPaperLegal                Legal (8-1/2 in. x 14 in.)
                // xlPaperLetter               Letter (8-1/2 in. x 11 in.)
                // xlPaperLetterSmall          Letter Small (8-1/2 in. x 11 in.)
                // xlPaperNote                 _Note (8-1/2 in. x 11 in.)
                // xlPaperQuarto               Quarto (215 mm x 275 mm)
                // xlPaperStatement            Statement (5-1/2 in. x 8-1/2 in.)
                // xlPaperTabloid              Tabloid (11 in. x 17 in.)
                // xlPaperUser                 User-defined           
                papperSizeMapping.Add(XlPaperSize.xlPaper10x14, new SizeF(10, 14));
                papperSizeMapping.Add(XlPaperSize.xlPaper11x17, new SizeF(11, 17));
                papperSizeMapping.Add(XlPaperSize.xlPaperA3, new SizeF((float)(297 * MILLIMETER_TO_INCH_KOEFF), (float)(420 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperA4, new SizeF((float)(210 * MILLIMETER_TO_INCH_KOEFF), (float)(297 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperA4Small, new SizeF((float)(210 * MILLIMETER_TO_INCH_KOEFF), (float)(297 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperA5, new SizeF((float)(148 * MILLIMETER_TO_INCH_KOEFF), (float)(210 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperB4, new SizeF((float)(250 * MILLIMETER_TO_INCH_KOEFF), (float)(354 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperB5, new SizeF((float)(148 * MILLIMETER_TO_INCH_KOEFF), (float)(210 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelope10, new SizeF((float)(4 - 1.0 / 8), (float)(9 - 1.0 / 2)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelope11, new SizeF((float)(4 - 1.0 / 2), (float)(10 - 3.0 / 8)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelope12, new SizeF((float)(4 - 1.0 / 2), 11));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelope14, new SizeF(5, (float)(11 - 1.0 / 2)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelope9, new SizeF((float)(3 - 7.0 / 8), (float)(8 - 7.0 / 8)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelopeB4, new SizeF((float)(250 * MILLIMETER_TO_INCH_KOEFF), (float)(353 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelopeB5, new SizeF((float)(176 * MILLIMETER_TO_INCH_KOEFF), (float)(250 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelopeB6, new SizeF((float)(176 * MILLIMETER_TO_INCH_KOEFF), (float)(125 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelopeC3, new SizeF((float)(324 * MILLIMETER_TO_INCH_KOEFF), (float)(458 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelopeC4, new SizeF((float)(229 * MILLIMETER_TO_INCH_KOEFF), (float)(324 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelopeC5, new SizeF((float)(162 * MILLIMETER_TO_INCH_KOEFF), (float)(229 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelopeC6, new SizeF((float)(114 * MILLIMETER_TO_INCH_KOEFF), (float)(162 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelopeC65, new SizeF((float)(114 * MILLIMETER_TO_INCH_KOEFF), (float)(229 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelopeDL, new SizeF((float)(110 * MILLIMETER_TO_INCH_KOEFF), (float)(220 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelopeItaly, new SizeF((float)(110 * MILLIMETER_TO_INCH_KOEFF), (float)(230 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelopeMonarch, new SizeF((float)(3 - 7.0 / 8), (float)(7 - 1.0 / 2)));
                papperSizeMapping.Add(XlPaperSize.xlPaperEnvelopePersonal, new SizeF((float)(3 - 5.0 / 8), (float)(6 - 1.0 / 2)));
                papperSizeMapping.Add(XlPaperSize.xlPaperExecutive, new SizeF((float)(7 - 1.0 / 2), (float)(10 - 1.0 / 2)));
                papperSizeMapping.Add(XlPaperSize.xlPaperFanfoldLegalGerman, new SizeF((float)(8 - 1.0 / 2), 13));
                papperSizeMapping.Add(XlPaperSize.xlPaperFanfoldStdGerman, new SizeF((float)(8 - 1.0 / 2), 13));
                papperSizeMapping.Add(XlPaperSize.xlPaperFanfoldUS, new SizeF((float)(14 - 7.0 / 8), 11));
                papperSizeMapping.Add(XlPaperSize.xlPaperFolio, new SizeF((float)(8 - 1.0 / 2), 13));
                papperSizeMapping.Add(XlPaperSize.xlPaperLedger, new SizeF(17, 11));
                papperSizeMapping.Add(XlPaperSize.xlPaperLegal, new SizeF((float)(8 - 1.0 / 2), 14));
                papperSizeMapping.Add(XlPaperSize.xlPaperLetter, new SizeF((float)(8 - 1.0 / 2), 11));
                papperSizeMapping.Add(XlPaperSize.xlPaperLetterSmall, new SizeF((float)(8 - 1.0 / 2), 11));
                papperSizeMapping.Add(XlPaperSize.xlPaperNote, new SizeF((float)(8 - 1.0 / 2), 11));
                papperSizeMapping.Add(XlPaperSize.xlPaperQuarto, new SizeF((float)(215 * MILLIMETER_TO_INCH_KOEFF), (float)(275 * MILLIMETER_TO_INCH_KOEFF)));
                papperSizeMapping.Add(XlPaperSize.xlPaperStatement, new SizeF((float)(5 - 1.0 / 2), (float)(8 - 1.0 / 2)));
                papperSizeMapping.Add(XlPaperSize.xlPaperTabloid, new SizeF(11, 17));
            }

            /// <summary>
            /// Преобразовать размер бумаги из перечисления Excel в дюймы
            /// </summary>
            /// <param name="val">Размер бумаги из перечисления Excel</param>
            /// <param name="size">Размер в миллиметрах</param>
            /// <returns>true - удалось получить размер бумаги  / false - не удалость получить размер бумаги 
            /// (значение XlPaperSize не содержится во внутреннем маппинге)</returns>
            internal static bool TryParsePaperSize(XlPaperSize val, out SizeF? size)
            {
                size = null;
                if (!papperSizeMapping.ContainsKey(val)) return false;
                size = papperSizeMapping[val];
                return true;
            }

        }

        #endregion

        /// <summary>
        /// Добавляет в книгу Excel макрос.
        /// </summary>
        /// <param name="workbook">Книга Excel для добавления макроса.</param>
        /// <param name="sCode">Код макроса.</param>
        public static void AddMacrosToWorkBook(object workbook, string sCode)
        {
            // Нижеследующий reflection-code должен выполнять следующие действия:
            //oModule = oBook.VBProject.VBComponents.Add(VBIDE.vbext_ComponentType.vbext_ct_StdModule);
            //oModule.CodeModule.AddFromString(sCode);

            const int vbext_ct_StdModule = 1;
            object vbProject = null;
            object vbComponents = null;
            object newModule = null;
            object codeModule = null;
            try
            {
                vbProject = ReflectionHelper.GetProperty(workbook, "VBProject");
                vbComponents = ReflectionHelper.GetProperty(vbProject, "VBComponents");
                newModule = ReflectionHelper.CallMethod(vbComponents, "Add", vbext_ct_StdModule);
                codeModule = ReflectionHelper.GetProperty(newModule, "CodeModule");
                ReflectionHelper.CallMethod(codeModule, "AddFromString", sCode);
            }
            finally
            {
                ReleaseComReference(ref vbProject);
                ReleaseComReference(ref vbComponents);
                ReleaseComReference(ref newModule);
                ReleaseComReference(ref codeModule);
            }
            
        }
    }

}
