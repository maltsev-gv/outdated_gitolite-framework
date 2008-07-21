using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.XtraGrid.Views.Grid;
using System.Collections;
using Resto.Framework.Xml;
using System.Windows.Forms;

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
        private List<Dictionary<string, object>> dataSource = 
            new List<Dictionary<string, object>>();

        private GridView gridView = null;

        public GridView GridView
        {
            get { return gridView; }
            set { gridView = value; }
        }

        private IRestoClipboard clipboardHandler;

        public void setClipboardHandler(IRestoClipboard clipboardHandler)
        {
            this.clipboardHandler = clipboardHandler;
        }

        /*
        public IRestoClipboard ClipboardHandler
        {
            get { return clipboardHandler; }
            set { clipboardHandler = value; }
        }
         */ 

        private IRestoClipboardDataFormer cilpboardDataFormer;

        /*
        public IRestoClipboardDataFormer CilpboardDataFormer
        {
            get { return cilpboardDataFormer; }
            set { cilpboardDataFormer = value; }
        }
         */
        public void setClipboardDataFormer
            (IRestoClipboardDataFormer clipboardDataFormer)
        {
            this.cilpboardDataFormer = clipboardDataFormer;
        }
        private IRestoClipboardDataLoader clipboardDataLoader;

        public void setClipboardDataLoader(IRestoClipboardDataLoader 
            clipboardDataLoader)
        {
            this.clipboardDataLoader = clipboardDataLoader;
        }
        /*
        public IRestoClipboardDataLoader ClipboardDataLoader
        {
            get { return clipboardDataLoader; }
            set { clipboardDataLoader = value; }
        }
         */ 

        public Type InstanceType { get; set; }

        /// <summary>
        /// Событие, возникающее после полного копирования в у
        /// </summary>
        public event RestoClipboardDataOperationDelegate AfterCopyToClipBoard;
        public event RestoClipboardOperationDelegate BeforeCopyToClipBoard;
        public event RestoClipboardOperationDelegate BeforePasteFromClipBoard;
        public event RestoClipboardDataOperationDelegate AfterPasteFromClipBoard;
        public event RestoClipboardPasteRecordDelegate AfterPasteRecord;

        public RestoGridClipboard(GridView gridView,IRestoClipboard clipboardHandler,
            IRestoClipboardDataFormer cilpboardDataFormer,IRestoClipboardDataLoader clipBoardDataLoader)
        {
            this.gridView = gridView;
            this.clipboardHandler = clipboardHandler;
            this.cilpboardDataFormer = cilpboardDataFormer;
            this.clipboardDataLoader = clipBoardDataLoader;
            this.clipboardDataLoader.PasteRecord+=new RestoClipboardPasteRecordDelegate(clipboardDataLoader_PasteRecord);
        }

        public RestoGridClipboard(GridView gridView)
        {
            this.gridView = gridView;
            this.clipboardHandler = new RestoGridClipboardHandler();
            this.cilpboardDataFormer = new RestoGridClipboardDataFormer();
            this.clipboardDataLoader = new RestoGridClipboardDataLoader();
            this.clipboardDataLoader.PasteRecord += new RestoClipboardPasteRecordDelegate(clipboardDataLoader_PasteRecord);
        }

        void clipboardDataLoader_PasteRecord(object pastedRecord)
        {
            if (AfterPasteRecord != null)
                AfterPasteRecord(pastedRecord);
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
                RestoClipboardOperationInfo opInfo = new RestoClipboardOperationInfo(
                    operationType);
                BeforeCopyToClipBoard(opInfo);
                if (opInfo.Cancel)
                    return;
            }
            RestoClipboardData data = cilpboardDataFormer.FormClipboardData(operationType,gridView);
            clipboardHandler.CopyToClipboard(data);
            if (AfterCopyToClipBoard != null)
            {
                RestoClipboardOperationDataInfo dataInfo = new RestoClipboardOperationDataInfo(
                    operationType, data.ClipboardDataIndexes);
                AfterCopyToClipBoard(dataInfo);
            }

        }

        public void PasteFromClipBoard()
        {
            if (gridView.DataSource == null)
                return;
            if (BeforePasteFromClipBoard != null)
            {
                RestoClipboardOperationInfo opInfo = new RestoClipboardOperationInfo(RestoClipboardOperationType.Paste);
                BeforePasteFromClipBoard(opInfo);
                if (opInfo.Cancel)
                    return;
            }
            RestoClipboardData data = clipboardHandler.LoadFromClipboard();
            if (data == null)
                return;
            List<int> pasteDataIndexes = clipboardDataLoader.LoadData(data,gridView);
            if (AfterPasteFromClipBoard != null)
            {
                RestoClipboardOperationDataInfo dataInfo = new RestoClipboardOperationDataInfo(
                    RestoClipboardOperationType.Paste, pasteDataIndexes);
                AfterPasteFromClipBoard(dataInfo);
            }
        }
    }
}
