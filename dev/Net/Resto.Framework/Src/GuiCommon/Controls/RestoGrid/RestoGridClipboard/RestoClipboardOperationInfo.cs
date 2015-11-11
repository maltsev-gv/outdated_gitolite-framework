using System.Collections.Generic;
using DevExpress.XtraGrid.Columns;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Перечисление, описывающее тип операции над буфером обмена
    /// </summary>
    public enum RestoClipboardOperationType
    {
        /// <summary>
        /// Операция не выполняется
        /// </summary>
        None, 

        /// <summary>
        /// Копирование
        /// </summary>
        Copy,

        /// <summary>
        /// Перенос (удаление + с последующей вставка)
        /// </summary>
        Cut,

        /// <summary>
        /// Вставка
        /// </summary>
        Paste
    }

    /// <summary>
    /// Класс, описывающий текущее действие с буфером обмена.
    /// Используется в событиях буфера обмена при режиме ClipboardMode.Row.
    /// </summary>	
    public class RestoClipboardOperationInfoCell: RestoClipboardOperationInfo
    {
        public int FocusedRowHandle { get; set; }

        public GridColumn FocusedColumn{ get; set; }

        public RestoClipboardOperationInfoCell(RestoClipboardOperationType operationType)
            :base(operationType)
        {
        }   
    }

    /// <summary>
    /// Класс, описывающий текущее действие с буфером обмена.
    /// Используется в событиях буфера обмена.
    /// </summary>
    public class RestoClipboardOperationInfo
    {
        private bool cancel = false;

        /// <summary>
        /// Свойство, отвечающее за проведение операции
        /// </summary>
        public bool Cancel
        {
            get { return cancel; }
            set { cancel = value; }
        }

        /// <summary>
        /// Объект над которым производится операция.
        /// </summary>
        public object Item { get; set; }

        public RestoClipboardOperationType OperationType { get; set; }

        public RestoClipboardOperationInfo(RestoClipboardOperationType operationType)
        {
            OperationType = operationType;
        }        
    }

    public class RestoClipboardOperationDataInfo
    {
        public RestoClipboardOperationType OperationType { get; set; }
        public List<int> DataIndexes { get; set; }

        public RestoClipboardOperationDataInfo(RestoClipboardOperationType operationType,
            List<int> dataIndexes)
        {
            DataIndexes = dataIndexes;
            OperationType = operationType;
        }

    }
}
