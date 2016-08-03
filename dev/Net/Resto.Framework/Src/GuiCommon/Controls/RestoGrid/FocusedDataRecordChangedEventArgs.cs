using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Аргумент события смены фокуса строки данных
    /// </summary>
    public class FocusedDataRecordChangedEventArgs : EventArgs
    {
        #region Fields

        private readonly object focusedDataRecord;
        private readonly object prevFocusedDataRecord;
        private readonly int focusedRowHandle;
        private readonly int prevFocusedRowHandle;

        #endregion
        
        #region CTOR

        public FocusedDataRecordChangedEventArgs(object focusedDataRecord, int focusedRowHandle)
            : this(focusedDataRecord, null, focusedRowHandle, -1)
        {
        }

        public FocusedDataRecordChangedEventArgs(object focusedDataRecord, object prevFocusedDataRecord, int focusedRowHandle, int prevFocusedRowHandle)
        {
            this.focusedDataRecord = focusedDataRecord;
            this.prevFocusedDataRecord = prevFocusedDataRecord;
            this.focusedRowHandle = focusedRowHandle;
            this.prevFocusedRowHandle = prevFocusedRowHandle;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Строка данных на которой в данный момент находится фокус
        /// </summary>
        public object FocusedDataRecord
        {
            get { return focusedDataRecord; }
        }

        /// <summary>
        /// Предыдущая строка данных на которой был фокус
        /// </summary>
        public object PrevFocusedDataRecord
        {
            get { return prevFocusedDataRecord; }
        }

        /// <summary>
        /// Хендл строки которая в данный момент находится в фокусе.
        /// Если значение >= 0 то оно соответствует строке данных <see cref="FocusedDataRecord"/>
        /// </summary>
        public int FocusedRowHandle
        {
            get { return focusedRowHandle; }
        }

        /// <summary>
        /// Хендл предыдущей строки которая была в фокусе.
        /// При значениях >= 0 оно может соответствовать как <see cref="PrevFocusedDataRecord"/> так и <see cref="FocusedDataRecord"/>.
        /// В последнем случае это означает, что событие инициировано фильтрацией строк таблицы
        /// </summary>
        public int PrevFocusedRowHandle
        {
            get { return prevFocusedRowHandle; }
        }

        #endregion
    }
}
