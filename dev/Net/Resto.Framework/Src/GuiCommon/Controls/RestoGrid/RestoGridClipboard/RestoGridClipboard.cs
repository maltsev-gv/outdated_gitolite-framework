using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.XtraGrid.Views.Grid;
using System.Collections;
using Resto.Framework.Xml;
using System.Windows.Forms;
using System.Linq;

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

        public event RestoClipboardDataOperationDelegate AfterCopyToClipBoard;
        public event RestoClipboardOperationDelegate BeforeCopyToClipBoard;
        //public event Action<RestoClipboardOperationInfo> BeforeCopyToClipBoard;
        public event RestoClipboardOperationDelegate BeforePasteFromClipBoard;
        public event RestoClipboardDataOperationDelegate AfterPasteFromClipBoard;
        public event RestoClipboardPasteRecordDelegate AfterPasteRecord;

        public RestoGridClipboard(GridView gridView, IRestoClipboard clipboardHandler,
            IRestoClipboardDataFormer cilpboardDataFormer, IRestoClipboardDataLoader clipBoardDataLoader)
        {
            this.gridView = gridView;
            this.ClipboardHandler = clipboardHandler;
            this.CilpboardDataFormer = cilpboardDataFormer;
            this.ClipboardDataLoader = clipBoardDataLoader;
            this.ClipboardDataLoader.PasteRecord +=
                new RestoClipboardPasteRecordDelegate(clipboardDataLoader_PasteRecord);
        }

        public RestoGridClipboard(GridView gridView)
        {
            this.gridView = gridView;
            this.ClipboardHandler = new RestoGridClipboardHandler();
            this.CilpboardDataFormer = new RestoGridClipboardDataFormer();
            this.ClipboardDataLoader = new RestoGridClipboardDataLoader();
            this.ClipboardDataLoader.PasteRecord += new RestoClipboardPasteRecordDelegate(clipboardDataLoader_PasteRecord);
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
            RestoClipboardData data = CilpboardDataFormer.FormClipboardData(operationType,gridView);
            ClipboardHandler.CopyToClipboard(data);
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
            RestoClipboardData data = ClipboardHandler.LoadFromClipboard();
            if (data == null)
                return;
            List<int> pasteDataIndexes = ClipboardDataLoader.LoadData(data, gridView);
            if (AfterPasteFromClipBoard != null)
            {
                RestoClipboardOperationDataInfo dataInfo = new RestoClipboardOperationDataInfo(
                    RestoClipboardOperationType.Paste, pasteDataIndexes);
                AfterPasteFromClipBoard(dataInfo);
            }
        }
    }
}
