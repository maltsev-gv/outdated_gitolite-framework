using System;
using System.Collections;
using System.IO;
using java.util;
using java.util.zip;
//using log4net;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Хэлпер для работы с ZIP-архивами
    /// </summary>
    public static class ZipHelper
    {
        #region Общие свойста и методы

        // размера буфера для чтения/записи данных. Меньше 10Кб чтобы не загружать Large Object Heap
        private const int BUFF_SIZE = 1024 * 8;

        // дефолтное расширение для файлов
        public const string DEFAULT_EXTENSION = ".zip";

        /// <summary>
        /// Получить название для временного файла
        /// </summary>
        /// <returns></returns>
        private static string GetTempFileName()
        {
            return Path.GetTempFileName();
        }

        /// <summary>
        /// Удалить временный файл
        /// </summary>
        /// <param name="tempFileName">Название временного файла</param>
        private static void ClearTempFile(string tempFileName)
        {
            try
            {
                if (File.Exists(tempFileName))
                    File.Delete(tempFileName);
            }
            catch 
            {
            }
        }
        #endregion

        #region Врапперы для Java-енумераторов
        internal delegate Enumeration EnumerationMethod();

        internal class EnumerationAdapter : IEnumerable
        {
            private class EnumerationWrapper : IEnumerator
            {
                private readonly EnumerationMethod m_Method;
                private Enumeration m_Wrapped;
                private object m_Current;

                public EnumerationWrapper(EnumerationMethod method)
                {
                    m_Method = method;
                }

                #region IEnumerator
                public object Current
                {
                    get { return m_Current; }
                }

                public void Reset()
                {
                    m_Wrapped = m_Method();
                    if (m_Wrapped == null)
                        throw new InvalidOperationException();
                }

                public bool MoveNext()
                {
                    if (m_Wrapped == null)
                        Reset();
                    bool Result = m_Wrapped.hasMoreElements();
                    if (Result)
                        m_Current = m_Wrapped.nextElement();
                    return Result;
                }
                #endregion
            }

            private readonly EnumerationMethod m_Method;

            public EnumerationAdapter(EnumerationMethod method)
            {
                if (method == null)
                    throw new ArgumentException();
                m_Method = method;
            }

            #region IEnumerable
            public IEnumerator GetEnumerator()
            {
                return new EnumerationWrapper(m_Method);
            }
            #endregion
        }
        #endregion

        #region Упаковка
        /// <summary>
        /// Создать и инициализировать экземпляр ZipOutputStream для записи архива
        /// </summary>
        /// <param name="zipFileName">название файла архива</param>
        /// <param name="packedObjectName">название объекта для упаковки</param>
        /// <returns>экземпляр ZipOutputStream</returns>
        private static ZipOutputStream GetOutputStream(string zipFileName, string packedObjectName)
        {
            ZipOutputStream outStream = new ZipOutputStream(new java.io.FileOutputStream(zipFileName));
            outStream.setLevel(Deflater.BEST_COMPRESSION);
            /*string comment = String.Format("Zipped '{0}' by {1} at {2}",
                packedObjectName, typeof(ZipHelper), DateTime.Now);
            outStream.setComment(comment);*/
            return outStream;
        }

        /// <summary>
        /// Проверить корректность целевого массива
        /// </summary>
        /// <param name="zipFileName">название Zip-файла</param>
        private static void CheckDestinationZip(string zipFileName)
        {
            // если файл есть - пытаемся удалить
            if (File.Exists(zipFileName))
            {
                try
                {
                    File.Delete(zipFileName);
                }
                catch
                {
                    throw new RestoException(String.Format("Can not delete file '{0}'", zipFileName));
                }
            }
        }

        /// <summary>
        /// Запаковать папку в ZIP-архив
        /// </summary>
        /// <param name="zipFileName">Название целевого zip-файла</param>
        /// <param name="sourceDir">Папка для упаковки</param>
        public static void ZipDir(String zipFileName, String sourceDir)
        {
            // проверяем корректность задания папки для упаковки
            if (!Directory.Exists(sourceDir))
                throw new RestoException(String.Format("Invalid directory '{0}'", sourceDir));

            // проверяем корректность задания результирующего zip-файла
            CheckDestinationZip(zipFileName);

            if (!sourceDir.EndsWith("\\"))
                sourceDir += "\\";

            // рекурсивно архивируем папку
            ZipOutputStream outStream = GetOutputStream(zipFileName, sourceDir);
            try
            {
                sbyte[] tmpBuff = new sbyte[BUFF_SIZE];
                AddDir(sourceDir.Length, sourceDir, outStream, tmpBuff);
            }
            finally
            {
                if (outStream != null)
                    outStream.close();
            }
        }

        /// <summary>
        /// Запаковать файл в ZIP-архив
        /// </summary>
        /// <param name="zipFileName">Название целевого zip-файла</param>
        /// <param name="sourceFile">Файл для упаковки</param>
        public static void ZipFile(String zipFileName, String sourceFile)
        {
            // проверяем корректность задания папки для упаковки           
            if (!File.Exists(sourceFile))
                throw new RestoException(String.Format("Invalid file '{0}'", sourceFile));

            // проверяем корректность задания результирующего zip-файла
            CheckDestinationZip(zipFileName);

            // архивируем файл
            ZipOutputStream outStream = GetOutputStream(zipFileName, sourceFile);
            try
            {
                sbyte[] tmpBuff = new sbyte[BUFF_SIZE];
                string fileDir = Path.GetDirectoryName(sourceFile);
                // если файл находится в корне диска - от его названия нужно отрезать один слэш
                int rootDirLength = fileDir.EndsWith("\\") ? fileDir.Length - 1 : fileDir.Length;
                AddFile(rootDirLength, sourceFile, outStream, tmpBuff);
            }
            finally
            {
                if (outStream != null)
                    outStream.close();
            }

        }

        /// <summary>
        /// Запаковать файл в ZIP и вернуть содержимое в виде массива
        /// </summary>
        /// <param name="sourceFile">Файл для упаковки</param>
        /// <returns>Массив байт (содержимое ZIP-архива)</returns>
        public static byte[] ZipFileInMem(string sourceFile)
        {
            return ZipInMem(sourceFile);
        }

        /// <summary>
        /// Запаковать папку в ZIP и вернуть содержимое в виде массива
        /// </summary>
        /// <param name="sourceDir">Папка для упаковки</param>
        /// <returns>Массив байт (содержимое ZIP-архива)</returns>
        public static byte[] ZipDirInMem(string sourceDir)
        {
            return ZipInMem(sourceDir);
        }

        /// <summary>
        /// Запаковать файл или папку в ZIP и вернуть содержимое в виде массива
        /// </summary>
        /// <param name="sourceObject">Путь к файлу или папке</param>
        /// <returns>Массив байт (содержимое ZIP-архива)</returns>
        private static byte[] ZipInMem(string sourceObject)
        {
            // получаем имя для временного файла
            string tempFileName = GetTempFileName();
            try
            {
                //  в зависимости от типа объекта архивируем его соответствующим способом
                // во временный файл
                if ((File.GetAttributes(sourceObject) &
                    FileAttributes.Directory) == FileAttributes.Directory)
                {
                    ZipDir(tempFileName, sourceObject);
                }
                else
                {
                    ZipFile(tempFileName, sourceObject);
                }
                // возвращаем содержимое временного файла
                return File.ReadAllBytes(tempFileName);
            }
            finally
            {
                // удаляем временный файл
                ClearTempFile(tempFileName);
            }
        }

        /// <summary>
        /// Добавить файл в архивирующий поток
        /// </summary>
        /// <param name="rootDirLength">Длина части имени файла (корня), которую не нужно помещать в архив</param>
        /// <param name="fileName">Имя файла</param>
        /// <param name="outStream">Архивирующий поток</param>
        /// <param name="buff">Временный буфер для чтения/записи</param>
        private static void AddFile(int rootDirLength, string fileName, ZipOutputStream outStream, sbyte[] buff)
        {
            // получаем поток для чтения из файла
            java.io.FileInputStream inStream = new java.io.FileInputStream(fileName);
            try
            {
                //LOG.Debug(" Adding: " + fileName);
                // получаем имя файла без корня
                fileName = fileName.Substring(rootDirLength);
                // создаем ZipEntry для файла
                ZipEntry entry = new ZipEntry(fileName);
                outStream.putNextEntry(entry);
                // читаем содержимое файла и помещаем в архивирующий поток
                int bytesRead;
                while ((bytesRead = inStream.read(buff)) > 0)
                {
                    outStream.write(buff, 0, bytesRead);
                }
                // закрываем ZipEntry
                outStream.closeEntry();
            }
            finally
            {
                // закрываем исхожный файл
                inStream.close();
            }
        }

        /// <summary>
        /// Добавить папку в архивирующий поток
        /// </summary>
        /// <param name="rootDirLength">Длина части имени файла (корня), которую не нужно помещать в архив</param>
        /// <param name="dir">Путь к папке</param>
        /// <param name="outStream">Архивирующий поток</param>
        /// <param name="buff">Временный буфер для чтения/записи</param>
        private static void AddDir(int rootDirLength, string dir, ZipOutputStream outStream, sbyte[] buff)
        {
            // получаем список всех файлов в папке и дочерних папках
            string[] files = Directory.GetFiles(dir, "*.*", SearchOption.AllDirectories);

            // добавляем каждый файл в архив
            foreach (string file in files)
            {
                AddFile(rootDirLength, file, outStream, buff);
            }
        }
        #endregion

        #region Распаковка
        /// <summary>
        /// Копирование данных их одного потока в другой
        /// </summary>
        /// <param name="from">Исходный поток</param>
        /// <param name="to">Результирующий поток</param>
        /// <param name="buffer">Временный буфер для чтения/записи</param>
        public static void CopyStream(java.io.InputStream from, java.io.OutputStream to, sbyte[] buffer)
        {
            int got;
            while ((got = from.read(buffer, 0, buffer.Length)) > 0)
            {
                to.write(buffer, 0, got);
            }
        }

        /// <summary>
        /// Распаковать элемент ZIP-архива
        /// </summary>
        /// <param name="file">ZIP-архив</param>
        /// <param name="entry">элемент ZIP-архива</param>
        /// <param name="rootPath">Папка, в которую производится распаковка</param>
        /// <param name="buff">Временный буфер для чтения/записи</param>
        private static void ExtractZipEntry(ZipFile file, ZipEntry entry, string rootPath, sbyte[] buff)
        {
            // если элемент массива является папкой - ничего не делаем
            // (папки создаются при распаковке их элементов)
            if (entry.isDirectory())
                return;

            // получаем поток распаковки элемента архива
            java.io.InputStream inputStream = file.getInputStream(entry);
            try
            {
                // получаем оригинальное имя файла
                string fname = Path.GetFileName(entry.getName());
                // формируем абсолютный путь к папке, содержащей файл (относительно папки для распаковки)
                string dname = Path.GetDirectoryName(entry.getName());
                string newpath;
                if (String.IsNullOrEmpty(dname) || (dname == "\\"))
                {
                    newpath = rootPath;
                }
                else
                {
                    newpath = Path.Combine(rootPath, dname);    
                }
                
                // создаем папку
                Directory.CreateDirectory(newpath);
                // форимруем абсолютный путь для извлекаемого файла
                string extractedFileName = Path.Combine(newpath, fname);
                // распаковываем файл
                java.io.FileOutputStream destStream = new java.io.FileOutputStream(extractedFileName);
                try
                {
                    CopyStream(inputStream, destStream, buff);
                }
                finally
                {
                    destStream.close();
                }
            }
            finally
            {
                inputStream.close();
            }
        }

        /// <summary>
        /// Распаковать ZIP-архив
        /// </summary>
        /// <param name="zipFileName">путь к zip-архиву</param>
        /// <param name="path">папка для распаковки</param>
        public static void ExtractZipFile(string zipFileName, string path)
        {
            // проверяем корректность задания zip-архива
            if (!File.Exists(zipFileName))
            {
                throw new RestoException(String.Format("Invalid ZIP file name '{0}'", zipFileName));
            }

            ZipFile file = null;
            try
            {
                // создаем объект для манипуляции с архивом
                file = new ZipFile(zipFileName);

                sbyte[] tmpBuff = new sbyte[BUFF_SIZE];
                // извлекаем все элементы архива в папку для распаковки
                foreach (ZipEntry entry in new EnumerationAdapter(file.entries))
                {
                    ExtractZipEntry(file, entry, path, tmpBuff);
                }
            }
            finally
            {
                if (file != null)
                    file.close();
            }
        }

        /// <summary>
        /// Распаковать ZIP-архив
        /// </summary>
        /// <param name="zipData">данные ZIP-архива в виде массива</param>
        /// <param name="path">папка для распаковки</param>
        public static void ExtractZipFile(byte[] zipData, string path)
        {
            // получаем имя временного файла
            string tempFileName = GetTempFileName();
            try
            {
                // записываем данные ZIP-архива во временный файл
                using (FileStream outputStream = File.OpenWrite(tempFileName))
                {
                    outputStream.Write(zipData, 0, zipData.Length);
                }
                // распаковываем временный файл
                ExtractZipFile(tempFileName, path);
            }
            finally
            {
                // удаляем временный файл
                ClearTempFile(tempFileName);
            }
        }
        #endregion
    }
}