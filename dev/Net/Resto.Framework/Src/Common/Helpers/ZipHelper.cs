using System.Globalization;
using System.IO;
using System.Text;
using Ionic.Zip;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Хэлпер для работы с zip-архивами
    /// </summary>
    public static class ZipHelper
    {
        // дефолтное расширение для файлов
        public const string ZipExtension = ".zip";

        #region Упаковка

        /// <summary>
        /// Запаковать папку в zip-архив
        /// </summary>
        /// <param name="zipFileName">Название целевого zip-файла</param>
        /// <param name="sourceDir">Папка для упаковки</param>
        public static void ZipDir(string zipFileName, string sourceDir)
        {
            using (var zipFile = new ZipFile(zipFileName))
            {
                zipFile.AddDirectory(sourceDir);
                zipFile.Save();
            }
        }

        /// <summary>
        /// Запаковать файл в zip-архив. Если архив уже существует, то файл добавляется в архив.
        /// </summary>
        /// <param name="zipFileName">Название целевого zip-файла</param>
        /// <param name="sourceFile">Файл для упаковки</param>
        public static void ZipFile(string zipFileName, string sourceFile)
        {
            var fileExists = File.Exists(zipFileName);
            using (var zipFile = fileExists ? Ionic.Zip.ZipFile.Read(zipFileName) : new ZipFile(zipFileName))
            {
                var separator = Path.DirectorySeparatorChar.ToString(CultureInfo.InvariantCulture);
                var directoryPathInArchive = fileExists
                                        ?  string.Format("{0}{1}{0}", separator, zipFile.Entries.Count + 1) 
                                        :  separator;
                zipFile.AddFile(sourceFile, directoryPathInArchive);
                zipFile.Save();
            }
        }

        /// <summary>
        /// Запаковать файл в существующий zip-архив.
        /// </summary>
        /// <param name="zipFileName">Название целевого zip-файла</param>
        /// <param name="sourceFile">Файл для упаковки</param>
        private static void ZipFileInExistingArchive(string zipFileName, string sourceFile)
        {
            using (var zipFile = Ionic.Zip.ZipFile.Read(zipFileName))
            {
                string newSourceFile = string.Format("{0}({1})", sourceFile, zipFile.Entries.Count + 1);
                File.Copy(sourceFile, newSourceFile);
                zipFile.AddFile(newSourceFile, Path.DirectorySeparatorChar.ToString());
                zipFile.Save();
                File.Delete(newSourceFile);
            }            
        }

        /// <summary>
        /// Запаковать файл в zip и вернуть содержимое в виде массива
        /// </summary>
        /// <param name="sourceFile">Файл для упаковки</param>
        /// <returns>Массив байт (содержимое zip-архива)</returns>
        public static byte[] ZipFileInMem(string sourceFile)
        {
            using (var zipFile = new ZipFile())
            {
                zipFile.AddFile(sourceFile, Path.DirectorySeparatorChar.ToString());
                var memoryStream = new MemoryStream();
                zipFile.Save(memoryStream);
                return memoryStream.GetBuffer();
            }
        }

        /// <summary>
        /// Запаковать папку в zip и вернуть содержимое в виде массива
        /// </summary>
        /// <param name="sourceDir">Папка для упаковки</param>
        /// <returns>Массив байт (содержимое zip-архива)</returns>
        public static byte[] ZipDirInMem(string sourceDir)
        {
            return ZipDirInMem(sourceDir, null);
        }

        /// <summary>
        /// Запаковать папку в zip и вернуть содержимое в виде массива
        /// </summary>
        /// <param name="sourceDir">Папка для упаковки</param>
        /// <param name="encoding">кодировка</param>
        /// <returns>Массив байт (содержимое zip-архива)</returns>
        public static byte[] ZipDirInMem(string sourceDir, [CanBeNull] Encoding encoding)
        {
            using (var zipFile = (encoding != null) ? new ZipFile(encoding) : new ZipFile())
            {
                zipFile.AddDirectory(sourceDir);

                var memoryStream = new MemoryStream();
                zipFile.Save(memoryStream);
                return memoryStream.GetBuffer();
            }
        }

        #endregion

        #region Распаковка

        /// <summary>
        /// Распаковать zip-архив
        /// </summary>
        /// <param name="zipFileName">путь к zip-архиву</param>
        /// <param name="path">папка для распаковки</param>
        public static void ExtractZipFile(string zipFileName, string path)
        {
            using (var zipFile = Ionic.Zip.ZipFile.Read(zipFileName))
            {
                zipFile.ExtractAll(path);
            }
        }

        /// <summary>
        /// Распаковать zip-архив
        /// </summary>
        /// <param name="zipData">данные zip-архива в виде массива</param>
        /// <param name="path">папка для распаковки</param>
        public static void ExtractZipFile(byte[] zipData, string path)
        {
            using (var zipFile = Ionic.Zip.ZipFile.Read(new MemoryStream(zipData)))
            {
                zipFile.ExtractAll(path);
            }
        }

        /// <summary>
        /// Распаковать zip-архив
        /// </summary>
        /// <param name="zipData">данные zip-архива в виде массива</param>
        /// <param name="path">папка для распаковки</param>
        /// <param name="encoding">кодировка</param>
        public static void ExtractZipFile(byte[] zipData, string path, Encoding encoding)
        {
            using (var zipFile = Ionic.Zip.ZipFile.Read(new MemoryStream(zipData),  new ReadOptions {Encoding = encoding}))
            {
                zipFile.ExtractAll(path);
            }
        }

        #endregion
    }
}