using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;
using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using DevExpress.XtraTab.ViewInfo;

using Resto.Framework.Common;
using Resto.Framework.Plugin;
using System.Diagnostics.Contracts;
using JetBrains.Annotations;

namespace Resto.Framework.UI.Common
{
    public class BaseTabManager
    {
        public event VisibilityUpdated VisibilityUpdatedEvent;

        public static List<ContextMenuStrip> AttachedMenus = new List<ContextMenuStrip>();

        #region Fields
        private readonly XtraTabControl tabControl;
        private readonly ContextMenuStrip contextMenu;
        private readonly SimpleButton button;
        private bool updatetingVisibility;
        private readonly Dictionary<string, RestoTabPage> tabMap = new Dictionary<string, RestoTabPage>();
        private readonly Dictionary<string, int?> helpMap = new Dictionary<string, int?>();
        private readonly Dictionary<string, UserControl> controlMap = new Dictionary<string, UserControl>();
        private readonly Dictionary<string, CloseTabHandler> handlersMap = new Dictionary<string, CloseTabHandler>();
        private readonly Dictionary<string, FocusTabHandler> focusHandlersMap = new Dictionary<string, FocusTabHandler>();
        private Dictionary<XtraTabPage, XtraTabPage> prevSelectedPage = new Dictionary<XtraTabPage, XtraTabPage>();

        #endregion

        #region Constructors

        public BaseTabManager(XtraTabControl tabControl, SimpleButton button)
        {
            this.tabControl = tabControl;
            this.tabControl.CloseButtonClick += tabControl_CloseButtonClick;
            this.tabControl.MouseMove += tabControl_MouseMove;
            this.tabControl.MouseLeave += tabControl_MouseLeave;
            this.tabControl.SelectedPageChanged += tabControl_SelectedPageChanged;
            this.tabControl.MouseDown += tabControl_MouseDown;
            contextMenu = new ContextMenuStrip();
            AttachedMenus.Add(contextMenu);
            MainFormInstance.MainForm.Deactivate += MainForm_Deactivate;
            contextMenu.ShowCheckMargin = false;
            contextMenu.ShowImageMargin = false;
            this.button = button;
            this.button.Click += ContextMenuButtonClick;

            AfterInitInternal();

            UpdateVisibility();
        }

        void MainForm_Deactivate(object sender, EventArgs e)
        {
            contextMenu.Close();
        }

        private void AfterInitInternal()
        {
            AfterInit();
        }

        protected virtual void AfterInit()
        {

        }

        public void HideContextMenu()
        {
            if (contextMenu != null)
                contextMenu.Hide();
        }

        #endregion

        #region Properties

        public Control TabControl
        {
            get { return tabControl; }
        }

        /// <summary>
        /// Список id всех табов
        /// </summary>
        public List<string> AllTabIds
        {
            get { return new List<string>(tabMap.Keys); }
        }

        public List<string> AllTabIdsReverse
        {
            get
            {
                List<string> list = new List<string>(tabMap.Keys);
                list.Reverse();
                return list;
            }
        }

        #endregion

        #region Methods

        void ContextMenuButtonClick(object sender, EventArgs e)
        {
            contextMenu.Items.Clear();
            ToolStripMenuItem itemCloseAll = new ToolStripMenuItem("Закрыть все");
            itemCloseAll.Click += new EventHandler(itemCloseAll_Click);
            ToolStripMenuItem itemCloseAllExceptCurrent = new ToolStripMenuItem("Закрыть все, кроме текущей");
            itemCloseAllExceptCurrent.Click += new EventHandler(itemCloseAllExceptCurrent_Click);
            ToolStripSeparator separator = new ToolStripSeparator();
            contextMenu.Items.Add(itemCloseAll);
            contextMenu.Items.Add(itemCloseAllExceptCurrent);
            contextMenu.Items.Add(separator);
            foreach (KeyValuePair<string, RestoTabPage> pair in tabMap)
            {
                ToolStripMenuItem item = new ToolStripMenuItem(pair.Value.Text);
                item.Tag = pair.Value;
                item.Click += item_Click;
                contextMenu.Items.Add(item);
            }
            Control btn = sender as Control;
            if (btn == null)
                return;
            contextMenu.Show(button, 0, button.Top + button.Height);
        }

        private void itemCloseAll_Click(object sender, EventArgs e)
        {
            if (tabControl.SelectedTabPage == null)
                return;
            List<string> keys = new List<string>(tabMap.Keys);
            foreach (string tabPagesId in keys)
            {
                DeleteTab(tabPagesId);
            }
        }

        void itemCloseAllExceptCurrent_Click(object sender, EventArgs e)
        {
            if (tabControl.SelectedTabPage == null)
                return;
            RestoTabPage curTab = (RestoTabPage)tabControl.SelectedTabPage;
            string curId = "";
            foreach (KeyValuePair<string, RestoTabPage> tabs in tabMap)
                if (tabs.Value.Equals(curTab))
                {
                    curId = tabs.Key;
                    break;
                }

            List<string> keys = new List<string>(tabMap.Keys);
            foreach (string tabPagesId in keys)
                if (!tabPagesId.Equals(curId))
                    DeleteTab(tabPagesId);
        }

        void item_Click(object sender, EventArgs e)
        {
            if (!(sender is ToolStripMenuItem))
                return;
            tabControl.SelectedTabPage = ((ToolStripMenuItem)sender).Tag as XtraTabPage;
        }

        /// <summary>
        /// Изменят id таба на новый
        /// </summary>
        /// <param name="lastId">Id таба для у которого меняют</param>
        /// <param name="newId">новый id</param>
        public void ChangeId(string lastId, string newId)
        {
            if (tabMap.ContainsKey(lastId))
            {
                tabMap[lastId].Tag = newId;
                RestoTabPage page = tabMap[lastId];
                tabMap.Remove(lastId);
                tabMap.Add(newId, page);
                UserControl control = controlMap[lastId];
                controlMap.Remove(lastId);
                controlMap.Add(newId, control);
                CloseTabHandler handler = handlersMap[lastId];
                handlersMap.Remove(lastId);
                handlersMap.Add(newId, handler);
                FocusTabHandler focusHandler = focusHandlersMap[lastId];
                focusHandlersMap.Remove(lastId);
                focusHandlersMap.Add(newId, focusHandler);
                helpMap[newId] = helpMap[lastId];
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void SelectNexTabPage()
        {
            int index = tabControl.SelectedTabPageIndex;
            tabControl.SelectedTabPageIndex = (index == tabControl.TabPages.Count - 1) ? 0 : index + 1;
        }

        /// <summary>
        /// Определяет существует ли таб с таким id
        /// </summary>
        public bool ContainsTab(string id)
        {
            return tabMap.ContainsKey(id);
        }

        /// <summary>
        /// Переходит на таб с заданным id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool SelectTabById(string id)
        {
            if (tabMap.ContainsKey(id))
            {
                tabControl.SelectedTabPage = tabMap[id];
                return true;
            }
            else
                return false;
        }

        /// <summary>
        /// Возвращает экземпляр таба по его идентификатору
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public RestoTabPage GetTabById(string id)
        {
            if (tabMap.ContainsKey(id))
            {
                return tabMap[id];
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Возвращает  контрол текущего таб
        /// </summary>
        public UserControl GetCurrentControl()
        {
            return tabControl.SelectedTabPage != null ? GetControlById(tabControl.SelectedTabPage.Tag.ToString()) : null;
        }

        /// <summary>
        /// Возвращает идентификатор текущего таба
        /// </summary>
        /// <returns></returns>
        public string GetCurrentTabId()
        {
            return tabControl.SelectedTabPage != null ? tabControl.SelectedTabPage.Tag.ToString() : null;
        }

        /// <summary>
        /// Возвращает контрол по id таба
        /// </summary>
        public UserControl GetControlById(string id)
        {
            if (controlMap.ContainsKey(id))
            {
                return controlMap[id];
            }
            else
                return null;
        }

        /// <summary>
        /// Вызывает асинхронное обновление данных у контролов реализующих интерфейс ISupportAsyncUpdate
        /// </summary>
        public void AsyncUpdateTabPages()
        {
            foreach (UserControl control in controlMap.Values)
            {
                if (control is ISupportAsyncUpdate)
                {
                    ((ISupportAsyncUpdate)control).AsyncUpdateControl();
                }
            }
        }

        /// <summary>
        /// Удаляет текущий таб
        /// </summary>
        public void DeleteCurrentTab()
        {
            string id = tabControl.SelectedTabPage.Tag.ToString();
            DeleteTab(id);
        }

        /// <summary>
        /// Удаляет текущий таб
        /// </summary>
        public void DeleteCurrentTabWithNoCheck()
        {
            string id = tabControl.SelectedTabPage.Tag.ToString();
            DeleteTabWithNoCheck(id);
        }

        public string GetTabIdByControl(UserControl control)
        {
            foreach (string id in tabMap.Keys)
            {
                if (tabMap[id].UserControl == control)
                {
                    return id;
                }
            }
            return null;
        }

        public void DeleteTab(UserControl control)
        {
            string id = GetTabIdByControl(control);
            if (id != null)
                DeleteTab(id);
        }

        /// <summary>
        /// Удаляет таб по идентификатору
        /// </summary>
        /// <param name="id"></param>
        public bool DeleteTab(string id)
        {
            CloseTabHandler handler = handlersMap[id];
            tabControl.SelectedTabPage = tabMap[id];
            if (handler == null || handler(controlMap[id]))
            {
                DeleteTabWithNoCheck(id);
                UpdateVisibility();
                return true;
            }
            return false;
        }

        private void DeleteTabWithNoCheck(string id)
        {
            RestoTabPage tabPage = tabMap[id];
            if (tabControl.SelectedTabPage == tabPage && prevSelectedPage.ContainsKey(tabPage) && tabControl.TabPages.Contains(prevSelectedPage[tabPage]))
            {
                tabControl.SelectedTabPage = prevSelectedPage[tabPage];
                prevSelectedPage.Remove(tabPage);
            }
            else if (tabControl.SelectedTabPage == tabPage && tabControl.SelectedTabPageIndex < tabControl.TabPages.Count - 1)
            {
                tabControl.SelectedTabPageIndex += 1;
            }
            tabControl.TabPages.Remove(tabPage);
            tabMap.Remove(id);
            controlMap.Remove(id);
            handlersMap.Remove(id);
            helpMap.Remove(id);
            focusHandlersMap.Remove(id);
            tabPage.Dispose();
            //а соберем-ка мы мусор
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }

        public bool DeleteAllTabs()
        {
            List<string> tabsReadyToDelete = new List<string>();
            foreach (string id in AllTabIds)
            {
                CloseTabHandler handler = handlersMap[id];
                if (handler == null || handler(GetControlById(id)))
                {
                    tabsReadyToDelete.Add(id);
                }
            }
            if (tabsReadyToDelete.Count != AllTabIds.Count)
            {
                return false;
            }

            foreach (string id in tabsReadyToDelete)
            {
                DeleteTabWithNoCheck(id);
            }
            return true;
        }

        /// <summary>
        /// Устанавливает загаловок таба с данным id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="caption"></param>
        public void SetTabCaption(string id, string caption)
        {
            if (tabMap.ContainsKey(id))
            {
                tabMap[id].Text = caption;
            }
        }

        /// <summary>
        /// Возвращает загаловок таба с данным id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetTabCaption(string id)
        {
            return tabMap.ContainsKey(id) ? tabMap[id].Text : "";
        }

        /// <summary>
        /// Хэлп
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public int? GetTabHelpIndex(string id)
        {
            return helpMap.ContainsKey(id) ? (int?)helpMap[id] : null;
        }

        /// <summary>
        /// Устанавливает загаловок текущего таба
        /// </summary>
        /// <param name="caption"></param>
        public void SetCurrentTabCaption(string caption)
        {
            if (tabControl.SelectedTabPage == null)
                return;
            SetTabCaption(tabControl.SelectedTabPage.Tag.ToString(), caption);
        }

        protected virtual bool CheckPermissionForPage(string pageId)
        {
            return true;
        }

        private const string NOT_ENONUGTH_PERMISSIONS_CAPTION = "У вас нет прав для просмотра данной информации";

        /// <summary>
        /// Добавляет таб, или если уже есть таб с таким  Id то показывает его.
        /// </summary>
        /// <param name="page"></param>
        public void AddOrSelectPage(BaseTabPage page)
        {
            string id = page.GetTabPageId();

            if (id != null && tabMap.ContainsKey(id))
            {
                if (!tabMap[id].Visible)
                {
                    tabControl.TabPages.Add(tabMap[id]);
                    controlMap[id].Focus();
                }
                tabControl.SelectedTabPage = tabMap[id];
                tabControl.SelectedTabPage.Visible = true;
                return;
            }
            if (id != null)
            {
                if (!CheckPermissionForPage(id))
                {
                    GuiUtil.ShowErrorMessage(MainFormInstance.MainForm, NOT_ENONUGTH_PERMISSIONS_CAPTION, "Ошибка");
                    return;
                }
            }
            UserControl control = page.CreateControl();
            if (control == null)
                return;

            string name = page.GetTabPageName();
            id = page.GetTabPageId(); //для поддержки того если id известен только после создания контрола

            if (CheckPermissionForPage(id))
            {
                AddOrSelectPage(control, name, id, page.Closed, page.Focused, page.TabHelpIndex);
            }
            else
            {
                GuiUtil.ShowErrorMessage(MainFormInstance.MainForm, NOT_ENONUGTH_PERMISSIONS_CAPTION, "Ошибка");
            }

            UpdateVisibility();

            if (!page.LoadData(control))
            {
                DeleteTab(id);
            }
            else
            {
                UpdateVisibility();
            }
        }

        [NotNull]
        private IEnumerable<IPlugin> GetSupportedPlugins([NotNull]IControlSupportPlugins control)
        {
            Contract.Requires(control != null);

            foreach (IPlugin plugin in PluginManager.INSTANCE.Plugins)
            {
                if (control.IsPluginSupported(plugin))
                {
                    yield return plugin;
                }
            }
        }

        public virtual void AfterTabLoadDate(UserControl control)
        {
        }

        public void AddOrSelectPage(UserControl userControl, string name, string id, CloseTabHandler closeTabHandler)
        {
            AddOrSelectPage(userControl, name, id, closeTabHandler, null);
        }

        /// <summary>
        /// Добавляет таб, или если уже есть таб с таким  Id то показывает его.
        /// </summary>
        /// <param name="userControl"></param>
        /// <param name="name"></param>
        /// <param name="id"></param>
        /// <param name="closeTabHandler"></param>
        /// <param name="focusTabHandler"></param>
        public void AddOrSelectPage(UserControl userControl, string name, string id, CloseTabHandler closeTabHandler, FocusTabHandler focusTabHandler)
        {
            AddOrSelectPage(userControl, name, id, closeTabHandler, focusTabHandler, null);
        }

        /// <summary>
        /// Добавляет таб, или если уже есть таб с таким  Id то показывает его.
        /// </summary>
        /// <param name="userControl"></param>
        /// <param name="name"></param>
        /// <param name="id"></param>
        /// <param name="closeTabHandler"></param>
        /// <param name="focusTabHandler"></param>
        /// <param name="helpIndex"></param>
        public void AddOrSelectPage(UserControl userControl, string name, string id, CloseTabHandler closeTabHandler, FocusTabHandler focusTabHandler, int? helpIndex)
        {
            if (id == null)
                return;
            if (tabMap.ContainsKey(id))
            {
                tabControl.SelectedTabPage = tabMap[id];
                tabControl.SelectedTabPage.Visible = true;
                return;
            }
            if (userControl == null)
                return;

            if (userControl is IControlSupportPlugins)
            {
                IControlSupportPlugins pluginPlatform = (IControlSupportPlugins) userControl;
                IList<IPlugin> supportedPlugins = GetSupportedPlugins(pluginPlatform).ToList();
                pluginPlatform.UsePlugins(supportedPlugins);
            }

            tabControl.BeginUpdate();
            RestoTabPage tabPage = new RestoTabPage(tabControl, id, name, userControl);

            tabMap.Add(id, tabPage);
            controlMap.Add(id, userControl);
            handlersMap.Add(id, closeTabHandler);
            focusHandlersMap.Add(id, focusTabHandler);
            helpMap[id] = helpIndex;
            tabControl.SelectedTabPage = tabPage;
            ShortcutHelper.SubscribeToShortcut(userControl, Keys.Control | Keys.F4, DeleteCurrentTab);

            AfterAddOrSelectPage(userControl);

            tabControl.EndUpdate();
            tabPage.Focus();
            userControl.Focus();
            tabControl.FirstVisiblePageIndex = tabControl.SelectedTabPageIndex;

            AfterTabLoadDate(userControl);


            //TODO : изучить некорректный переход по TAB в CashBook
            //AddPanelToControl(userControl);
        }

        protected virtual void AfterAddOrSelectPage(UserControl control)
        {

        }

        private void UpdateVisibility()
        {
            bool state = tabControl.Visible;
            updatetingVisibility = true;
            if (tabControl.TabPages.Count > 0)
            {
                tabControl.Visible = true;
                button.Visible = true;
                button.BringToFront();
            }
            else
            {
                if (MainFormInstance.MainForm != null)
                {
                    MainFormInstance.MainForm.Focus();
                }
                tabControl.Visible = false;
                button.Visible = false;
            }
            updatetingVisibility = false;
            if (state != tabControl.Visible && VisibilityUpdatedEvent != null)
                VisibilityUpdatedEvent();
        }

        public bool UpdatetingVisibility
        {
            get { return updatetingVisibility; }
        }

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        public XtraTabPage GetCurrentTabPage()
        {
            return tabControl.SelectedTabPage;
        }

        /// <summary>
        /// Переходит на таб с указанным Id.
        /// </summary>
        /// <param name="id"></param>
        public void SelectPageById(String id)
        {
            if (String.IsNullOrEmpty(id))
                return;
            if (tabMap.ContainsKey(id))
            {
                tabControl.SelectedTabPage = tabMap[id];
                return;
            }
        }

        #endregion

        #region Event Handlers

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tabControl_SelectedPageChanged(object sender, TabPageChangedEventArgs e)
        {
            if (e.Page == null || e.Page == e.PrevPage)
                return;
            prevSelectedPage[e.Page] = e.PrevPage;
            UserControl control = GetControlById(e.Page.Tag as string);
            if (control == null)
                return;
            SelectedPageChanged(control);
            if (focusHandlersMap.ContainsKey(e.Page.Tag as string) && focusHandlersMap[e.Page.Tag as string] != null)
            {
                focusHandlersMap[e.Page.Tag as string](control);
            }
            control.Focus();
        }

        protected virtual void SelectedPageChanged(UserControl control)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tabControl_MouseLeave(object sender, EventArgs e)
        {
            tabControl.Cursor = Cursors.Default;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tabControl_MouseMove(object sender, MouseEventArgs e)
        {
            XtraTabHitInfo hi = tabControl.CalcHitInfo(e.Location);
            if (hi.HitTest != XtraTabHitTest.PageHeader || hi.Page == tabControl.SelectedTabPage)
            {
                tabControl.Cursor = Cursors.Default;
            }
            else
            {
                tabControl.Cursor = Cursors.Hand;
            }
        }

        /// <summary>
        /// Используется для закрытия таба по нажатию средней клавиши мыши в заголовке
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tabControl_MouseDown(object sender, MouseEventArgs e)
        {
            XtraTabHitInfo hi = tabControl.CalcHitInfo(e.Location);
            if (hi.HitTest == XtraTabHitTest.PageHeader && e.Button == MouseButtons.Middle)
            {
                DeleteTab((string)hi.Page.Tag);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tabControl_CloseButtonClick(object sender, EventArgs e)
        {
            if (e is ClosePageButtonEventArgs)
            {
                DeleteTab(Convert.ToString(((XtraTabPage)((ClosePageButtonEventArgs)e).Page).Tag));
            }
            else
            {
                DeleteCurrentTab();
            }
        }

        #endregion

    }

}