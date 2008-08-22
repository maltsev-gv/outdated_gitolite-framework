using System;

namespace Resto.Framework.Common.DataAccess.BDE
{
    /// <summary>
    /// Курсор для доступа к таблице.
    /// </summary>
    /// <exception cref="DbiException">
    /// Если произошла ошибка при вызове функций BDE.
    /// </exception>
    /// <exception cref="DllNotFoundException">
    /// Если библиотека BDE не установлена или в систме не указан
    /// путь до <c>isapi32.dll</c>.
    /// </exception>
    public class DbiCursor : IDisposable
    {
        #region Data Members

        private DbiDatabase m_db;
        private Dbi.Cursor m_cursor;
        private bool m_disposed = false;
        internal readonly Dbi.CURProps m_props;
        private readonly Dbi.FLDDesc[] m_fields;

        #endregion

        #region Constructors

        /// <summary>
        /// Внутренний конструктор, вызывается из <see cref="DbiDatabase"/>.
        /// <seealso cref="Dbi.OpenTable"/>
        /// </summary>
        /// <param name="db">База данных.</param>
        /// <param name="pszTableName">Имя таблицы.</param>
        /// <param name="eOpenMode">Режим открытия.</param>
        /// <param name="eShareMode">Режим совместного использования.</param>
        /// <param name="exltMode">Режим импользования полей.</param>
        internal DbiCursor(
            DbiDatabase db,
            string pszTableName,        // Table name or file name
            Dbi.OpenMode eOpenMode,     // Read or RW
            Dbi.ShareMode eShareMode,   // Excl or Share
            Dbi.XLTMode exltMode)
        {
            m_db = db;

            try
            {
                UInt16 retVal = Dbi.OpenTable(
                    db.RawDb,
                    pszTableName,
                    null,
                    null,
                    null,
                    0,
                    eOpenMode,
                    eShareMode,
                    exltMode,
                    false,
                    null,
                    out m_cursor);
                Dbi.CheckError(retVal);

                retVal = Dbi.GetCursorProps(m_cursor, out m_props);
                Dbi.CheckError(retVal);

                m_fields = new Dbi.FLDDesc[m_props.iFields];
                Dbi.CheckError(Dbi.GetFieldDescs(m_cursor, m_fields));
            }
            catch (Exception)
            {
                Dispose();

                throw;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Resto.Framework.Common.DataAccess.BDE.DbiCursor"/> class with the specified database and query.
        /// </summary>
        /// <param name="db">The assocoated <see cref="Resto.Framework.Common.DataAccess.BDE.DbiDatabase"/>.</param>
        /// <param name="queryLanguage">The <see cref="Resto.Framework.Common.DataAccess.BDE.QueryLanguage"/> value that specifies the query language, QBE or SQL.</param>
        /// <param name="query">The query string, formulated in the appropriate language.</param>
        internal DbiCursor(DbiDatabase db, Dbi.QueryLanguage queryLanguage, string query)
        {
            m_db = db;

            try
            {
                UInt16 retVal = Dbi.QExecDirect(
                    db.RawDb,
                    queryLanguage,
                    query,
                    out m_cursor);

                Dbi.CheckError(retVal);

                retVal = Dbi.GetCursorProps(m_cursor, out m_props);
                Dbi.CheckError(retVal);

                m_fields = new Dbi.FLDDesc[m_props.iFields];
                Dbi.CheckError(Dbi.GetFieldDescs(m_cursor, m_fields));
            }
            catch (Exception)
            {
                Dispose();

                throw;
            }
        }

        #endregion Constructors

        #region Destructor

        ~DbiCursor()
        {
            Dispose();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Низкоуровневый доступ к идентификатору курсора.
        /// </summary>
        /// <value>Идентификатор курсора.</value>
        public Dbi.Cursor RawCursor
        {
            get { return m_cursor; }
        }

        public Dbi.FLDDesc this[int fieldIndex]
        {
            get { return m_fields[fieldIndex]; }
        }

        /// <summary>
        /// Gets associated <see cref="Resto.Framework.Common.DataAccess.BDE.DbiDatabase"/>.
        /// </summary>
        public DbiDatabase Database
        {
            get { return m_db; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Установить курсор в начало таблицы.
        /// <para>
        /// Курсор устанавливается перед первой записью. Поэтому после
        /// вызова <c>SetToBegin()</c> нет текущей записи и вызов <see cref="GetRecord"/>
        /// некорректен. В то же время, вызов <see cref="GetNextRecord"/> вернет
        /// первую запись в таблице.
        /// </para>
        /// <seealso cref="Dbi.SetToBegin"/>
        /// </summary>
        public void SetToBegin()
        {
            Dbi.CheckError(Dbi.SetToBegin(m_cursor));
        }

        /// <summary>
        /// Установить курсор в конец таблицы.
        /// <para>
        /// Курсор устанавливается после последней записи. Поэтому после
        /// вызова <c>SetToEnd()</c> нет текущей записи и вызов <see cref="GetRecord"/>
        /// некорректен. В то же время, вызов <see cref="GetPriorRecord"/> вернет
        /// последнюю запись в таблице.
        /// </para>
        /// <seealso cref="Dbi.SetToEnd"/>
        /// </summary>
        public void SetToEnd()
        {
            Dbi.CheckError(Dbi.SetToEnd(m_cursor));
        }

        /// <summary>
        /// Создать запись для текущего курсора.
        /// </summary>
        /// <returns>Запись.</returns>
        public DbiRecord CreateRecord()
        {
            return new DbiRecord(this, m_props.iRecBufSize);
        }

        /// <summary>
        /// Получить текущую запись.
        /// <seealso cref="Dbi.GetRecord"/>
        /// </summary>
        /// <param name="record">Запись, куда будет загружена запись под курсором.</param>
        /// <param name="eLock">Режим блокировки.</param>
        /// <returns><c>true</c> - если запись успешно считана, <c>false</c> - если курсор
        /// указывает на начало или конец таблицы.</returns>
        public bool GetRecord(DbiRecord record, Dbi.LockType eLock)
        {
            ushort res = Dbi.GetRecord(
                m_cursor,
                eLock,
                record.RawRecord,
                null);

            if ((res != Dbi.DBIERR_EOF) && (res != Dbi.DBIERR_BOF))
            {
                Dbi.CheckError(res);
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Получить следующую запись и передвинуть курсор на одну позицию вперед без блокировки.
        /// <seealso cref="Dbi.GetNextRecord"/>
        /// </summary>
        /// <param name="record">Запись, куда будет загружена запись.</param>
        /// <returns><c>true</c> - если запись успешно считана, <c>false</c> - если курсор
        /// указывает на конец таблицы.</returns>
        public bool GetNextRecordNoLock(DbiRecord record)
        {
            return GetNextRecord(record, Dbi.LockType.dbiNOLOCK);
        }

        /// <summary>
        /// Получить следующую запись и передвинуть курсор на одну позицию вперед.
        /// <seealso cref="Dbi.GetNextRecord"/>
        /// </summary>
        /// <param name="record">Запись, куда будет загружена запись.</param>
        /// <param name="eLock">Режим блокировки.</param>
        /// <returns><c>true</c> - если запись успешно считана, <c>false</c> - если курсор
        /// указывает на конец таблицы.</returns>
        public bool GetNextRecord(DbiRecord record, Dbi.LockType eLock)
        {
            ushort res = Dbi.GetNextRecord(
                m_cursor,
                eLock,
                record.RawRecord,
                null);

            if (res != Dbi.DBIERR_EOF)
            {
                Dbi.CheckError(res);
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Передвинуть курсор на одну позицию назад и получить текущую запись.
        /// <seealso cref="Dbi.GetPriorRecord"/>
        /// </summary>
        /// <param name="record">Запись, куда будет загружена запись.</param>
        /// <param name="eLock">Режим блокировки.</param>
        /// <returns><c>true</c> - если запись успешно считана, <c>false</c> - если курсор
        /// указывает на начало таблицы.</returns>
        public bool GetPriorRecord(DbiRecord record, Dbi.LockType eLock)
        {
            ushort res = Dbi.GetPriorRecord(
                m_cursor,
                eLock,
                record.RawRecord,
                null);

            if (res != Dbi.DBIERR_BOF)
            {
                Dbi.CheckError(res);
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Изменить текущую запись.
        /// <seealso cref="Dbi.ModifyRecord"/>
        /// </summary>
        /// <param name="record">Измененная запись.</param>
        /// <param name="freeLock">Если <c>true</c>, то после изменения все блокировки
        /// с записи снимаются, если <c>false</c> - блокировки не снимаются.</param>
        public void ModifyRecord(DbiRecord record, bool freeLock)
        {
            try
            {
                Dbi.CheckError(Dbi.ModifyRecord(
                    m_cursor,
                    record.RawRecord,
                    freeLock));
            }
            finally
            {
                record.FlushBlob();
            }
        }

        /// <summary>
        /// Добавить запись в конец таблицы.
        /// <seealso cref="Dbi.AppendRecord"/>
        /// </summary>
        /// <param name="record">Добавляемая запись.</param>
        public void AppendRecord(DbiRecord record)
        {
            try
            {
                Dbi.CheckError(Dbi.AppendRecord(
                    m_cursor,
                    record.RawRecord));
            }
            finally
            {
                record.FlushBlob();
            }
        }

        /// <summary>
        /// Вставить запись в таблицу на место курсора.
        /// <seealso cref="Dbi.InsertRecord"/>
        /// </summary>
        /// <param name="record">Вставляемая запись.</param>
        /// <param name="eLock">Режим блокировки.</param>
        public void InsertRecord(DbiRecord record, Dbi.LockType eLock)
        {
            try
            {
                Dbi.CheckError(Dbi.InsertRecord(
                    m_cursor,
                    eLock,
                    record.RawRecord));
            }
            finally
            {
                record.FlushBlob();
            }
        }

        #endregion Methods

        #region IDisposable Members

        /// <summary>
        /// Очистка unmanaged ресурсов.
        /// <seealso cref="Dbi.CloseCursor"/>
        /// </summary>
        public void Dispose()
        {
            lock (this)
            {
                if (!m_disposed)
                {
                    if (m_cursor.Handle != IntPtr.Zero)
                    {
                        Dbi.CloseCursor(ref m_cursor);
                    }

                    m_disposed = true;
                }
            }
        }

        #endregion
    }
}