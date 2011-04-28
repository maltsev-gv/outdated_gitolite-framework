using System;
using System.IO;
using System.Collections;
using System.Runtime.InteropServices;
using System.Threading;
using System.Globalization;
using System.Windows.Forms;
using Resto.Framework.Common;
using System.Diagnostics;
using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common
{
    public static class OfficeFileExt
    {
        public const string ofExcelDocument = ".xls";
        public const string ofIExplorerDocument = ".html";
    }

    /// <summary>
    /// Базовый абстрактный класс для работы с объектами MS Office
    /// </summary>
    public abstract class OfficeHelper : DisposableObject
    {
        public const int MAX_FILE_NAME_LENGTH = 180;
        public static string TEMP_FOLDER_RESTO = Path.GetTempPath() + "Resto\\";

        protected static readonly object staticSyncObj = new object();

        // список proxy загруженных объектов, некоторые могут быть невалидны (закрыты пользователем)
        protected ArrayList objectsList = new ArrayList();

        /// <summary>
        /// Использовать ли для подключения существующий экземпляр Excel
        /// </summary>
        public bool ConnectToExistingObject { get; set; }

        /// <summary>
        /// Параметризованный конструктор
        /// </summary>
        /// <param name="connectToExistingObject">Использовать ли для подключения существующий экземпляр Excel</param>
        protected OfficeHelper(bool connectToExistingObject)
        {
            ConnectToExistingObject = connectToExistingObject;
        }

        /// <summary>
        /// Конструктор без параметров (будет использовано подключения к существующему объекту)
        /// </summary>
        protected OfficeHelper() : this(true)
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

        protected bool isConnected;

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
            return GetOfficeObject(GetProgID(), ConnectToExistingObject, out isConnected);
        }

        /// <summary>
        /// Освобождение COM-ссылки на объект MS Ofiice
        /// </summary>
        /// <param name="obj">объект MS Ofiice</param>
        public static void ReleaseComReference(ref object obj)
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

        /// <summary>
        /// Создать пустой документ
        /// </summary>
        /// <param name="appObj">Объект приложения</param>
        /// <param name="fileName">Путь у файлу</param>
        /// <returns></returns>
        public abstract object CreateEmptyDocument(object appObj, string fileName);


        /// <summary>
        /// Показать/скрыть объект MS Office
        /// </summary>
        /// <param name="obj">объект MS Office</param>
        /// <param name="visible">признак видимости</param>
        public static void SetObjectVisible(object obj, bool visible)
        {
            ReflectionHelper.SetProperty(obj, "Visible", visible);
        }

        /// <summary>
        /// Установить уровень оповещения пользователя о прдупреждениях
        /// </summary>
        /// <param name="obj">Объект приложения</param>
        /// <param name="displayAlert">true - показывать диалоги предупреждений / false - не показывать</param>
        public abstract void SetDisplayAlert(object obj, bool displayAlert);

        /// <summary>
        /// Запретить/разрешить обновление окна
        /// </summary>
        /// <param name="obj">объект MS Office</param>
        /// <param name="updating">значение</param>
        public static void SetScreenUpdating(object obj, bool updating)
        {
            ReflectionHelper.SetProperty(obj, "ScreenUpdating", updating);
        }

        /// <summary>
        /// Получить версию приложения
        /// </summary>
        /// <param name="obj">объект MS Office</param>
        /// <returns>значение</returns>
        public static string GetVersion(object obj)
        {
            return (string)ReflectionHelper.GetProperty(obj, "Version");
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


        /// <summary>
        /// Заменить все недопустимые символы в имени файла на подчеркивание
        /// </summary>
        /// <param name="dir">Каталог для сохранения</param>
        /// <param name="fileName">Исходное имя файла</param>
        /// <returns>Нормализованное имя файла</returns>
        public static string GetNormalizeFilePath(string dir, string fileName)
        {
            // fix #4158: Помимо стандартного набора символов, запрещенных для использования 
            // в именах файлов (Path.GetInvalidChars()), приложения Office, в частности Excel,
            // не понимают квадратные кавычки
            string result = dir + FileHelper.NormalizeFileName(fileName, '_', new[] {'[', ']'});
            // и файлы с названием длиной более 218 символов
            if (result.Length >= MAX_FILE_NAME_LENGTH)
            {
                string extension = Path.GetExtension(result);
                result = 
                    result.Substring(0, MAX_FILE_NAME_LENGTH - extension.Length) + 
                    extension;
            }
            return result;
        }

        /// <summary>
        /// Создает временную папку Resto в которой создаются *.xls, *.html файлы отчётов и другой информации.
        /// </summary>
        public static void CreateTempFolderResto()
        {
            if (!Directory.Exists(TEMP_FOLDER_RESTO))
            {
                Directory.CreateDirectory(TEMP_FOLDER_RESTO);
            }            
        }

        /// <summary>
        /// Открывает временную папку Resto.
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="message"></param>
        /// <param name="path"></param>
        public static void OpenTempFolderResto(IWin32Window parent, string message, string path)
        {
            message += Environment.NewLine;
            message += Resources.OfficeHelperNoAnyApplicationAssociatedWithThatFileType;
            message += Environment.NewLine;
            message += Resources.OfficeHelperOpenFolderWithSavedFile;            

            if (GuiUtil.ShowYesNoMessageBox(parent, message, Resources.OfficeHelperInformation) == DialogResult.Yes)
            {
                path = Path.GetDirectoryName(path);
                string windir = Environment.GetEnvironmentVariable("WINDIR");
                Process prc = new Process();
                prc.StartInfo.FileName = windir + @"\explorer.exe";
                prc.StartInfo.Arguments = path;
                prc.Start();
            }            
        }
    }

}
