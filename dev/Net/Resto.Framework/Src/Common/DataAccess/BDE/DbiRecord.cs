using System;
using System.Text;
using System.Diagnostics;

namespace Resto.Framework.Common.DataAccess.BDE
{
    /// <summary>
    /// Запись, соответствущая открытому курсору.
    /// <para>
    /// При создании записи выделяется необходимый объем памяти
    /// и инициализируются поля записи в пустые значения или значения
    /// по умолчанию (зависит от настройки таблицы).
    /// </para>
    /// <seealso cref="Initialize"/>
    /// </summary>
    /// <exception cref="DbiException">
    /// Если произошла ошибка при вызове функций BDE.
    /// </exception>
    /// <exception cref="DllNotFoundException">
    /// Если библиотека BDE не установлена или в систме не указан
    /// путь до <c>isapi32.dll</c>.
    /// </exception>
    public class DbiRecord
    {
        #region Constants

        private const int NO_FIELD = -1;

        #endregion Constants

        #region Data Members

        private readonly DbiCursor m_cursor;
        private readonly byte[] record;
        private int m_blobField = NO_FIELD;

        #endregion

        #region Constructors

        /// <summary>
        /// Внутренний конструктор, вызывается из <see cref="DbiCursor"/>.
        /// </summary>
        /// <param name="cursor">Курсор.</param>
        /// <param name="iRecBufSize">Размер памяти для записи.</param>
        internal DbiRecord(DbiCursor cursor, int iRecBufSize)
        {
            this.m_cursor = cursor;
            record = new byte[iRecBufSize];

            Initialize();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Получить курсор, который соответствует этой записи.
        /// </summary>
        /// <value>Курсор</value>
        public DbiCursor Cursor
        {
            get { return m_cursor; }
        }

        /// <summary>
        /// Низкоуровневый доступ к памяти записи.
        /// </summary>
        /// <value>Блок памяти, выделенный для записи.</value>
        public byte[] RawRecord
        {
            get { return record; }
        }

        /// <summary>
        /// Р’РѕР·РІСЂР°С‰Р°РµС‚ True, РµСЃР»Рё РµСЃС‚СЊ СЃРІСЏР·СЊ СЃ Р‘Р”.
        /// </summary>
        public bool IsActive
        {
            get { return Cursor.RawCursor.Handle != IntPtr.Zero; }
        }

        #endregion Properties

        #region Methods

        /// <summary>
        /// Инициализация записи.
        /// <para>
        /// </para>
        /// <para>
        /// Эта операция рекомендуется перед созданием записи для вставки в таблицу.
        /// Поля записи инициализируются в пустые значения или значения по умолчанию
        /// (зависит от настройки таблицы).
        /// </para>
        /// <seealso cref="Dbi.InitRecord"/>
        /// </summary>
        /// <remarks>
        /// Этот метод вызывается из конструктора, поэтому обычно повторный вызов
        /// требуется только для очистки записи.
        /// </remarks>
        public void Initialize()
        {
            UInt16 uiRet = Dbi.InitRecord(m_cursor.RawCursor, record);
            Dbi.CheckError(uiRet);
        }

        /// <summary>
        /// Записать в поле <c>NULL</c> или очистить его (зависит от типа поля).
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],IntPtr)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        public void PutNull(int fieldIndex)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            UInt16 uiRet = Dbi.PutField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                IntPtr.Zero);

            Dbi.CheckError(uiRet);
        }

        /// <summary>
        /// Записать в поле массив байтов.
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],byte[])"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <param name="value">Массив байтов.</param>
        public void PutBytes(int fieldIndex, byte[] value)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            UInt16 uiRet = Dbi.PutField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                value);

            Dbi.CheckError(uiRet);
        }

        public void PutString(int fieldIndex, Encoding encoding, string value)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            value = value.Replace('Ё', 'Е');
            value = value.Replace('ё', 'е');

            byte[] pSrc = encoding.GetBytes(value);

            UInt16 uiRet = Dbi.PutField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                pSrc);

            Dbi.CheckError(uiRet);
        }

        /// <summary>
        /// Записать в поле значение строкового типа.
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],string)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <param name="value">Значение.</param>
        public void PutString(int fieldIndex, string value)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            UInt16 uiRet = Dbi.PutField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                value);

            Dbi.CheckError(uiRet);
        }

        /// <summary>
        /// Записать в поле значение типа <c>short</c> или <c>Int16</c>.
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],ref short)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <param name="value">Значение.</param>
        public void PutInt16(int fieldIndex, short value)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            short val = value;

            UInt16 uiRet = Dbi.PutField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                ref val);

            Dbi.CheckError(uiRet);
        }

        /// <summary>
        /// Записать в поле значение типа <c>int</c> или <c>Int32</c>.
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],ref int)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <param name="value">Значение.</param>
        public void PutInt32(int fieldIndex, int value)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            int val = value;

            UInt16 uiRet = Dbi.PutField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                ref val);

            Dbi.CheckError(uiRet);
        }

        /// <summary>
        /// Записать в поле значение типа <c>ushort</c> или <c>UInt16</c>.
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],ref ushort)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <param name="value">Значение.</param>
        public void PutUInt16(int fieldIndex, ushort value)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            ushort val = value;

            UInt16 uiRet = Dbi.PutField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                ref val);

            Dbi.CheckError(uiRet);
        }

        /// <summary>
        /// Записать в поле значение типа <c>uint</c> или <c>UInt32</c>.
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],ref uint)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <param name="value">Значение.</param>
        public void PutUInt32(int fieldIndex, uint value)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            uint val = value;

            UInt16 uiRet = Dbi.PutField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                ref val);

            Dbi.CheckError(uiRet);
        }

        /// <summary>
        /// Записать в поле значение типа <c>double</c>.
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],ref double)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <param name="value">Значение.</param>
        public void PutDouble(int fieldIndex, double value)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            double val = value;

            UInt16 uiRet = Dbi.PutField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                ref val);

            Dbi.CheckError(uiRet);
        }

        /// <summary>
        /// Записать в поле значение типа <c>Date</c>.
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <param name="value">Значение.</param>
        public void PutDate(int fieldIndex, DateTime value)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            int date;
            UInt16 uiRet = Dbi.DateEncode(
                (ushort)value.Month,
                (ushort)value.Day,
                (short)value.Year,
                out date);

            Dbi.CheckError(uiRet);

            PutUInt32(fieldIndex, (UInt32)date);
        }

        /// <summary>
        /// Записать в поле значение типа <c>Time</c>.
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <param name="value">Значение.</param>
        public void PutTime(int fieldIndex, DateTime value)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            int time;
            UInt16 uiRet = Dbi.TimeEncode(
                (ushort)value.Hour,
                (ushort)value.Minute,
                (ushort)value.Millisecond,
                out time);

            Dbi.CheckError(uiRet);

            PutUInt32(fieldIndex, (UInt32)time);
        }

        /// <summary>
        /// Записать массив байтов в поле типа BLOB.
        /// <seealso cref="FlushBlob"/>
        /// <seealso cref="Dbi.OpenBlob"/>
        /// <seealso cref="Dbi.PutBlob"/>
        /// </summary>
        /// <remarks>
        /// Единовременно в записи может модифицироваться только одно поле с типом
        /// BLOB. Выполнение данного соглашения возлагается на вызывающую сторону,
        /// в случае нарушения, в режиме отладки сработает <c>assert</c>.
        /// </remarks>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <param name="value">Массив байтов.</param>
        public void PutBlob(int fieldIndex, byte[] value)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            try
            {
                Debug.Assert(m_blobField == NO_FIELD);

                //
                // Открываем поле
                //
                UInt16 uiRet = Dbi.OpenBlob(
                    m_cursor.RawCursor,
                    record,
                    (ushort)fieldIndex,
                    Dbi.OpenMode.dbiREADWRITE);

                Dbi.CheckError(uiRet);

                //
                // Запоминаем открытое поле
                //
                m_blobField = fieldIndex;

                //
                // Устанавливаем значение
                //
                uiRet = Dbi.PutBlob(
                    m_cursor.RawCursor,
                    record,
                    (ushort)fieldIndex,
                    0,
                    (uint)value.Length,
                    value);

                Dbi.CheckError(uiRet);
            }
            catch (DbiException)
            {
                // Если ошибка и поле уже открыто, то закрываем его
                //
                if (m_blobField != NO_FIELD)
                {
                    Dbi.FreeBlob(
                        m_cursor.RawCursor,
                        record,
                        (ushort)m_blobField);

                    m_blobField = NO_FIELD;
                }

                throw;
            }
        }

        /// <summary>
        /// Получить значение поля типа BLOB.
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <returns>Данные полученные из BLOB или <c>null</c> в случае их отсутвия.</returns>
        public byte[] GetBlob(int fieldIndex)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            byte[] buffer;
            try
            {
                Debug.Assert(m_blobField == NO_FIELD);

                //
                // Открываем поле
                //
                UInt16 uiRet = Dbi.OpenBlob(
                    m_cursor.RawCursor,
                    record,
                    (ushort)fieldIndex,
                    Dbi.OpenMode.dbiREADWRITE);

                Dbi.CheckError(uiRet);

                //
                // Запоминаем открытое поле
                //
                m_blobField = fieldIndex;

                uint size;
                uiRet = Dbi.GetBlobSize(m_cursor.RawCursor, record, (ushort)fieldIndex, out size);
                Dbi.CheckError(uiRet);

                buffer = new byte[size];
                uint readedBytes;
                uiRet = Dbi.GetBlob(m_cursor.RawCursor, record, (ushort)fieldIndex, 0, size, buffer, out readedBytes);
                Dbi.CheckError(uiRet);

                FlushBlob();
            }
            catch (DbiException)
            {
                // Если ошибка и поле уже открыто, то закрываем его
                //
                if (m_blobField != NO_FIELD)
                {
                    Dbi.FreeBlob(
                        m_cursor.RawCursor,
                        record,
                        (ushort)m_blobField);

                    m_blobField = NO_FIELD;
                }

                throw;
            }
            return buffer;
        }

        /// <summary>
        /// Закрыть поле типа BLOB, если оно было открыто.
        /// <seealso cref="Dbi.FreeBlob"/>
        /// <para>
        /// Вызывается автоматически после добавления или изменения записи.
        /// </para>
        /// </summary>
        public void FlushBlob()
        {
            if (m_blobField != NO_FIELD)
            {
                ushort field = (ushort)m_blobField;
                m_blobField = NO_FIELD;

                UInt16 uiRet = Dbi.FreeBlob(
                    m_cursor.RawCursor,
                    record,
                    field);

                Dbi.CheckError(uiRet);
            }
        }

        /// <summary>
        /// Получить массив байтов.
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <param name="buffer">Массив байтов.</param>
        /// <returns><c>true</c> - если поле успешно считано,
        /// <c>false</c> - если поле пустое.</returns>
        public bool GetBytes(int fieldIndex, byte[] buffer)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            bool blank;

            UInt16 uiRet = Dbi.GetField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                buffer,
                out blank);

            Dbi.CheckError(uiRet);

            return !blank;
        }

        /// <summary>
        /// Получить значение поля типа <c>short</c>.
        /// <seealso cref="Dbi.GetField(Dbi.Cursor,ushort,byte[],out short,out bool)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <returns><c>Nullable</c> значение поля.</returns>
        public short? GetInt16(int fieldIndex)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            short val;
            bool blank;

            UInt16 uiRet = Dbi.GetField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                out val,
                out blank);

            Dbi.CheckError(uiRet);

            if (blank)
            {
                return null;
            }
            else
            {
                return val;
            }
        }

        /// <summary>
        /// Получить значение поля типа <c>int</c>.
        /// <seealso cref="Dbi.GetField(Dbi.Cursor,ushort,byte[],out int,out bool)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <returns><c>Nullable</c> значение поля.</returns>
        public int? GetInt32(int fieldIndex)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            int val;
            bool blank;

            UInt16 uiRet = Dbi.GetField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                out val,
                out blank);

            Dbi.CheckError(uiRet);

            if (blank)
            {
                return null;
            }
            else
            {
                return val;
            }
        }

        /// <summary>
        /// Получить значение поля типа <c>ushort</c>.
        /// <seealso cref="Dbi.GetField(Dbi.Cursor,ushort,byte[],out ushort,out bool)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <returns><c>Nullable</c> значение поля.</returns>
        public ushort? GetUInt16(int fieldIndex)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            ushort val;
            bool blank;

            UInt16 uiRet = Dbi.GetField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                out val,
                out blank);

            Dbi.CheckError(uiRet);

            if (blank)
            {
                return null;
            }
            else
            {
                return val;
            }
        }

        /// <summary>
        /// Получить значение поля типа <c>uint</c>.
        /// <seealso cref="Dbi.GetField(Dbi.Cursor,ushort,byte[],out uint,out bool)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <returns><c>Nullable</c> значение поля.</returns>
        public uint? GetUInt32(int fieldIndex)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            uint val;
            bool blank;

            UInt16 uiRet = Dbi.GetField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                out val,
                out blank);

            Dbi.CheckError(uiRet);

            if (blank)
            {
                return null;
            }
            else
            {
                return val;
            }
        }

        /// <summary>
        /// Получить значение поля типа <c>double</c>.
        /// <seealso cref="Dbi.GetField(Dbi.Cursor,ushort,byte[],out double,out bool)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <returns><c>Nullable</c> значение поля.</returns>
        public double? GetDouble(int fieldIndex)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            double val;
            bool blank;

            UInt16 uiRet = Dbi.GetField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                out val,
                out blank);

            Dbi.CheckError(uiRet);

            if (blank)
            {
                return null;
            }
            else
            {
                return val;
            }
        }

        /// <summary>
        /// Получить значение поля типа <c>Date</c>.
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <returns><c>Nullable</c> значение поля.</returns>
        public DateTime? GetDate(int fieldIndex)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            int value;
            bool blank;

            UInt16 uiRet = Dbi.GetField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                out value,
                out blank);

            Dbi.CheckError(uiRet);

            if (blank)
            {
                return null;
            }
            else
            {
                ushort month;
                ushort day;
                short year;

                uiRet = Dbi.DateDecode(
                    value,
                    out month,
                    out day,
                    out year);

                Dbi.CheckError(uiRet);

                return new DateTime(year, month, day);
            }
        }

        /// <summary>
        /// Получить значение поля типа <c>Time</c>.
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <returns><c>Nullable</c> значение поля.</returns>
        public DateTime? GetTime(int fieldIndex)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            int value;
            bool blank;

            UInt16 uiRet = Dbi.GetField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                out value,
                out blank);

            Dbi.CheckError(uiRet);

            if (blank)
            {
                return null;
            }
            else
            {
                ushort hour;
                ushort minutes;
                ushort mseconds;

                uiRet = Dbi.TimeDecode(
                    value,
                    out hour,
                    out minutes,
                    out mseconds);

                Dbi.CheckError(uiRet);

                var dateTime = new DateTime();
                return dateTime
                    .AddHours(hour)
                    .AddMinutes(minutes)
                    .AddMilliseconds(mseconds);
            }
        }

        /// <summary>
        /// Получить значение поля типа <c>String</c>.
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <param name="encoding">Кодировка.</param>
        /// <returns>Значение поля.</returns>
        public string GetString(int fieldIndex, Encoding encoding)
        {
            if (0 >= fieldIndex || fieldIndex > m_cursor.m_props.iFields)
            {
                throw new ArgumentOutOfRangeException("fieldIndex");
            }

            byte[] pSrc = new byte[m_cursor[fieldIndex - 1].iLen];
            bool blank;

            UInt16 uiRet = Dbi.GetField(
                m_cursor.RawCursor,
                (ushort)fieldIndex,
                record,
                pSrc,
                out blank);

            Dbi.CheckError(uiRet);

            if (blank)
            {
                return null;
            }
            else
            {
                char[] chars = new char[encoding.GetCharCount(pSrc, 0, pSrc.Length)];

                encoding.GetChars(
                    pSrc,
                    0,
                    pSrc.Length, chars, 0);

                return new String(chars).TrimEnd('\0');
            }
        }

        /// <summary>
        /// Получить значение поля типа <c>String</c>.
        /// </summary>
        /// <param name="fieldIndex">Индекс поля.</param>
        /// <returns>Значение поля.</returns>
        public string GetString(int fieldIndex)
        {
            return GetString(fieldIndex, ASCIIEncoding.ASCII);
        }

        #endregion
    }
}