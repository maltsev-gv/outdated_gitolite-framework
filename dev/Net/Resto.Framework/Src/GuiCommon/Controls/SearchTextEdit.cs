using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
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
        private readonly EventHandler ActiveFilter_ChangedEventHandler = null;
        private readonly GridColumn gridColumn = new GridColumn();

        private readonly List<char> redirectToGridKeyChars = new List<char>(new char[] {(char) 13});

        private readonly List<Keys> redirectToGridKeyCodes =
            new List<Keys>(new Keys[] {Keys.Enter, Keys.Up, Keys.Down, Keys.PageUp, Keys.PageDown});

        private readonly List<string> searchFieldNames = new List<string>();

        private readonly EventHandler textChangedEventHandler = null;
        private GridControl grid = null;

        #region Constructors

        public SearchTextEdit()
        {
            InitializeComponent();

            ActiveFilter_ChangedEventHandler = ActiveFilter_Changed;

            textChangedEventHandler = SearchTextEdit_TextChanged;

            TextChanged += textChangedEventHandler;
            KeyDown += SearchTextEdit_KeyDown;
            KeyUp += SearchTextEdit_KeyUp;
            KeyPress += SearchTextEdit_KeyPress;

            ParentChanged += new EventHandler(SearchTextEdit_ParentChanged);
        }

        private void SearchTextEdit_ParentChanged(object sender, EventArgs e)
        {
            ShortcutHelper.SubscribeControl(this, delegate { Focus(); }, SearchTextEdit_ParentChanged, (Keys.Control | Keys.F));
        }

        #endregion

        #region Implementation

        private void InitGrid()
        {
            if (null == grid || null == grid.Views)
            {
                return;
            }

            grid.FocusedViewChanged += grid_FocusedViewChanged;
            grid.DataSourceChanged += grid_DataSourceChanged;
            AllowHandleGridKeyPress = true;

            foreach (BaseView v in grid.Views)
            {
                if (v is GridView)
                {
                    ((GridView) v).ActiveFilter.Changed += ActiveFilter_ChangedEventHandler;
                }
            }
        }

        public void SetFilter()
        {
            if (null == grid || null == grid.MainView)
            {
                return;
            }

            GridView mainView = (grid.MainView as GridView);

            if (null == mainView)
            {
                return;
            }

            SetFilter(mainView.ActiveFilter);
            mainView.RefreshData();
        }

        private void SetFilter(ViewFilter filter)
        {
            if (null == filter || null == searchFieldNames)
            {
                return;
            }

            filter.Changed -= ActiveFilter_ChangedEventHandler;
            try
            {
                filter.BeginUpdate();

                try
                {
                    filter.Remove(gridColumn);

                    if (Text != String.Empty && searchFieldNames.Count > 0)
                    {
                        string searchStr = GetSearchString();
                        filter.Add(new ViewColumnFilterInfo(gridColumn, new ColumnFilterInfo(searchStr)));
                    }
                }
                finally
                {
                    filter.EndUpdate();
                }

                if ((Text != String.Empty) && (0 == grid.MainView.DataRowCount))
                {
                    BackColor = GuiUtil.ErrorBackColor;
                }
                else
                {
                    BackColor = SystemColors.Window;
                }
            }
            finally
            {
                filter.Changed += ActiveFilter_ChangedEventHandler;
            }
        }

        private string GetSearchString()
        {
            if (searchFieldNames.Count < 1)
            {
                return String.Empty;
            }

            string formatStr = "([{0}] LIKE '%{1}%')";
            string search = String.Format(formatStr, searchFieldNames[0], Text);

            for (int i = 1; i < searchFieldNames.Count; i++)
            {
                search += " OR " + String.Format(formatStr, searchFieldNames[i], Text);
            }

            return search;
        }

        private void InvokeGridMember(string name, EventArgs e)
        {
            if (null == grid)
            {
                return;
            }

            grid.GetType().InvokeMember(
                name,
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.InvokeMethod,
                null,
                grid,
                new Object[] {e}
                );
        }

        #endregion

        #region Event Handlers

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
            ViewFilter filter = (sender as ViewFilter);
            if (null == filter || !Visible)
            {
                return;
            }

            //
            // если фильтр убит извне - восстановить
            //
            if (null == filter[gridColumn] && (!filter.IsEmpty || filter.Count == 0))
            {
                SetFilter(filter);
            }
        }

        private void SearchTextEdit_TextChanged(object sender, EventArgs e)
        {
            TextChanged -= textChangedEventHandler;

            try
            {
                if (Text.TrimStart() == String.Empty)
                {
                    Text = String.Empty;
                    Refresh();
                }

                SetFilter();
            }
            finally
            {
                TextChanged += textChangedEventHandler;
            }
        }

        private void SearchTextEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Text = String.Empty;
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
        public List<string> SearchFieldNames
        {
            get { return searchFieldNames; }
        }

        public bool AllowHandleGridKeyPress
        {
            set
            {          
                if(value)
                {
                    grid.KeyPress += grid_KeyPress;
                }
                else
                {
                    grid.KeyPress -= grid_KeyPress;
                }                
            }
        }
        #endregion

        #region Public Methods

        public void Init()
        {
            InitGrid();
        }

        public void Add(string fieldName)
        {
            if (fieldName.Length < 1 ||
                searchFieldNames.Contains(fieldName))
            {
                return;
            }

            searchFieldNames.Add(fieldName);
        }

        public void Add(GridColumn column)
        {
            if (null != column)
                Add(column.FieldName);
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
