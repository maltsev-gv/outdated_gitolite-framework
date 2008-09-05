using System;
using System.Collections.Generic;
using DevExpress.XtraNavBar;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Группа элементов меню для навигационной панели
    /// </summary>
    public class MenuGroup
    {
        /// <summary>
        /// Заголовок группы
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Элементы меню в группе
        /// </summary>
        public BaseMenuItem[] Items { get; set; }

        /// <summary>
        /// Группа в контроле <see cref="NavBarControl"/>
        /// </summary>
        public NavBarGroup NavBarGroup { get; set; }

        /// <summary>
        /// Создать группу
        /// </summary>
        /// <param name="groupName">Заголовок</param>
        /// <param name="menuItems">Элементы меню</param>
        public MenuGroup(string groupName, BaseMenuItem[] menuItems)
        {
            Name = groupName;
            Items = menuItems;
        }
    }
}
