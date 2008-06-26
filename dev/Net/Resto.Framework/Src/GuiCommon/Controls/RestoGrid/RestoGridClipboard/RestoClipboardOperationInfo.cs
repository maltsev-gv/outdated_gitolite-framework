using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Перечисление, описывающее тип операции над буфером обмена
    /// </summary>
    public enum RestoClipboardOperationType
    {
        Copy,Cut,Paste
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

        public RestoClipboardOperationType OperationType { get; set; }
        public RestoClipboardOperationInfo(RestoClipboardOperationType operationType)
        {
            this.OperationType = operationType;
        }        
    }

    public class RestoClipboardOperationDataInfo
    {
        public RestoClipboardOperationType OperationType { get; set; }
        public List<int> DataIndexes { get; set; }

        public RestoClipboardOperationDataInfo(RestoClipboardOperationType operationType,
            List<int> dataIndexes)
        {
            this.DataIndexes = dataIndexes;
            this.OperationType = operationType;
        }

    }
}
