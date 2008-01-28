using System;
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
        private const int NO_FIELD = -1;

        private readonly DbiCursor cursor;
        private readonly byte[] record;
        private int blobField = NO_FIELD;

        /// <summary>
        /// Внутренний конструктор, вызывается из <see cref="DbiCursor"/>.
        /// </summary>
        /// <param name="cursor">Курсор</param>
        /// <param name="iRecBufSize">Размер памяти для записи</param>
        internal DbiRecord(DbiCursor cursor, int iRecBufSize)
        {
            this.cursor = cursor;
            record = new byte[iRecBufSize];
            Initialize();
        }

        /// <summary>
        /// Получить курсор, который соответствует этой записи.
        /// </summary>
        /// <value>Курсор</value>
        public DbiCursor Cursor
        {
            get { return cursor; }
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
            Dbi.CheckError(Dbi.InitRecord(cursor.RawCursor, record));
        }

        /// <summary>
        /// Записать в поле <c>NULL</c> или очистить его (зависит от типа поля).
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],IntPtr)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля</param>
        public void PutNull(int fieldIndex)
        {
            Dbi.CheckError(Dbi.PutField(cursor.RawCursor, (ushort)fieldIndex, record, IntPtr.Zero));
        }

        /// <summary>
        /// Записать в поле массив байтов.
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],byte[])"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля</param>
        /// <param name="value">Массив байтов</param>
        public void PutBytes(int fieldIndex, byte[] value)
        {
            Dbi.CheckError(Dbi.PutField(cursor.RawCursor, (ushort)fieldIndex, record, value));
        }

        /// <summary>
        /// Записать в поле значение строкового типа.
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],string)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля</param>
        /// <param name="value">Значение</param>
        public void PutString(int fieldIndex, string value)
        {
            Dbi.CheckError(Dbi.PutField(cursor.RawCursor, (ushort)fieldIndex, record, value));
        }

        /// <summary>
        /// Записать в поле значение типа <c>short</c> или <c>Int16</c>.
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],ref short)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля</param>
        /// <param name="value">Значение</param>
        public void PutInt16(int fieldIndex, short value)
        {
            short val = value;
            Dbi.CheckError(Dbi.PutField(cursor.RawCursor, (ushort)fieldIndex, record, ref val));
        }

        /// <summary>
        /// Записать в поле значение типа <c>int</c> или <c>Int32</c>.
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],ref int)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля</param>
        /// <param name="value">Значение</param>
        public void PutInt32(int fieldIndex, int value)
        {
            int val = value;
            Dbi.CheckError(Dbi.PutField(cursor.RawCursor, (ushort)fieldIndex, record, ref val));
        }

        /// <summary>
        /// Записать в поле значение типа <c>ushort</c> или <c>UInt16</c>.
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],ref ushort)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля</param>
        /// <param name="value">Значение</param>
        public void PutUInt16(int fieldIndex, ushort value)
        {
            ushort val = value;
            Dbi.CheckError(Dbi.PutField(cursor.RawCursor, (ushort)fieldIndex, record, ref val));
        }

        /// <summary>
        /// Записать в поле значение типа <c>uint</c> или <c>UInt32</c>.
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],ref uint)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля</param>
        /// <param name="value">Значение</param>
        public void PutUInt32(int fieldIndex, uint value)
        {
            uint val = value;
            Dbi.CheckError(Dbi.PutField(cursor.RawCursor, (ushort)fieldIndex, record, ref val));
        }

        /// <summary>
        /// Записать в поле значение типа <c>double</c>.
        /// <seealso cref="Dbi.PutField(Dbi.Cursor,ushort,byte[],ref double)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля</param>
        /// <param name="value">Значение</param>
        public void PutDouble(int fieldIndex, double value)
        {
            double val = value;
            Dbi.CheckError(Dbi.PutField(cursor.RawCursor, (ushort)fieldIndex, record, ref val));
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
        /// <param name="fieldIndex">Индекс поля</param>
        /// <param name="value">Массив байтов</param>
        public void PutBlob(int fieldIndex, byte[] value)
        {
            try
            {
                Debug.Assert(blobField == NO_FIELD);

                // Открываем поле
                //
                Dbi.CheckError(Dbi.OpenBlob(cursor.RawCursor, record, (ushort)fieldIndex, Dbi.OpenMode.dbiREADWRITE));

                // Запоминаем открытое поле
                //
                blobField = fieldIndex;

                // Устанавливаем значение
                //
                Dbi.CheckError(Dbi.PutBlob(cursor.RawCursor, record, (ushort)fieldIndex, 0, (uint)value.Length, value));
            }
            catch (DbiException)
            {
                // Если ошибка и поле уже открыто, то закрываем его
                //
                if (blobField != NO_FIELD)
                {
                    Dbi.FreeBlob(cursor.RawCursor, record, (ushort) blobField);
                    blobField = NO_FIELD;
                }

                throw;
            }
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
            if (blobField != NO_FIELD)
            {
                ushort field = (ushort)blobField;
                blobField = NO_FIELD;
                Dbi.CheckError(Dbi.FreeBlob(cursor.RawCursor, record, field));
            }
        }

        // TODO: Для получения строки нужно несколько больше манипуляций
        //       Необходимо выделить буфер нужного размера, получить туда
        //       значение поля и преобразовать в строку.
        //
        //public string GetString(int fieldIndex)
        //{
        //    byte[] buffer; <---
        //    bool blank;
        //    Dbi.GetField(cursor.Cursor, (ushort)fieldIndex, record, out buffer, out blank);
        //    if (blank)
        //        return null;
        //    else
        //        return buffer.ToString(); <---
        //}

        /// <summary>
        /// Получить значение поля типа <c>short</c>.
        /// <seealso cref="Dbi.GetField(Dbi.Cursor,ushort,byte[],out short,out bool)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля</param>
        /// <returns><c>Nullable</c> значение поля</returns>
        public short? GetInt16(int fieldIndex)
        {
            short val;
            bool blank;
            Dbi.GetField(cursor.RawCursor, (ushort)fieldIndex, record, out val, out blank);
            if (blank)
                return null;
            else
                return val;
        }

        /// <summary>
        /// Получить значение поля типа <c>int</c>.
        /// <seealso cref="Dbi.GetField(Dbi.Cursor,ushort,byte[],out int,out bool)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля</param>
        /// <returns><c>Nullable</c> значение поля</returns>
        public int? GetInt32(int fieldIndex)
        {
            int val;
            bool blank;
            Dbi.GetField(cursor.RawCursor, (ushort)fieldIndex, record, out val, out blank);
            if (blank)
                return null;
            else
                return val;
        }

        /// <summary>
        /// Получить значение поля типа <c>ushort</c>.
        /// <seealso cref="Dbi.GetField(Dbi.Cursor,ushort,byte[],out ushort,out bool)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля</param>
        /// <returns><c>Nullable</c> значение поля</returns>
        public ushort? GetUInt16(int fieldIndex)
        {
            ushort val;
            bool blank;
            Dbi.GetField(cursor.RawCursor, (ushort)fieldIndex, record, out val, out blank);
            if (blank)
                return null;
            else
                return val;
        }

        /// <summary>
        /// Получить значение поля типа <c>uint</c>.
        /// <seealso cref="Dbi.GetField(Dbi.Cursor,ushort,byte[],out uint,out bool)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля</param>
        /// <returns><c>Nullable</c> значение поля</returns>
        public uint? GetUInt32(int fieldIndex)
        {
            uint val;
            bool blank;
            Dbi.GetField(cursor.RawCursor, (ushort)fieldIndex, record, out val, out blank);
            if (blank)
                return null;
            else
                return val;
        }

        /// <summary>
        /// Получить значение поля типа <c>double</c>.
        /// <seealso cref="Dbi.GetField(Dbi.Cursor,ushort,byte[],out double,out bool)"/>
        /// </summary>
        /// <param name="fieldIndex">Индекс поля</param>
        /// <returns><c>Nullable</c> значение поля</returns>
        public double? GetDouble(int fieldIndex)
        {
            double val;
            bool blank;
            Dbi.GetField(cursor.RawCursor, (ushort)fieldIndex, record, out val, out blank);
            if (blank)
                return null;
            else
                return val;
        }
    }
}