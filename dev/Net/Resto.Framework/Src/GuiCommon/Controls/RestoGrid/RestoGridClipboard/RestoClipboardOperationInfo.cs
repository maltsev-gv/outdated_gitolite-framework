using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace Resto.Framework.UI.Common
{
    public enum RestoClipboardOperationType
    {
        Copy,Cut,Paste
    }

    public class RestoClipboardOperationInfo
    {
        private bool cancel = false;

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
