using System;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTreeList;
using log4net;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    public delegate void DefaultLayoutCallback();

    public abstract class BaseLayoutSaveHelper
    {
        protected TreeList treeList;
        protected GridControl gridControl;
        protected abstract string SaveDir { get; }
        protected string savePath;
        protected bool ignoreEvent = false;

        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(BaseLayoutSaveHelper));
        protected static ILog LOG
        {
            get { return logWrapper.Log; }
        }
        #region Constructors
        public BaseLayoutSaveHelper(Control control)
            : this(control, null)
        {
        }

        public BaseLayoutSaveHelper(Control control, DefaultLayoutCallback layoutCallback)
            : this(control, layoutCallback, true)
        {
        }

        public BaseLayoutSaveHelper(Control control, DefaultLayoutCallback layoutCallback, bool restore)
        {
            BeforeInitInternal();
            if (control is GridControl)
                Initialize(control as GridControl, layoutCallback, restore);
            else if (control is TreeList)
                Initialize(control as TreeList, layoutCallback, restore);
            else
                throw new RestoException("LayoutSaveHelper doesn't support type " + control.GetType());
        }
        #endregion

        private void BeforeInitInternal()
        {
            CheckSavedLayouts();
        }

        protected virtual void CheckSavedLayouts()
        {            
        }

        private void Initialize(TreeList treeListParam, DefaultLayoutCallback layoutCallback, bool restore)
        {
            treeList = treeListParam;
            treeList.ColumnWidthChanged += ChangeStateHandler;
            treeList.ColumnChanged += ChangeStateHandler;
            treeList.EndSorting += ChangeStateHandler;
            savePath = SaveDir + treeList.Parent.Name + '$' + treeList.Name + ".xml";
            if (restore)
            {
                try
                {
                    treeList.RestoreLayoutFromXml(savePath);
                }
                catch (Exception)
                {
                    if (layoutCallback != null)
                        layoutCallback();
                }
            }
        }

        private void Initialize(GridControl gridControlParam, DefaultLayoutCallback layoutCallback, bool restore)
        {
            gridControl = gridControlParam;
            if (!(gridControl.MainView is GridView))
                throw new RestoException("LayoutSaveHelper cannot be used with non GridView views.");
            savePath = SaveDir + (gridControl.Parent != null ? gridControl.Parent.Name : "") + '$' + gridControl.Name + '$';
            foreach (BaseView baseView in gridControl.ViewCollection)
            {
                GridView gridView;
                if (baseView is GridView) gridView = baseView as GridView;
                else continue;

                if (restore)
                {
                    try
                    {
                        RestoreViewLayout(gridView, savePath + gridView.Name + ".xml");
                    }
                    catch (Exception)
                    {
                        if (layoutCallback != null)
                            layoutCallback();
                    }
                }
                gridView.ColumnWidthChanged += ChangeStateHandler;
                gridView.ColumnChanged += ChangeStateHandler;
                gridView.DragObjectDrop += gridView_DragObjectDrop;
                gridView.EndGrouping += ChangeStateHandler;
                gridView.EndSorting += ChangeStateHandler;
                gridView.Layout += ChangeStateHandler;
            }

        }

        public bool IgnoreEvent
        {
            get { return ignoreEvent; }
            set { ignoreEvent = value; }
        }

        protected abstract void RestoreViewLayout(ColumnView gridView, string fileName);

        public abstract void SaveLayout();

        void gridView_DragObjectDrop(object sender, DevExpress.XtraGrid.Views.Base.DragObjectDropEventArgs e)
        {
            SaveLayout();
        }
        
        private void ChangeStateHandler(object sender, EventArgs e)
        {
            SaveLayout();
        }
       
    }

    public class ColumnInfo
    {
        private int width;
        private ColumnSortMode sortMode = ColumnSortMode.Default;
        private bool visible = true;
        private string name = "";
        private int visibleIndex;
        private ColumnSortOrder sortingOrder = ColumnSortOrder.None;
        private int sortingIndex = -1;
        private int groupingIndex = -1;

        public ColumnInfo()
        {
        }

        public ColumnInfo(int width, ColumnSortMode sortMode, bool visible, string name, int visibleIndex,
                          ColumnSortOrder sortingOrder, int sortingIndex, int groupingIndex)
        {
            this.width = width;
            this.sortMode = sortMode;
            this.visible = visible;
            this.name = name;
            this.visibleIndex = visibleIndex;
            this.sortingOrder = sortingOrder;
            this.sortingIndex = sortingIndex;
            this.groupingIndex = groupingIndex;
        }

        public int Width
        {
            get { return width; }
            set { width = value; }
        }

        public ColumnSortMode SortMode
        {
            get { return sortMode; }
            set { sortMode = value; }
        }

        public bool Visible
        {
            get { return visible; }
            set { visible = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int VisibleIndex
        {
            get { return visibleIndex; }
            set { visibleIndex = value; }
        }

        public ColumnSortOrder SortingOrder
        {
            get { return sortingOrder; }
            set { sortingOrder = value; }
        }

        public int SortingIndex
        {
            get { return sortingIndex; }
            set { sortingIndex = value; }
        }

        public int GroupingIndex
        {
            get { return groupingIndex; }
            set { groupingIndex = value; }
        }
    }

}