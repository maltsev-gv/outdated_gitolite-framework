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
        public event RestoClipboardOperationDelegate BeforePasteFromClipBoard;
        public event RestoClipboardDataOperationDelegate AfterPasteFromClipBoard;
        public event RestoClipboardPasteRecordDelegate AfterPasteRecord;
        public event Action<object> BeforePasteRecord;

        public RestoGridClipboard(GridView gridView)
        {
            this.gridView = gridView;
            this.ClipboardHandler = new RestoGridClipboardHandler();
            this.CilpboardDataFormer = new RestoGridClipboardDataFormer();
            this.ClipboardDataLoader = new RestoGridClipboardDataLoader();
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
                {
                    return;
                }
            }

            RestoClipboardData data;
            try
            {
                gridView.BeginDataUpdate();
                data = CilpboardDataFormer.FormClipboardData(operationType, gridView);
                ClipboardHandler.CopyToClipboard(data);
            }
            finally
            {
                gridView.EndDataUpdate();
            }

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
            {
                return;
            }
            if (BeforePasteFromClipBoard != null)
            {
                RestoClipboardOperationInfo opInfo = new RestoClipboardOperationInfo(RestoClipboardOperationType.Paste);
                BeforePasteFromClipBoard(opInfo);
                if (opInfo.Cancel)
                {
                    return;
                }
            }
            List<int> pastedIndexes;
            List<object> pasteData;
            try
            {
                gridView.BeginDataUpdate();
                RestoClipboardData data = ClipboardHandler.LoadFromClipboard();
                if (data == null)
                    return;
                pasteData = ClipboardDataLoader.LoadData(data, gridView);
                pastedIndexes = PasteData(pasteData);
            }
            finally
            {
                gridView.EndDataUpdate();
            }
            if (AfterPasteFromClipBoard != null)
            {
                RestoClipboardOperationDataInfo dataInfo = new RestoClipboardOperationDataInfo(
                    RestoClipboardOperationType.Paste, pastedIndexes);
                AfterPasteFromClipBoard(dataInfo);
            }
        }

        private List<int> PasteData(List<object> pastedRecords)
        {
            List<int> result = new List<int>();
            int fRowIndex = gridView.FocusedRowHandle;
            if (fRowIndex < 0)
                fRowIndex = 0;
            IList dataSource = gridView.DataSource as IList;
            foreach (object data in pastedRecords)
            {
                if (BeforePasteRecord != null)
                {
                    BeforePasteRecord(data);
                }
                dataSource.Insert(fRowIndex, data);
                fRowIndex++;
                int ind = dataSource.IndexOf(data);
                if (ind > -1)
                {
                    result.Add(ind);
                }
                if (AfterPasteRecord != null)
                {
                    AfterPasteRecord(data);
                }
            }
            return result;
        }
    }
}
