using System;
using System.Collections.Generic;
using DevExpress.XtraGrid.Views.Grid;

namespace Resto.Framework.UI.Common
{     
    public delegate void RestoClipboardOperationDelegate(RestoClipboardOperationInfo e);
    public delegate void RestoClipboardDataOperationDelegate(RestoClipboardOperationDataInfo e);
    public delegate void RestoClipboardPasteRecordDelegate(object pastedRecord);

    /// <summary>
    /// Буфер обмена, работающий с RestoGrid
    /// </summary>
    public class RestoGridClipboard
    {
        private GridView gridView;
        private IRestoClipboard clipboardHandler;
        private IRestoClipboardDataFormer cilpboardDataFormer;
        private IRestoClipboardDataLoader clipboardDataLoader;


        public GridView GridView
        {
            get { return gridView; }
            set { gridView = value; }
        }


        public IRestoClipboard ClipboardHandler
        {
            get { return clipboardHandler; }
            set { clipboardHandler = value; }
        }

        public IRestoClipboardDataFormer CilpboardDataFormer
        {
            get { return cilpboardDataFormer; }
            set { cilpboardDataFormer = value; }
        }

        public IRestoClipboardDataLoader ClipboardDataLoader
        {
            get { return clipboardDataLoader; }
            set { clipboardDataLoader = value; }
        }

        /// <summary>
        /// Функция проверки вставляемых из буфера обмена строк
        /// </summary>
        public Func<object, bool> IsValidPastedData { get; set; }

        public event RestoClipboardDataOperationDelegate AfterCopyToClipBoard;
        public event RestoClipboardOperationDelegate BeforeCopyToClipBoard;
        public event RestoClipboardOperationDelegate BeforePasteFromClipBoard;
        public event RestoClipboardDataOperationDelegate AfterPasteFromClipBoard;
        public event RestoClipboardPasteRecordDelegate AfterPasteRecord;
        public event Action<RestoClipboardOperationInfo> BeforePasteRecord;
        public event Action<RestoClipboardOperationInfo> AfterCuttingRecord;
        public event Action<RestoClipboardOperationInfo> BeforeCuttingRecord;

        public RestoGridClipboard(GridView gridView)
        {
            this.gridView = gridView;
            ClipboardHandler = new RestoGridClipboardHandler();

            CilpboardDataFormer = new RestoGridClipboardDataFormer();
            ClipboardDataLoader = new RestoGridClipboardDataLoader();
        }

        public void CopyToClipboard()
        {
            CopyCutToClipBoard(RestoClipboardOperationType.Copy);
        }

        public void CutToClipBoard()
        {
            CopyCutToClipBoard(RestoClipboardOperationType.Cut);
        }

        private void CopyCutToClipBoard(RestoClipboardOperationType operationType)
        {
            if (gridView.DataSource == null)
                return;
            if (BeforeCopyToClipBoard != null)
            {
                var opInfo = new RestoClipboardOperationInfo(
                    operationType);
                BeforeCopyToClipBoard(opInfo);
                if (opInfo.Cancel)
                {
                    return;
                }
            }

            RestoClipboardData data;
            var grid = (RestoGrid)gridView.GridControl;
            try
            {                
                if (grid.CacheVisualStateDuringUpdate)
                {
                    ((RestoGridView)gridView).BeginDataUpdateWithCaching();
                }
                else
                {
                    gridView.BeginDataUpdate();  
                }                
                data = CilpboardDataFormer.FormClipboardData(operationType, this, gridView);
                ClipboardHandler.CopyToClipboard(data);
            }
            finally
            {
                if (grid.CacheVisualStateDuringUpdate)
                {
                    ((RestoGridView)gridView).EndDataUpdateWithCaching();
                }
                else
                {
                    gridView.EndDataUpdate();
                }                                
            }

            if (AfterCopyToClipBoard != null)
            {
                var dataInfo = new RestoClipboardOperationDataInfo(
                    operationType, data.ClipboardDataIndexes);
                AfterCopyToClipBoard(dataInfo);
            }

        }

        public void PasteFromClipBoard()
        {
            if (gridView.DataSource == null)
            {
                return;
            }
            if (BeforePasteFromClipBoard != null)
            {
                var opInfo = new RestoClipboardOperationInfo(RestoClipboardOperationType.Paste);
                BeforePasteFromClipBoard(opInfo);
                if (opInfo.Cancel)
                {
                    return;
                }
            }
            List<int> pastedIndexes;
            var grid = (RestoGrid)gridView.GridControl;
            try
            {
                if (grid.CacheVisualStateDuringUpdate)
                {
                    ((RestoGridView)gridView).BeginDataUpdateWithCaching();
                }
                else
                {
                    gridView.BeginDataUpdate();
                } 

                var data = ClipboardHandler.LoadFromClipboard();
                if (data == null)
                    return;
                pastedIndexes = ClipboardDataLoader.LoadData(data, this, gridView);                
            }
            finally
            {
                if (grid.CacheVisualStateDuringUpdate)
                {
                    ((RestoGridView)gridView).EndDataUpdateWithCaching();
                }
                else
                {
                    gridView.EndDataUpdate();
                }                                
            }
            if (AfterPasteFromClipBoard != null)
            {
                var dataInfo = new RestoClipboardOperationDataInfo(
                    RestoClipboardOperationType.Paste, pastedIndexes);
                AfterPasteFromClipBoard(dataInfo);
            }
        }

        /// <summary>
        /// Вызывает событие, которое генерируется перед вставкой объекта в Грид.
        /// </summary>        
        internal void BeforePasteObject(RestoClipboardOperationInfo data)
        {
            if (IsValidPastedData != null && !IsValidPastedData(data.Item))
            {
                data.Cancel = true;
                return;
            }

            if (BeforePasteRecord != null)
            {
                BeforePasteRecord(data);
            }
        }

        /// <summary>
        /// Вызывает событие, которое генерируется после вставки объекта в Грид.
        /// </summary>        
        internal void AfterPasteObject(object data)
        {
            if (AfterPasteRecord != null)
            {
                AfterPasteRecord(data);
            }            
        }

        /// <summary>
        /// Вызывает событие, которое генерируется перед вырезанием объекта из Грида.
        /// </summary>        
        internal void BeforeCuttingObject(RestoClipboardOperationInfo data)
        {
            if (BeforeCuttingRecord != null)
            {
                BeforeCuttingRecord(data);
            }
        }

        /// <summary>
        /// Вызывает событие, которое генерируется после вырезанием объекта из Грида.
        /// </summary>        
        internal void AfterCuttingObject(RestoClipboardOperationInfo data)
        {
            if (AfterCuttingRecord != null)
            {
                AfterCuttingRecord(data);
            }
        }
    }
}
