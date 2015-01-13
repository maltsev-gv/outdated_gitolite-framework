using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    public partial class SearchTextEdit : RestoTextEdit
    {
        #region Fields

        /// <summary>
        /// Интервал (задержка) между последним нажатием клавиши в поле ввода и применением введенного текста в качестве фильтра.
        /// </summary>
        private const int DefaultRefreshTimeout = 700;

        private readonly EventHandler activeFilterChangedEventHandler;

        private readonly EventHandler textChangedEventHandler;

        private readonly GridColumn gridColumn = new GridColumn();

        private readonly IEnumerable<char> redirectToGridKeyChars = new List<char> { (char)13 };

        private readonly IEnumerable<Keys> redirectToGridKeyCodes = new List<Keys> { Keys.Enter, Keys.Up, Keys.Down, Keys.PageUp, Keys.PageDown };

        private readonly IList<string> searchFieldNames = new List<string>();

        private GridControl grid;

        private readonly Timer refreshTimer = new Timer { Enabled = false, Interval = DefaultRefreshTimeout };

        #endregion

        #region Constructors

        public SearchTextEdit()
        {
            InitializeComponent();

            activeFilterChangedEventHandler = ActiveFilter_Changed;

            textChangedEventHandler = SearchTextEdit_TextChanged;

            TextChanged += textChangedEventHandler;
            KeyDown += SearchTextEdit_KeyDown;
            KeyUp += SearchTextEdit_KeyUp;
            KeyPress += SearchTextEdit_KeyPress;

            ParentChanged += SearchTextEdit_ParentChanged;

            refreshTimer.Tick += RefreshTimer_Expired;
        }

        #endregion

        #region Implementation

        private void InitGrid()
        {
            if (grid == null || grid.Views == null)
            {
                return;
            }

            grid.FocusedViewChanged += grid_FocusedViewChanged;
            grid.DataSourceChanged += grid_DataSourceChanged;
            AllowHandleGridKeyPress = true;

            foreach (var view in grid.Views)
            {
                var gridView = view as GridView;
                if (gridView != null)
                {
                    gridView.ActiveFilter.Changed += activeFilterChangedEventHandler;
                }
            }
        }

        public void SetFilter()
        {
            if (grid == null || grid.MainView == null)
            {
                return;
            }

            var mainView = grid.MainView as GridView;
            if (mainView == null)
            {
                return;
            }

            // Сохранять лейаут грида каждый раз при установке фильтра не нужно
            bool save = DisableGridLayoutSaving();
            try
            {
                SetFilter(mainView.ActiveFilter);
                mainView.RefreshData();
            }
            finally
            {
                RestoreGridLayoutSaving(save);
            }
        }

        private bool DisableGridLayoutSaving()
        {
            var restoGrid = grid as RestoGrid;
            if (restoGrid == null)
            {
                return false;
            }

            bool save = restoGrid.SaveLayout;
            restoGrid.SaveLayout = false;
            return save;
        }

        private void RestoreGridLayoutSaving(bool save)
        {
            var restoGrid = grid as RestoGrid;
            if (restoGrid != null)
            {
                restoGrid.SaveLayout = save;
            }
        }

        private void SetFilter(ViewFilter filter)
        {
            if (filter == null)
            {
                return;
            }

            filter.Changed -= activeFilterChangedEventHandler;
            try
            {
                filter.BeginUpdate();
                try
                {
                    filter.Remove(gridColumn);

                    if (!string.IsNullOrEmpty(Text) && searchFieldNames.Any())
                    {
                        var searchStr = GetSearchString();
                        filter.Add(new ViewColumnFilterInfo(gridColumn, new ColumnFilterInfo(searchStr)));
                    }
                }
                finally
                {
                    filter.EndUpdate();
                }

                BackColor = !string.IsNullOrEmpty(Text) && grid.MainView.DataRowCount == 0
                    ? GuiUtil.ErrorBackColor
                    : SystemColors.Window;
            }
            finally
            {
                filter.Changed += activeFilterChangedEventHandler;
            }
        }

        private string GetSearchString()
        {
            return searchFieldNames.Any()
                ? string.Join(" OR ", searchFieldNames.Select(fieldName => string.Format("([{0}] LIKE '%{1}%')", fieldName, GridUtils.FormatToLikeFilter(Text))))
                : string.Empty;
        }

        private void InvokeGridMember(string name, EventArgs e)
        {
            if (grid == null)
            {
                return;
            }

            grid.GetType().InvokeMember(
                name,
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.InvokeMethod,
                null,
                grid,
                new object[] { e }
                );
        }

        #endregion

        #region Event Handlers

        private void SearchTextEdit_ParentChanged(object sender, EventArgs e)
        {
            ShortcutHelper.SubscribeControl(this, () => Focus(), SearchTextEdit_ParentChanged, (Keys.Control | Keys.F));
        }

        private void grid_FocusedViewChanged(object sender, ViewFocusEventArgs e)
        {
            SetFilter();
        }

        private void grid_DataSourceChanged(object sender, EventArgs e)
        {
            SetFilter();
        }

        private void grid_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 27)
            {
                Text = String.Empty;
            }
            else if (e.KeyChar == '\b' && Text.Length > 0)
            {
                Text = Text.Remove(Text.Length - 1);
            }
            else if (Char.IsLetter(e.KeyChar) || Char.IsDigit(e.KeyChar) || e.KeyChar == ' ')
            {
                Text += e.KeyChar;
            }
        }

        private void ActiveFilter_Changed(object sender, EventArgs e)
        {
            var filter = sender as ViewFilter;
            if (filter == null || !Visible)
            {
                return;
            }

            // если фильтр убит извне - восстановить
            if (filter[gridColumn] == null && (!filter.IsEmpty || filter.Count == 0))
            {
                SetFilter(filter);
            }
        }

        private void SearchTextEdit_TextChanged(object sender, EventArgs e)
        {
            TextChanged -= textChangedEventHandler;

            try
            {
                if (string.IsNullOrEmpty(Text.TrimStart()))
                {
                    Text = string.Empty;
                    Refresh();
                }

                RestartRefreshTimer();
            }
            finally
            {
                TextChanged += textChangedEventHandler;
            }
        }

        private void RestartRefreshTimer()
        {
            refreshTimer.Stop();
            refreshTimer.Start();
        }

        private void SearchTextEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Text = string.Empty;
            }
            else if (redirectToGridKeyCodes.Contains(e.KeyCode))
            {
                InvokeGridMember("OnKeyDown", e);
                e.Handled = true;
            }
        }

        private void SearchTextEdit_KeyUp(object sender, KeyEventArgs e)
        {
            if (redirectToGridKeyCodes.Contains(e.KeyCode))
            {
                InvokeGridMember("OnKeyUp", e);
                e.Handled = true;
            }
        }

        private void SearchTextEdit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (redirectToGridKeyChars.Contains(e.KeyChar))
            {
                InvokeGridMember("OnKeyPress", e);
                e.Handled = true;
            }
        }

        private void RefreshTimer_Expired(object sender, EventArgs e)
        {
            refreshTimer.Stop();
            SetFilter();
        }

        #endregion

        #region Public Properties

        [DefaultValue(null)]
        public GridControl Grid
        {
            get { return grid; }
            set
            {
                grid = value;
                InitGrid();
            }
        }

        [DefaultValue(null)]
        public IList<string> SearchFieldNames
        {
            get { return searchFieldNames; }
        }

        public bool AllowHandleGridKeyPress
        {
            set
            {
                if (value)
                {
                    grid.KeyPress += grid_KeyPress;
                }
                else
                {
                    grid.KeyPress -= grid_KeyPress;
                }
            }
        }

        [DefaultValue(DefaultRefreshTimeout)]
        public int RefreshTimeout
        {
            get { return refreshTimer.Interval; }
            set { refreshTimer.Interval = value; }
        }

        #endregion

        #region Public Methods

        public void Init()
        {
            InitGrid();
        }

        public void Add(string fieldName)
        {
            if (string.IsNullOrEmpty(fieldName) || searchFieldNames.Contains(fieldName))
            {
                return;
            }

            searchFieldNames.Add(fieldName);
        }

        public void Add(GridColumn column)
        {
            if (column != null)
            {
                Add(column.FieldName);
            }
        }

        public void Remove(string fieldName)
        {
            searchFieldNames.Remove(fieldName);
        }

        public void Remove(GridColumn column)
        {
            Remove(column.FieldName);
        }

        public void RemoveAll()
        {
            searchFieldNames.Clear();
        }

        #endregion
    }
}
