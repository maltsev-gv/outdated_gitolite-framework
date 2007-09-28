using System;
using System.IO;
using System.Reflection;
using System.Collections;
using System.Runtime.InteropServices;
using System.Threading;
using System.Globalization;

using Resto.Framework.Common;

/// <summary>
/// Вспомогательные классы для работы с объектами MS Office
/// Для обеспечения независимости от версии MS Office используется позднее связывание
/// </summary>
namespace Resto.Framework.UI.Common
{
    public struct OfficeFileExt
    {
        public const string ofExcelDocument = ".xls";
    }

    /// <summary>
    /// Базовый абстрактный класс для работы с объектами MS Office
    /// </summary>
    public abstract class OfficeHelper : DisposableObject
    {
        protected static readonly object staticSyncObj = new object();

        // список proxy загруженных объектов, некоторые могут быть невалидны (закрыты пользователем)
        protected ArrayList objectsList = new ArrayList();

        private bool connectToExistingObject = false;
        /// <summary>
        /// Использовать ли для подключения существующий экземпляр Excel
        /// </summary>
        public bool ConnectToExistingObject
        {
            get { return connectToExistingObject; }
            set { connectToExistingObject = value; }
        }

        /// <summary>
        /// Параметризованный конструктор
        /// </summary>
        /// <param name="connectToExistingObject">Использовать ли для подключения существующий экземпляр Excel</param>
        public OfficeHelper(bool connectToExistingObject)
        {
            this.connectToExistingObject = connectToExistingObject;
        }

        /// <summary>
        /// Конструктор буз параметров (будет использовано подключения к существующему объекту)
        /// </summary>
        public OfficeHelper() : this(true)
        {
        }

        /// <summary>
        /// Очистка ресурсов
        /// </summary>
        protected override void InternalDispose()
        {
            // если список созданных объектов пуст - ничего не делаем
            if (objectsList.Count == 0)
            {
                return;
            }
            // пытаемся закрыть объекты
            foreach (object officeObj in objectsList)
            {
                object tmpObj = officeObj;
                CloseOfficeObj(ref tmpObj);
            }
            // очищаем список
            objectsList.Clear();
            // Вызываем сборщик мусора для немедленной очистки памяти
            GC.Collect();
        }

        /// <summary>
        /// Инсталлировано ли приложение
        /// </summary>
        /// <returns>true - инсталлировано, false - нет</returns>
        public bool Installed()
        {
            return RegistryHelper.CheckLibByProgID(GetProgID(), false);
        }

        /// <summary>
        /// Текущий Locale ID - требуется некоторым функциям в качестве параметра
        /// </summary>
        public static int CurrentLCID
        {
            get { return CultureInfo.CurrentCulture.LCID; }
        }

        /// <summary>
        /// Абстрактный метод получения ProgID объекта MS Office. Используется для
        /// создания объектов. Должен быть реализован в потомках.
        /// </summary>
        /// <returns>ProgID объекта MS Office, например для Excel это будет "Excel.Application"</returns>
        protected abstract string GetProgID();

        /// <summary>
        /// Абстрактный метод получения расширения файлов для объекта MS Office.
        /// Используется для проверки корректности передаваемых в параметрах имен файлов.
        /// Должен быть реализован в потомках.
        /// </summary>
        /// <returns>Расширение файла, например для Excel это будет ".xls"</returns>
        public abstract string GetFileExt();

        /// <summary>
        /// Метод открытия документа MS Office
        /// </summary>
        /// <param name="fileName">Имя файла с документом</param>
        /// <param name="openReadOnly">признак "открыть только для чтения"</param>
        /// <param name="show">показать объект MS Office после открытия</param>
        /// <returns>указатель на объект MS Office</returns>
        public object OpenFile(string fileName, bool openReadOnly, bool show)
        {
            // проверяем корректность файла
            CheckFile(fileName);
            // загружаем Excel
            object appObj = GetOfficeObject();

            CultureInfo oldCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");

            // загружаем файл           
            LoadFile(appObj, fileName, openReadOnly);

            Thread.CurrentThread.CurrentCulture = oldCulture;

            // показываем Excel если необходимо
            if (show)
                SetObjectVisible(appObj, true);
            // возвращаем указатель на объект для дальнейшей работы
            return appObj;
        }

        public abstract object LoadFile(object appObj, string fileName, bool openReadOnly);

        protected bool isConnected = false;

        /// <summary>
        /// Создать объект MS Office по заданному ProgID
        /// </summary>
        /// <param name="progID">ProgID</param>
        /// <param name="connectToExisting">Использовать ли подключения к существующему объекту</param>
        /// <returns>объект MS Office</returns>
        public static object GetOfficeObject(string progID, bool connectToExisting)
        {
            bool isConnected;
            return GetOfficeObject(progID, connectToExisting, out isConnected);
        }

        /// <summary>
        /// Создать объект MS Office
        /// </summary>
        /// <param name="progID">Prog ID объекта</param>
        /// <param name="connectToExisting">Подключиться к существующему экземпляру или создать новый</param>
        /// <param name="isConnected">Было ли выполнено подключения к сущесвующему экземпляру</param>
        /// <returns>объект MS Office</returns>
        private static object GetOfficeObject(string progID, bool connectToExisting, out bool isConnected)
        {
            lock (staticSyncObj)
            {
                object obj = null;
                // если нужно подключится к существующему объекту - ищем его в Running Objects Table (ROT)
                isConnected = false;
                if (connectToExisting)
                {
                    try
                    {
                        obj = Marshal.GetActiveObject(progID);
                    }
                    catch
                    {
                        // нет запущенных объектов
                    }
                    if (obj != null)
                    {
                        isConnected = true;
                        return obj;
                    }
                }
                // если не получилось - создаем новый экземпляр
                // получаем тип объекта
                Type objectType = Type.GetTypeFromProgID(progID);

                // если не удалось - генерируем исключение об ошибке
                if (objectType == null)
                    throw new RestoException(String.Format("Error on '{0}' type creation", progID));
                // создаем объект MS Office
                obj = Activator.CreateInstance(objectType);
                // возвращаем указатель для дальнейшей работы
                return obj;
            }
        }

        /// <summary>
        /// Создание объекта MS Office
        /// </summary>
        /// <returns></returns>
        public virtual object GetOfficeObject()
        {
            return GetOfficeObject(GetProgID(), connectToExistingObject, out isConnected);
        }

        /// <summary>
        /// Освобождение COM-ссылки на объект MS Ofiice
        /// </summary>
        /// <param name="obj">объект MS Ofiice</param>
        public static void ReleaseComReference(ref object obj)
        {
            lock (staticSyncObj)
            {
                try
                {
                    // пытаемся уничтожить COM-объект
                    if ((obj != null) && (Marshal.IsComObject(obj)))
                        Marshal.ReleaseComObject(obj);
                }
                finally
                {
                    obj = null;
                }
            }
        }

        /// <summary>
        /// Закрыть объект MS Office. Уничтожает proxy com-объекта, специфические процедуры
        /// закрытия (как правило Quit c разными наборами параметров должны вызываться в потомках)
        /// </summary>
        /// <param name="obj">Указатель на объект MS Office</param>
        public virtual void CloseOfficeObj(ref object obj)
        {
            // если указатель невалиден - выходим
            if (obj == null)
                return;
            // определяем индекс объекта 
            int index = objectsList.IndexOf(obj);
            if (index != -1)
                // обнуляем указатель во внутреннем списке
                objectsList[index] = null;
            ReleaseComReference(ref obj);
        }

        /// <summary>
        /// Создать пустой документ MS Office и сохранить его по указанному адресу
        /// </summary>
        /// <param name="fileName">Имя файла</param>
        public object CreateEmptyDocument(string fileName)
        {
            object obj = GetOfficeObject();
            CreateEmptyDocument(obj, fileName);
            return obj;
        }

        public abstract object CreateEmptyDocument(object appObj, string fileName);


        /// <summary>
        /// Показать/скрыть объект MS Office
        /// </summary>
        /// <param name="obj">объект MS Office</param>
        /// <param name="visible">признак видимости</param>
        public static void SetObjectVisible(object obj, bool visible)
        {
            lock (staticSyncObj)
            {
                ReflectionHelper.SetProperty(obj, "Visible", visible);
            }
        }

        public abstract void SetDisplayAlert(object obj, bool displayAlert);

        /// <summary>
        /// Запретить/разрешить обновление окна
        /// </summary>
        /// <param name="obj">объект MS Office</param>
        /// <param name="updating">значение</param>
        public static void SetScreenUpdating(object obj, bool updating)
        {
            lock (staticSyncObj)
            {
                ReflectionHelper.SetProperty(obj, "ScreenUpdating", updating);
            }
        }

        /// <summary>
        /// Проверка расширения файла. Используется для проверки корректности параметров методов
        /// </summary>
        /// <param name="fileName">имя фалйа</param>
        /// <returns>true/false в зависимости от принадлежности расширения</returns>
        private bool CheckFileExt(string fileName)
        {
            string fileExt = Path.GetExtension(fileName).ToUpper();
            return string.Compare(fileExt, GetFileExt().ToUpper(), StringComparison.Ordinal) == 0;
        }

        /// <summary>
        /// Проверка имени файла на существование и принадлежность к объекту данного типа (по расширению).
        /// Используется для проверки параметров функций
        /// </summary>
        /// <param name="fileName">имя файла</param>
        protected void CheckFile(string fileName)
        {
            if (String.IsNullOrEmpty(fileName))
                throw new Exception("Invaild fileName argument");
            if (!CheckFileExt(fileName))
                throw new IOException("File '" + fileName + "' has invalid extension");
            if (!File.Exists(fileName))
                throw new IOException("File '" + fileName + "' not found");
        }

        /// <summary>
        /// Может ли файл быть обработан хэлпером
        /// </summary>
        /// <param name="fileName">имя файла</param>
        /// <returns>true/false</returns>
        public bool IsApplicableFile(string fileName)
        {
            try
            {
                CheckFile(fileName);
                return true;
            }
            catch 
            {
                return false;
            }
        }

        /// <summary>
        /// Сохранить изменения
        /// </summary>
        /// <param name="appObj">Объект Office</param>
        /// <param name="docObj">документ</param>
        /// <param name="fileName">имя файла</param>
        public abstract void SaveChanges(object appObj, object docObj, string fileName);

    }

    /// <summary>
    /// Класс для работы с MS Excel
    /// </summary>
    public class ExcelHelper : OfficeHelper
    {
        private static bool excelInstalled;
        private static bool excelInstalledChecked;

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

        public ExcelHelper()
        {
        }

        public ExcelHelper(bool connectToExistingObject) : base(connectToExistingObject)
        {
        }

        /// <summary>
        /// ProgID Excel
        /// </summary>
        /// <returns>ProgID</returns>
        protected override string GetProgID()
        {
            return "Excel.Application";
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
            catch { };
            base.CloseOfficeObj(ref obj);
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
            lock (staticSyncObj)
            {
                ReflectionHelper.SetProperty(appObj, "UserControl", userControl);
            }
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
            lock (staticSyncObj)
            {
                return ReflectionHelper.GetProperty(applicationObject, "Workbooks");
            }
        }
   
        /// <summary>
        /// Загрузить документ
        /// </summary>
        /// <param name="appObj">объект Excel</param>
        /// <param name="fileName">имя файла документа</param>
        /// <param name="openReadOnly">открыть только для чтения</param>
        public override object LoadFile(object appObj, string fileName, bool openReadOnly)
        {
            try
            {
                // получаем коллекцию Workbooks
                object workbooksObj = GetWorkbooks(appObj);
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
        }

        /// <summary>
        /// Сохранить файл
        /// </summary>
        /// <param name="workbook">Книга Excel</param>
        /// <param name="fileName">Имя файла</param>
        private static void InternalSaveChanges(object workbook, string fileName)
        {
            lock (staticSyncObj)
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
                    throw new Exception(String.Format("Can not save changes in file {0}", fileName), e);
                }
            }
        }

        /// <summary>
        /// Получить первую книгу
        /// </summary>
        /// <param name="excelObj">объект Application</param>
        /// <returns>первая книга</returns>
        private static object GetFirstWorkbook(object excelObj)
        {
            lock (staticSyncObj)
            {
                object workbooks = null;
                try
                {
                    workbooks = GetWorkbooks(excelObj);
                    return ReflectionHelper.GetProperty(workbooks, "Item", 1);
                }
                finally
                {
                    ReleaseComReference(ref workbooks);
                }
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
            if (document == null)
                document = GetFirstWorkbook(appObj);
            SetDisplayAlert(appObj, false);
            InternalSaveChanges(document, fileName);
            SetDisplayAlert(appObj, true);
            if (document != null)
                Marshal.ReleaseComObject(document);
        }

        /// <summary>
        /// Закрыть коллекцию книг
        /// </summary>
        /// <param name="excelObj">объект Excel</param>
        public static void CloseWorkBooks(object excelObj)
        {
            lock (staticSyncObj)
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
        }

        /// <summary>
        /// Создать пустой документ
        /// </summary>
        /// <param name="excelObject">объект Application</param>
        /// <param name="fileName">имя файла</param>
        /// <returns>новый документ (workbook)</returns>
        public override object CreateEmptyDocument(object excelObject, string fileName)
        {
            lock (staticSyncObj)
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
        }

        /// <summary>
        /// Применить к столбцам листа автоматическое выравнивание
        /// </summary>
        /// <param name="appObj">объект Application</param>
        /// <param name="sheet">лист</param>
        /// <param name="firstColumn">первая колонка</param>
        /// <param name="columnsCount">соличество колонок</param>
        public static void AutofitColumns(object appObj, object sheet, int firstColumn, int columnsCount)
        {
            lock (staticSyncObj)
            {
                object range = null;
                object column1 = null;
                object column2 = null;
                object selection = null;
                object columns = null;
                try
                {
                    column1 = ReflectionHelper.GetProperty(sheet, "Columns", firstColumn);
                    column2 = ReflectionHelper.GetProperty(sheet, "Columns", firstColumn + columnsCount - 1);
                    range = ReflectionHelper.GetProperty(sheet, "Range", column1, column2);
                    ReflectionHelper.CallMethod(range, "Select");
                    selection = ReflectionHelper.GetProperty(appObj, "Selection");
                    columns = ReflectionHelper.GetProperty(selection, "Columns");
                    ReflectionHelper.CallMethod(columns, "AutoFit");
                }
                finally
                {
                    ReleaseComReference(ref column1);
                    ReleaseComReference(ref column2);
                    ReleaseComReference(ref columns);
                    ReleaseComReference(ref selection);
                    ReleaseComReference(ref range);
                }
            }
        }

        /// <summary>
        /// Устнановить маску для ячеек колонки (работает непправильно если в листе присутствуют объединенные ячейки)
        /// </summary>
        /// <param name="sheet">лист</param>
        /// <param name="columnIndex">индекс колонки</param>
        /// <param name="mask">маска</param>
        public static void SetColumnMask(object sheet, int columnIndex, string mask)
        {
            lock (staticSyncObj)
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
        }

        /// <summary>
        /// Получить количество строк на листе
        /// </summary>
        /// <param name="sheet">лист</param>
        /// <returns>количество строк</returns>
        public static int GetSheetRowsCount(object sheet)
        {
            lock (staticSyncObj)
            {
                object range = null;
                object rows = null;
                try
                {
                    range = ReflectionHelper.GetProperty(sheet, "UsedRange");
                    rows = ReflectionHelper.GetProperty(range, "Rows");
                    int rowsCount = (int) ReflectionHelper.GetProperty(rows, "Count");
                    return rowsCount;
                }
                finally
                {
                    ReleaseComReference(ref rows);
                    ReleaseComReference(ref range);
                }
            }
        }

        /// <summary>
        /// Активировать первую ячейку на листе
        /// </summary>
        /// <param name="sheet">лист</param>
        public static void ActivateFirstCell(object sheet)
        {
            lock (staticSyncObj)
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
        }
    }

}
