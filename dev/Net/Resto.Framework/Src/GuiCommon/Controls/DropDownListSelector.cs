using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Resto.Framework.Common;
using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common
{
    public delegate void SelectionChanged();

    public delegate void Closed();

    public delegate void Closing(IList selectedData, ClosingDropDownListSelectorArgs arg);

    public partial class DropDownListSelector : XtraUserControl, IChangeable
    {
        private readonly List<object> _data = new List<object>();
        private readonly List<object> _selectedData = new List<object>();
        private readonly ToolStripItem chooseAllMenuItem;
        private readonly ToolStripItem chooseNoneMenuItem;
        private readonly ToolStripItem closeMenuItem;
        private ToStringHandler _buttonCaptionHandler;
        private ToStringHandler _listCaptionHandler;
        private string caption = String.Empty;
        private string visibleCaption = String.Empty;
        private bool isNeedSelectAll = true;

        public bool NeedCheckAll { get; set; }

        /// <summary> 
        /// Required designer variable.
        /// </summary>
        public DropDownListSelector()
        {
            // This call is required by the Windows.Forms Form Designer.
            InitializeComponent();

            _buttonCaptionHandler = delegate(object o) { return o.ToString(); };
            _listCaptionHandler = delegate(object o) { return o.ToString(); };

            closeMenuItem =
                new ToolStripMenuItem("Закрыть", null,
                                      delegate { Menu.Close(ToolStripDropDownCloseReason.CloseCalled); });
            chooseAllMenuItem = new ToolStripMenuItem("Выбрать все", null);
            chooseNoneMenuItem = new ToolStripMenuItem("Очистить все", null);

            chooseAllMenuItem.Click += new EventHandler(chooseAllMenuItem_Click);
            chooseNoneMenuItem.Click += chooseNoneMenuItem_Click;
            OnSelectionChanged += DropDownListSelector_OnSelectionChanged;
            Button.ShowToolTips = true;

            Menu.Closed += Menu_Closed;
            Menu.Opened += Menu_Opened;
            Menu.Closing += Menu_Closing;
        }

        void chooseAllMenuItem_Click(object sender, EventArgs e)
        {
            SuspendLayout();
            Menu.SuspendLayout();
            selectAll();
            Menu.ResumeLayout();
            ResumeLayout();
        }

        public DropDownListSelector(IList data)
            : this()
        {
            // TODO: Add any initialization after the InitForm call
            Data.Add(data);
            FillList();
        }

        [Localizable(true)]
        public string Caption
        {
            get { return caption; }
            set
            {
                Button.ToolTip = value;
                Button.Text = value;
                caption = value;
            }
        }

        [DefaultValue(null)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IList SelectedData
        {
            get { return _selectedData; }
            set
            {
                _selectedData.Clear();
                if (value != null)
                {
                    foreach (object o in value)
                    {
                        if (o != null)
                        {
                            _selectedData.Add(o);
                        }
                    }
                    FillList();
                    if (OnSelectionChanged != null)
                    {
                        OnSelectionChanged();
                    }
                }
            }
        }

        [DefaultValue(null)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IList Data
        {
            get { return _data; }
            set
            {
                _data.Clear();
                if (value != null)
                {
                    foreach (object o in value)
                    {
                        _data.Add(o);
                    }
                    FillList();
                }
            }
        }

        [DefaultValue(null)]
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ToStringHandler ButtonCaptionHandler
        {
            get { return _buttonCaptionHandler; }
            set
            {
                _buttonCaptionHandler = value;
                FillList();
            }
        }

        [DefaultValue(null)]
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ToStringHandler ListCaptionHandler
        {
            get { return _listCaptionHandler; }
            set
            {
                _listCaptionHandler = value;
                FillList();
            }
        }

        public bool IsNeedSelectAll
        {
            get { return isNeedSelectAll; }
            set { isNeedSelectAll = value; }
        }

        #region IChangeable Members

        public event EventHandler Changed;

        #endregion

        public event SelectionChanged OnSelectionChanged;
        public event Closed OnClosed;
        public event Closing OnClosing;

        private void Menu_Opened(object sender, EventArgs e)
        {
            Button.Image = Resources.Up;
            UpdateCaption();
        }

        private void Menu_Closed(object sender, ToolStripDropDownClosedEventArgs e)
        {
            Button.Image = Resources.Down;
            UpdateCaption();
            if (OnClosed != null)
            {
                OnClosed();
            }
        }

        private void chooseNoneMenuItem_Click(object sender, EventArgs e)
        {
            foreach (object o in Menu.Items)
            {
                ToolStripMenuItem item = o as ToolStripMenuItem;
                if (item == null || !_data.Contains(item.Tag) || !_selectedData.Contains(item.Tag))
                {
                    continue;
                }

                _selectedData.Remove(item.Tag);
                item.Checked = false;
            }
            if (OnSelectionChanged != null)
            {
                OnSelectionChanged();
            }
        }

        public bool IsAllItemsSelected()
        {
            if (_data.Count == 0) return false;
            foreach (object o in _data)
            {
                if (!_selectedData.Contains(o))
                {
                    return false;
                }
            }
            return true;
        }

        public bool NoItemsSelected()
        {
            return (_selectedData.Count < 1);
        }

        private void DropDownListSelector_OnSelectionChanged()
        {
            UpdateCaption();
            if (Changed != null)
            {
                Changed(this, new EventArgs());
            }
        }

        private void UpdateCaption()
        {
            Button.ToolTip = String.Empty;
            visibleCaption = "";
            foreach (object o in _selectedData)
            {
                Button.ToolTip += Button.ToolTip != String.Empty ? ", " : String.Empty;
                Button.ToolTip += _buttonCaptionHandler(o);
                visibleCaption += visibleCaption != String.Empty ? ", " : String.Empty;
                visibleCaption += _buttonCaptionHandler(o);
            }
            if (_selectedData.Count > 0)
            {
                // если оптимальный размер текста больше размера кнопки, то добавляется "окончание"
                Button.Text = visibleCaption;
                string str = (Button.CalcBestFit(Button.CreateGraphics()).Width > Button.Size.Width) ? string.Format("...({0})", _selectedData.Count) : string.Empty;
                visibleCaption += str;                
                
                int n = visibleCaption.Length - str.Length;
                // если оптимальный размер текста больше размера кнопки, то текст уменьшается
                while (Button.CalcBestFit(Button.CreateGraphics()).Width > Button.Size.Width && n > 0)
                {
                    // удаляется один символ из строки
                    visibleCaption = visibleCaption.Remove(n - 1, visibleCaption.Length > 0 ? 1:0);
                    Button.Text = visibleCaption;
                    n--;                    
                }
            }
            else
            {
                visibleCaption = Caption;
            }

            if (IsAllItemsSelected())
            {
                visibleCaption = "Все";
            }
            
            Button.Text = (Menu.Visible) ? "Закрыть" : visibleCaption;
            
        }

        public List<T> GetSelectedData<T>()
        {
            List<T> list = new List<T>();
            foreach (object o in _selectedData)
            {
                if (o is T)
                {
                    list.Add((T)o);
                }
            }
            return list;
        }

        private void FillList()
        {
            Menu.Items.Clear();
            Menu.Items.Add(chooseAllMenuItem);
            Menu.Items.Add(chooseNoneMenuItem);
            ToolStripSeparator toolStripSeparator2 = new ToolStripSeparator();
            Menu.Items.Add(toolStripSeparator2);
            foreach (object o in _data)
            {
                ToolStripMenuItem item;
                item = new ToolStripMenuItem(_listCaptionHandler(o));
                item.Click += item_Click;
                item.Tag = o;
                item.Text = _listCaptionHandler(o);
                Menu.Items.Add(item);

                item.Checked = _selectedData.Contains(o);
            }
            ToolStripSeparator toolStripSeparator1 = new ToolStripSeparator();
            Menu.Items.Add(toolStripSeparator1);
            Menu.Items.Add(closeMenuItem);
        }

        private void item_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            if (item == null)
            {
                return;
            }

            if (item.Checked)
            {
                _selectedData.Remove(item.Tag);
            }
            else
            {
                _selectedData.Add(item.Tag);
            }
            item.Checked = !item.Checked;
            if (OnSelectionChanged != null)
            {
                OnSelectionChanged();
            }
        }

        private void selectAll()
        {
            foreach (object o in Menu.Items)
            {
                ToolStripMenuItem item = o as ToolStripMenuItem;

                if (item == null || !_data.Contains(item.Tag) || _selectedData.Contains(item.Tag))
                {
                    continue;
                }
                _selectedData.Add(item.Tag);
                item.Checked = true;
            }
            if (OnSelectionChanged != null)
            {
                OnSelectionChanged();
            }
        }

        private void defaultsMenuItem_Click(object sender, EventArgs e)
        {
            SuspendLayout();
            Menu.SuspendLayout();
            if (isNeedSelectAll)
            {
                selectAll();
            }
            Menu.ResumeLayout();
            ResumeLayout();
        }

        private void Button_Click(object sender, EventArgs e)
        {
            if (Menu.Visible)
            {
                Menu.Close(ToolStripDropDownCloseReason.CloseCalled);
            }
            else
            {
                Menu.Show(this, 0, Height + 1);
            }
        }

        private void Menu_Closing(object sender, ToolStripDropDownClosingEventArgs e)
        {
            if (e.CloseReason == ToolStripDropDownCloseReason.ItemClicked)
            {
                e.Cancel = true;
            }

            if ((e.CloseReason == ToolStripDropDownCloseReason.AppClicked ||
                 e.CloseReason == ToolStripDropDownCloseReason.AppFocusChange) &&
                Button.Bounds.Contains(PointToClient(Cursor.Position)))
            {
                e.Cancel = true;
            }

            if (!e.Cancel)
            {
                if (_selectedData.Count == 0)
                {
                    defaultsMenuItem_Click(this, EventArgs.Empty);
                }
                if (OnClosing != null)
                {
                    ClosingDropDownListSelectorArgs arg = new ClosingDropDownListSelectorArgs();
                    arg.Cancel = false;
                    OnClosing(_selectedData, arg);
                    if (arg.Cancel)
                    {
                        e.Cancel = true;
                    }
                }
            }
        }

        public void ShowMenu()
        {
            Button.PerformClick();
        }
    }

    public class ClosingDropDownListSelectorArgs : EventArgs
    {
        public bool Cancel;
    }
}