using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Resto.Framework.Common;
using Resto.Framework.GuiCommon.Controls;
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
            InitializeComponent();

            _buttonCaptionHandler = delegate(object o) { return o.ToString(); };
            _listCaptionHandler = delegate(object o) { return o.ToString(); };

            closeMenuItem =
                new ToolStripMenuItem(Resources.CloseAction, null,
                                      (sender, args) => Menu.Close(ToolStripDropDownCloseReason.CloseCalled));
            chooseAllMenuItem = new ToolStripMenuItem(Resources.SelectAllAction, null);
            chooseNoneMenuItem = new ToolStripMenuItem(Resources.ClearAllAction, null);

            chooseAllMenuItem.Click += chooseAllMenuItem_Click;
            chooseNoneMenuItem.Click += chooseNoneMenuItem_Click;
            OnSelectionChanged += DropDownListSelector_OnSelectionChanged;
            Button.ShowToolTips = true;

            Menu.Closed += Menu_Closed;
			Menu.Closing += Menu_Closing;
			Menu.Opened += Menu_Opened;
        }

        void chooseAllMenuItem_Click(object sender, EventArgs e)
        {
            SelectAll();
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
                    _selectedData.AddRange(value.Cast<object>().Where(item => item != null));

					if(!needUpdateMenuItems)
						using (Menu.WithoutLayout())
						{
                            Menu.Items.OfType<ToolStripMenuItem>().ForEach(menuItem =>
							                                           	{
							                                           		if (_selectedData.Contains(menuItem.Tag))
							                                           			menuItem.Checked = true;
							                                           		else
							                                           			menuItem.Checked = false;
							                                           	}
								);
						}

                	if (OnSelectionChanged != null)
                    {
                        OnSelectionChanged();
                    }
                }
            }
        }

    	private bool needUpdateMenuItems;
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
                    _data.AddRange(value.Cast<object>());

					if (Menu.Visible)
						FillList();
					else
						needUpdateMenuItems = true;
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
            	UpdateCaption();
                _buttonCaptionHandler = value;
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
				if(!needUpdateMenuItems)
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
			_selectedData.Clear();

            Menu.Items.OfType<ToolStripMenuItem>().Where(menuItem => _data.Contains(menuItem.Tag)).ForEach(menuItem => menuItem.Checked = false);

            if (OnSelectionChanged != null)
            {
                OnSelectionChanged();
            }
        }

        public bool IsAllItemsSelected()
        {
            return _data.Count != 0 && _data.All(_selectedData.Contains);
        }

        public bool NoItemsSelected()
        {
            return _selectedData.Count == 0;
        }

        private void DropDownListSelector_OnSelectionChanged()
        {
            UpdateCaption();
            if (Changed != null)
                Changed(this, new EventArgs());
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
                    visibleCaption = visibleCaption.Remove(n - 1, visibleCaption.Length > 0 ? 1 : 0);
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
                visibleCaption = Resources.All;
            }

            Button.Text = Menu.Visible ? Resources.CloseAction : visibleCaption;
        }

        public List<T> GetSelectedData<T>()
        {
            return _selectedData.OfType<T>().ToList();
        }

        private void FillList()
        {
            using (this.WithoutLayout())
			using(Menu.WithoutLayout())
            {
            	Menu.Items.OfType<ToolStripMenuItem>().Do(menuItem => menuItem.Click -= item_Click);
				Menu.Items.Clear();

                Menu.Items.Add(chooseAllMenuItem);
                Menu.Items.Add(chooseNoneMenuItem);
                Menu.Items.Add(new ToolStripSeparator());

            	var menuItems = _data
            		.Select(dataItem => new ToolStripMenuItem(_listCaptionHandler(dataItem))
            		                    	{
            		                    		Tag = dataItem,
            		                    		Checked = false
                                            })
                          .Do(menuItem => menuItem.Click += item_Click).ToArray();

				// Проставляем Checked = true для выделенных. Не делаем это выше потому, что так быстрее.);)))
                _selectedData.ForEach(selectedItem =>
                    menuItems.OfType<ToolStripMenuItem>().Where(menuItem => menuItem.Tag == selectedItem).ForEach(
            			item => item.Checked = true));

				Menu.Items.AddRange(menuItems);
                Menu.Items.Add(new ToolStripSeparator());
                Menu.Items.Add(closeMenuItem);

            	needUpdateMenuItems = false;
            }
        }

        private void item_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            if (item == null)
                return;

            if (item.Checked)
                _selectedData.Remove(item.Tag);
            else
                _selectedData.Add(item.Tag);
            item.Checked = !item.Checked;

			if (OnSelectionChanged != null)
                OnSelectionChanged();
        }

        private void SelectAll()
        {
            using (this.WithoutLayout())
            using (Menu.WithoutLayout())
            {
				_selectedData.Clear();
				_selectedData.AddRange(_data);

				if(!needUpdateMenuItems)
                    Menu.Items.OfType<ToolStripMenuItem>().Where(menuItem => _data.Contains(menuItem.Tag)).ForEach(menuItem => menuItem.Checked = true);

            }

            if (OnSelectionChanged != null)
            {
                OnSelectionChanged();
            }
        }

        private void defaultsMenuItem_Click(object sender, EventArgs e)
        {
            if (IsNeedSelectAll)
                SelectAll();
        }

        private void Button_Click(object sender, EventArgs e)
        {
            if (Menu.Visible)
            {
                Menu.Close(ToolStripDropDownCloseReason.CloseCalled);
            }
            else
            {
				if (needUpdateMenuItems)
					FillList();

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
                    var arg = new ClosingDropDownListSelectorArgs { Cancel = false };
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