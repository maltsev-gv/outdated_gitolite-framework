using System;

namespace Resto.Framework.Common.DataAccess.BDE
{
    /// <summary>
    /// База данных BDE.
    /// </summary>
    /// <exception cref="DbiException">
    /// Если произошла ошибка при вызове функций BDE.
    /// </exception>
    /// <exception cref="DllNotFoundException">
    /// Если библиотека BDE не установлена или в систме не указан
    /// путь до <c>isapi32.dll</c>.
    /// </exception>
    public class DbiDatabase : IDisposable
    {
        private bool disposed = false;
        private Dbi.Db db;

        /// <summary>
        /// Конструктор базы данных.
        /// <seealso cref="Dbi.OpenDatabase"/>
        /// </summary>
        /// <param name="eOpenMode">Режим открытия</param>
        /// <param name="eShareMode">Режим совместного использования</param>
        public DbiDatabase(Dbi.OpenMode eOpenMode, Dbi.ShareMode eShareMode)
        {
            Dbi.CheckError(
                Dbi.OpenDatabase(
                    null,
                    null,
                    eOpenMode,
                    eShareMode,
                    null,
                    0,
                    null,
                    null,
                    out db));
        }

        ~DbiDatabase()
        {
            Dispose();
        }

        /// <summary>
        /// Низкоуровневый доступ к идентификатору базы данных.
        /// </summary>
        /// <value>Идентификатор базы данных</value>
        public Dbi.Db RawDb
        {
            get { return db; }
        }

        /// <summary>
        /// Установить текущую директорию для базы данных.
        /// <seealso cref="Dbi.SetDirectory"/>
        /// </summary>
        /// <value>Директория базы данных</value>
        public string Directory
        {
            set { Dbi.CheckError(Dbi.SetDirectory(db, value)); }
        }

        /// <summary>
        /// Открыть курсор для доступа к таблице.
        /// <seealso cref="Dbi.OpenTable"/>
        /// </summary>
        /// <param name="pszTableName">Имя таблицы</param>
        /// <param name="eOpenMode">Режим открытия</param>
        /// <param name="eShareMode">Режим совместного использования</param>
        /// <param name="exltMode">Режим импользования полей</param>
        /// <returns>Курсор</returns>
        public DbiCursor OpenTable(
            string pszTableName,        // Table name or file name
            Dbi.OpenMode eOpenMode,     // Read or RW
            Dbi.ShareMode eShareMode,   // Excl or Share
            Dbi.XLTMode exltMode)       // Xlate mode
        {
            return new DbiCursor(this, pszTableName, eOpenMode, eShareMode, exltMode);
        }

        /// <summary>
        /// Скопировать одну таблицу в другую.
        /// <seealso cref="Dbi.CopyTable"/>
        /// </summary>
        /// <param name="bOverWrite">
        /// Если значение <c>true</c>, то перезаписывать таблицу,
        /// если <c>false</c> - не переписывать
        /// </param>
        /// <param name="pszSrcTableName">Имя исходной таблицы</param>
        /// <param name="pszSrcDriverType">Тип драйвера исходной таблицы</param>
        /// <param name="pszDestTableName">Имя таблицы результата</param>
        public void CopyTable(
            bool bOverWrite,            // True, to overwrite existing file
            string pszSrcTableName,     // Source table name
            string pszSrcDriverType,    // Source driver type
            string pszDestTableName)    // Destination table name
        {
            Dbi.CheckError(Dbi.CopyTable(db, bOverWrite, pszSrcTableName, pszSrcDriverType, pszDestTableName));
        }

        /// <summary>
        /// Очистить таблицу, определенную курсором.
        /// <seealso cref="Dbi.EmptyTable(Dbi.Db,Dbi.Cursor,string,string)"/>
        /// </summary>
        /// <param name="hCursor">Курсор</param>
        /// <param name="pszDriverType">Тип драйвера</param>
        public void EmptyTable(
            DbiCursor hCursor,          // Cursor (OR)
            string pszDriverType)       // Driver type /NULL
        {
            Dbi.CheckError(Dbi.EmptyTable(db, hCursor.RawCursor, null, pszDriverType));
        }

        /// <summary>
        /// Очистить таблицу, определенную именем.
        /// <seealso cref="Dbi.EmptyTable(Dbi.Db,IntPtr,string,string)"/>
        /// </summary>
        /// <param name="pszTableName">Имя таблицы</param>
        /// <param name="pszDriverType">Тип драйвера</param>
        public void EmptyTable(
            string pszTableName,        // Table name
            string pszDriverType)       // Driver type /NULL
        {
            Dbi.CheckError(Dbi.EmptyTable(db, IntPtr.Zero, pszTableName, pszDriverType));
        }

        /// <summary>
        /// Очистка unmanaged ресурсов.
        /// <seealso cref="Dbi.CloseDatabase"/>
        /// </summary>
        public void Dispose()
        {
            lock (this)
            {
                if (!disposed)
                {
                    if (db.Handle != IntPtr.Zero)
                        Dbi.CloseDatabase(ref db);
                    disposed = true;
                }
            }
        }
    }
}