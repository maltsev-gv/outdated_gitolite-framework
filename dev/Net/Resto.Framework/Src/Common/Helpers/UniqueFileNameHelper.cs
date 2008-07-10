using System;
using System.IO;
using System.IO.IsolatedStorage;
using System.Reflection;
using System.Text;
using log4net;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Вспомогательный класс для работы с уникальными именами объектов
    /// </summary>
    public static class UniqueFileNameHelper
    {
        #region Delegates

        private delegate string ToBase32StringSuitableForDirNameDelegate(byte[] buff);

        #endregion

        #region Consts

        // Разделитель частей имени файла
        private const string PARTS_SEPARATOR = "_";
        // Формат даты, которая будет включена в имя файла
        private const string DATE_FORMAT_STRING = "yyyyMMddHHmmss";
        // максимальное значение для случайной части имени
        private const int SALT_LENGTH = 8;

        #endregion

        #region Fields / Properties

        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(UniqueFileNameHelper));
        /// <summary>
        /// Экземпляр логгера
        /// </summary>
        private static ILog LOG
        {
            get { return logWrapper.Log; }
        }

        private static ToBase32StringSuitableForDirNameDelegate toBase32StringSuitableForDirName;

        #endregion

        #region Constructors

        static UniqueFileNameHelper()
        {
            MethodInfo mi = typeof(IsolatedStorage).GetMethod(
                "ToBase32StringSuitableForDirName",
                BindingFlags.Static | BindingFlags.NonPublic);
            toBase32StringSuitableForDirName = 
                (ToBase32StringSuitableForDirNameDelegate) Delegate.CreateDelegate(
                    typeof(ToBase32StringSuitableForDirNameDelegate), mi);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Проверить имя файла на допустимость
        /// </summary>
        /// <param name="fileName">имя файла</param>
        private static void CheckFileName(string fileName)
        {
            if (String.IsNullOrEmpty(fileName))
            {
                throw new RestoException("Source file name must be defined.");
            }           
        }

        /// <summary>
        /// Проверить тип-владелец данных на допустимость
        /// </summary>
        /// <param name="ownerType"></param>
        private static void CheckOwnerType(Type ownerType)
        {
            if (ownerType == null)
            {
                throw new RestoException("Owner type must be defined.");
            }
        }

        /// <summary>
        /// Получить уникальную часть имени файла
        /// </summary>
        /// <returns></returns>
        private static string GetSaltPart()
        {
            byte[] data = new byte[SALT_LENGTH];
            new System.Security.Cryptography.RNGCryptoServiceProvider().GetBytes(data);
            return toBase32StringSuitableForDirName(data);
            //return new Random(Environment.TickCount).Next(MAX_SALT_PATH).ToString();
        }

        /// <summary>
        /// Получить уникальное имя файла или маску для поиска объекта 
        /// </summary>
        /// <param name="sourceFileName">Исходное имя (заготовка)</param>
        /// <param name="ownerType">Тип-владелец данных</param>
        /// <param name="isSearchMask">true - создать маску для поиска (без даты) / false - создать полное имя</param>
        /// <param name="useSalt">включать ли в имя случайную часть</param>
        /// <returns>Имя файла / маска для поиска</returns>
        private static string GetUniqueFileName(
            string sourceFileName, Type ownerType, bool isSearchMask, bool useSalt)
        {
            // проверяем корректность исходных данных
            CheckFileName(sourceFileName);
            CheckOwnerType(ownerType);
            // получаем из заготовки основную часть имени (без расширения)
            string mainPart = Path.GetFileNameWithoutExtension(sourceFileName);
            // получаем часть для хэша владельца данных
            string ownerHashPart = Math.Abs(ownerType.Name.GetHashCode()).ToString();
            // получаем расширение (из заготовки)
            string extension = Path.GetExtension(sourceFileName);
            // если генерируется маска - данных уже достаточно, создаем и возвращаем маску
            if (isSearchMask)
            {
                return String.Concat(
                    mainPart, PARTS_SEPARATOR,
                    ownerHashPart, PARTS_SEPARATOR,
                    "*", extension);
            }
            // получаем часть для даты/времени
            string dateTimePart = DateTime.Now.ToUniversalTime().ToString(DATE_FORMAT_STRING);
            // формируем и возвращаем полное уникальное имя файла
            StringBuilder sb = new StringBuilder(50);
            sb.Append(mainPart);
            sb.Append(PARTS_SEPARATOR);
            sb.Append(ownerHashPart);
            sb.Append(PARTS_SEPARATOR);
            sb.Append(dateTimePart);
            if (useSalt)
            {
                sb.Append(PARTS_SEPARATOR);
                sb.Append(GetSaltPart());
            }
            sb.Append(extension);
            return sb.ToString();
        }

        /// <summary>
        /// Получить уникальное имя файла для объекта ([MainPart]_[OwnerTypeHash]_[Date].[extension])
        /// </summary>
        /// <param name="sourceFileName">Исходное имя (заготовка)</param>
        /// <param name="ownerType">Тип-владелец данных</param>
        /// <returns>Имя файла</returns>
        public static string GetUniqueFileName(string sourceFileName, Type ownerType)
        {
            return GetUniqueFileName(sourceFileName, ownerType, false, false);
        }

        /// <summary>
        /// Получить уникальное имя файла для объекта ([MainPart]_[OwnerTypeHash]_[Date]_[Salt].[extension])
        /// </summary>
        /// <param name="sourceFileName">Исходное имя (заготовка)</param>
        /// <param name="ownerType">Тип-владелец данных</param>
        /// <param name="useSalt">включать ли в имя случайную часть</param>
        /// <returns>Имя файла</returns>
        public static string GetUniqueFileName(string sourceFileName, Type ownerType, bool useSalt)
        {
            return GetUniqueFileName(sourceFileName, ownerType, false, useSalt);
        }

        /// <summary>
        /// Получить уникальное имя файла или маску для поиска объекта 
        /// 
        /// ([MainPart]_[OwnerTypeHash]_*.[Extension])
        /// </summary>
        /// <param name="sourceFileName">Исходное имя (заготовка)</param>
        /// <param name="ownerType">Тип-владелец данных</param>
        /// <returns>Маска для поиска</returns>
        public static string GetSearchMask(string sourceFileName, Type ownerType)
        {
            return GetUniqueFileName(sourceFileName, ownerType, true, false);
        }

        /// <summary>
        /// Получить основные составные части из имени файла
        /// </summary>
        /// <param name="uniqueFileName">Имя файла</param>
        /// <param name="ownerTypeHash">Хэш названия типа владельца данных</param>
        /// <param name="creationDate">Дата создания файла (локальное время)</param>
        /// <param name="useSalt">Включена ли в имя случайная часть</param>
        /// <returns>true - имя файла удалось обработать / false - не удалось</returns>
        public static bool ParseUniqueFileName(string uniqueFileName, out int ownerTypeHash, 
            out DateTime creationDate, bool useSalt)
        {
            // проверяем корректность имени
            CheckFileName(uniqueFileName);
            // инициализируем out параметры
            ownerTypeHash = 0;
            creationDate = DateTime.MinValue;
            string fileName = Path.GetFileNameWithoutExtension(uniqueFileName);
            // разбиваем имя на составные части
            string[] fileNameParts = fileName.Split(
                new[] {PARTS_SEPARATOR}, StringSplitOptions.RemoveEmptyEntries);
            int partsCount = fileNameParts.Length;
            // определяем индексы интересующих нас частей
            int minPartsCount = useSalt ? 4 : 3;
            int datePartInd = useSalt ? partsCount - 2 : partsCount - 1;
            int ownerTypeHashInd = useSalt ? partsCount - 3 : partsCount - 2;
            // проверяем минимально допустиоме количество частей
            if (partsCount < minPartsCount)
            {
                LOG.WarnFormat("Can not parse file name '{0}'. Invalid parts count: {1}",
                               uniqueFileName, fileNameParts.Length);
                return false;
            }
            try
            {
                // пытаемся выделить значения частей
                creationDate = DateTime.ParseExact(fileNameParts[datePartInd], DATE_FORMAT_STRING, null).ToLocalTime();
                ownerTypeHash = Int32.Parse(fileNameParts[ownerTypeHashInd]);
                return true;
            }
            catch (Exception e)
            {
                // ошибки пишем в лог
                LOG.WarnFormat("Can not parse file name '{0}': {1}", uniqueFileName, e.Message);
                return false;
            }
        }

        #endregion
    }
}