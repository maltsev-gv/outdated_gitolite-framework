using System.Windows.Forms;
using Resto.BackApi.Core;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    public abstract class BaseTabPage : ITabPage
    {
        protected string tabBaseName = string.Empty;
        protected int? tabHelpIndex = null;

        protected BaseTabPage(string baseTabName)
        {
            tabBaseName = baseTabName;
        }

        protected BaseTabPage(string tabBaseName, int? tabHelpIndex)
        {
            this.tabBaseName = tabBaseName;
            this.tabHelpIndex = tabHelpIndex;
        }

        /// <summary>
        /// Контрол для помешения на отдельный tab
        /// </summary>
        public abstract UserControl CreateControl();

        /// <summary>
        /// Имя таба отображаемое на закладке
        /// </summary>
        public virtual string GetTabPageName()
        {
            return tabBaseName;
        }

        /// <summary>
        /// Уникальный Id данного контрола, чтобы нельзя было открыть второй раз.
        /// Если это необходимо то можно, для того чтобы открыть несколько окон одного контрола назначайте им разный Id
        /// Вызываеться два раза, до вызова GetControl() и после.
        /// </summary>
        public abstract string GetTabPageId();

        /// <summary>
        /// Возвращает идентификатор топика из хэлпа.
        /// </summary>
        /// <returns>id</returns>
        public virtual string GetTabPageHelpId()
        {
            return "";
        }

        /// <summary>
        /// Метод используется для пост-загрузки данных, после того как контрол уже был создан и отбразился.
        /// </summary>
        public virtual bool LoadData(UserControl control)
        {
            return true;
        }

        /// <summary>
        /// Вызывается при выборе таба
        /// <paramref name="closing">Признак того, что по факту таб закрывают и его выбрали перед окончательным убийством</paramref>
        /// </summary>
        public virtual void Focused(UserControl control, bool closing) { }

        /// <summary>
        /// Вызывается при потери фокуса у таба
        /// </summary>
        public virtual void LostFocus(UserControl control)
        {
            
        }

        /// <summary>
        /// Вызываеться при закрытии таба
        /// если возврашает true то таб закрываеться если false то не закрываеться
        /// </summary>
        /// <param name="control">Контрол который был создан через метод <see cref="CreateControl"/></param>
        public virtual bool Closed(UserControl control)
        {
            return GuiUtil.CheckForClose(control);
        }

        public string TabBaseName
        {
            get { return tabBaseName; }
        }

        public int? TabHelpIndex
        {
            get { return tabHelpIndex; }
        }
    }
}