using System;
using System.IO;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraScheduler;
using DevExpress.XtraTreeList;
using JetBrains.Annotations;
using Resto.Framework.UI.Common.SplitContainterControl;
using log4net;
using Resto.Framework.Common;
using DragObjectDropEventArgs = DevExpress.XtraGrid.Views.Base.DragObjectDropEventArgs;

namespace Resto.Framework.UI.Common
{
    public delegate void DefaultLayoutCallback();

    public interface IBaseLayout
    {
        /// <summary>
        /// Гарантирует создание уникального имени layout файла,
        /// используется в тех случаях, когда несколько контролов имеют Parent-а с одним и тем же именем.
        /// </summary>
        string UniqueLayoutName { get; set; }
    }

    public abstract class BaseLayoutSaveHelper
    {
        #region Fields

        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(BaseLayoutSaveHelper));
        protected TreeList treeList;
        protected GridControl gridControl;
        protected PivotGridControl pivotControl;
        protected SplitContainerControl splitContainerControl;
        protected SchedulerControl schedulerControl;
        protected string savePath;
        protected bool ignoreEvent;

        #endregion Fields

        #region Constructors

        public BaseLayoutSaveHelper(Control control, string uniqueLayoutName)
            : this(control, null, uniqueLayoutName)
        {
        }

        public BaseLayoutSaveHelper(Control control, DefaultLayoutCallback layoutCallback, string uniqueLayoutName)
            : this(control, layoutCallback, true, uniqueLayoutName)
        {
        }

        public BaseLayoutSaveHelper(Control control, DefaultLayoutCallback layoutCallback, bool restore, string uniqueLayoutName)
        {
            LayoutName   = uniqueLayoutName;
            IsSaveLayout = true;

            BeforeInitInternal();
            if (control is GridControl)
            {
                Initialize(control as GridControl, layoutCallback, restore);
            }
            else if (control is PivotGridControl)
            {
                Initialize(control as PivotGridControl, layoutCallback, restore);
            }
            else if (control is TreeList)
            {
                Initialize(control as TreeList, layoutCallback, restore);
            }
            else if (control is SplitContainerControl)
            {
                Initialize(control as SplitContainerControl, layoutCallback, restore);
            }
            else if (control is SchedulerControl)
            {
                Initialize(control as SchedulerControl, layoutCallback, restore);
            }
            else
            {
                throw new RestoException("LayoutSaveHelper doesn't support type " + control.GetType());
            }
        }

        #endregion Constructors

        #region Properties

        public bool IsSaveLayout { get; set; }

        protected static ILog LOG
        {
            get { return logWrapper.Log; }
        }

        public string LayoutName { get; set; }

        protected abstract string SaveDir { get; }

        /// <summary>
        /// Возвращает суффикс для имени файла. Может использоваться в потомках для добавления специфики к имени файла.
        /// </summary>
        protected abstract string FileNameSpecificSuffix { get; }

        /// <summary>
        /// Суффикс, добавляемый к имени файла в зависимости от пользователя
        /// </summary>
        protected abstract string UserSpecificSuffix { get; }

        #endregion Properties

        #region Methods

        private void BeforeInitInternal()
        {
            CheckSavedLayouts();
        }

        protected virtual void CheckSavedLayouts()
        {
        }
        
        /// <summary>
        /// Метод для отписки контрола TreeList от обработчиков событий, вызывающих сохранение layout'а (нужно вызвать перед его финализацией).
        /// </summary>
        public void UnsubscribeTreeList()
        {
            treeList.ColumnWidthChanged -= ChangeStateHandler;
            treeList.ColumnChanged -= ChangeStateHandler;
            treeList.EndSorting -= ChangeStateHandler;
        }

        public void UnsubscribeSplitContainerControl()
        {
            splitContainerControl.SplitterPositionChanged -= ChangeStateHandler;
        }
        /// <summary>
        /// Чтение имени файла конфигурации Layout UI элемента
        /// </summary>
        /// <param name="controlName">Имя сохраняемого компонента</param>
        /// <param name="viewName">Имя вида сохраняемого компонента</param>
        /// <returns>Путь к файлу конфигурации компонента и вида</returns>
        protected string GetConfigFileName(string controlName, string viewName)
        {
            // Реализовано 2 формата имени файлов конфигурации
            // 
            // 1. layoutName$controlName$viewName_{culture}.xml
            // 2. layoutName$controlName$viewName$userLogin_{culture}.xml
            // 

            // Пример:
            // 1. UserListGrid$userGridControl$gVMain_ru-RU.xml
            //    UserListGrid$userGridControl$gVMain_ru-RU.xml 
            // 2. UserListGrid$userGridControl$gVMain$admin_ru-RU.xml
            //    UserListGrid$userGridControl$gVMain$director_ru-RU.xml 
            // 
            // 2-й формат добавлен по задаче RMS-30917

            var path = SaveDir + LayoutName + '$' + controlName;

            if (!string.IsNullOrEmpty(viewName))
            {
                path += '$' + viewName;
            }

            var path1 = path + FileNameSpecificSuffix + ".xml";
            var path2 = path;
            if (!string.IsNullOrEmpty(UserSpecificSuffix))
            {
                path2 += '$' + UserSpecificSuffix;
            }
            path2 += FileNameSpecificSuffix + ".xml";

            // Проверка существования файла конфигурации формата 2
            if (File.Exists(path2))
            {
                // Файл формата 2 существует. 
                return path2;
            }

            // Проверка существования файла конфигурации формата 1
            if (File.Exists(path1))
            {
                // Создание файла формата 2 на базе файла конфигурации формата 1
                File.Copy(path1, path2);
            }

            return path2;
        }

        private void Initialize(TreeList treeListParam, DefaultLayoutCallback layoutCallback, bool restore)
        {
            treeList = treeListParam;
            if (restore)
            {
                try
                {
                    LoadLayout();
                }
                catch (Exception)
                {
                    if (layoutCallback != null)
                        layoutCallback();
                }
            }
            treeList.ColumnWidthChanged += ChangeStateHandler;
            treeList.ColumnChanged += ChangeStateHandler;
            treeList.EndSorting += ChangeStateHandler;
        }

        private void Initialize(GridControl gridControlParam, DefaultLayoutCallback layoutCallback, bool restore)
        {
            gridControl = gridControlParam;
            if (!(gridControl.MainView is GridView))
            {
                throw new RestoException("LayoutSaveHelper cannot be used with non GridView views.");
            }
            
            foreach (BaseView baseView in gridControl.ViewCollection)
            {
                GridView gridView;
                if (baseView is GridView)
                {
                    gridView = baseView as GridView;
                }
                else
                {
                    continue;
                }

                if (restore)
                {
                    try
                    {
                        var filename = GetConfigFileName(gridControl.Name, gridView.Name);
                        RestoreViewLayout(gridView, filename);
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

        private void Initialize(PivotGridControl pivotControlParam, DefaultLayoutCallback layoutCallback, bool restore)
        {
            pivotControl = pivotControlParam;

            if (restore)
            {
                try
                {
                    LoadLayout();
                }
                catch (Exception)
                {
                    if (layoutCallback != null)
                        layoutCallback();
                }
            }
            pivotControl.FieldAreaChanged += ChangeStateHandler;
            pivotControl.FieldFilterChanged += ChangeStateHandler;
            pivotControl.Layout += ChangeStateHandler;
        }

        private void Initialize([NotNull] SplitContainerControl control,
                                [CanBeNull] DefaultLayoutCallback layoutCallback, bool restore)
        {
            splitContainerControl = control;

            if (restore)
            {
                try
                {
                    ignoreEvent = true;
                    var filename = GetConfigFileName(control.Name, "");
                    splitContainerControl.RestoreLayoutFromXml(filename);
                }
                catch (Exception e)
                {
                    LOG.Warn(e);
                    if (layoutCallback != null)
                        layoutCallback();
                }
                finally
                {
                    ignoreEvent = false;
                }
            }
            splitContainerControl.SplitterPositionChanged += ChangeStateHandler;
        }

        private void Initialize([NotNull] SchedulerControl control,
            [CanBeNull] DefaultLayoutCallback layoutCallback, bool restore)
        {
            schedulerControl = control;

            if (restore)
            {
                try
                {
                    LoadLayout();
                }
                catch (Exception e)
                {
                    LOG.Warn(e);
                    if (layoutCallback != null)
                    {
                        layoutCallback();
                    }
                }
            }
            // TODO RMS-40132: пока не понятно на какие события подписываться
        }

        public bool IgnoreEvent
        {
            get { return ignoreEvent; }
            set { ignoreEvent = value; }
        }

        protected abstract void RestoreViewLayout(ColumnView gridView, string fileName);

        public abstract void SaveLayout();
        public abstract void LoadLayout();
        public abstract bool SavedLayoutExists();

        void gridView_DragObjectDrop(object sender, DragObjectDropEventArgs e)
        {
            SaveLayout();
        }

        private void ChangeStateHandler(object sender, EventArgs e)
        {
            SaveLayout();
        }

        #endregion Methods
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
        private string caption;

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

        public ColumnInfo(int width, ColumnSortMode sortMode, bool visible, string name, int visibleIndex,
                  ColumnSortOrder sortingOrder, int sortingIndex, int groupingIndex, string caption)
            : this(width, sortMode, visible, name, visibleIndex, sortingOrder, sortingIndex, groupingIndex)
        {
            this.caption = caption;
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

        public string Caption
        {
            get { return caption; }
            set { caption = value; }
        }
    }

}