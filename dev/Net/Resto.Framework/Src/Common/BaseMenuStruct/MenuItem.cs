using System;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Вызов пункта меню
    /// </summary>
    public delegate void LinkClickDelegate();

    /// <summary>
    /// Элемент меню для навигационной панели. При нажатии отображает вкладку <see cref="BaseTabPage"/>
    /// или вызывает делегат
    /// </summary>
    public class MenuItem : BaseMenuItem
    {
        /// <summary>
        /// Режим проверки разрешений: показывать, если есть все, или есть хотя бы одно
        /// </summary>
        public enum ItemShowMode
        {
            SHOW_IF_ONE = 0,
            SHOW_IF_ALL = 1
        };

        /// <summary>
        /// Заголовок элемента меню
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Тег элемента меню. Содержит вкладку <see cref="BaseTabPage"/> или делегат, вызываемые
        /// при нажатии
        /// </summary>
        public object Tag { get; private set; }

        /// <summary>
        /// Режим проверки разрешений. Списки разрешений реализуются в потомках
        /// </summary>
        public ItemShowMode ShowMode { get; private set; }

        /// <summary>
        /// Создать элемент меню для навигационной панели
        /// </summary>
        /// <param name="tabPage">Вкладка, отображаемая при нажатии</param>
        public MenuItem(BaseTabPage tabPage)
            : this(tabPage, ItemShowMode.SHOW_IF_ONE)
        {
        }

        /// <summary>
        /// Создать элемент меню для навигационной панели, заголовок определяется вкладкой
        /// </summary>
        /// <param name="tabPage">Вкладка, отображаемая при нажатии</param>
        /// <param name="showMode">Режим проверки разрешений</param>
        protected MenuItem(BaseTabPage tabPage, ItemShowMode showMode)
        {
            Tag = tabPage;
            Name = tabPage.TabBaseName;
            ShowMode = showMode;
        }

        /// <summary>
        /// Создать элемент меню для навигационной панели
        /// </summary>
        /// <param name="itemName">Заголовок</param>
        /// <param name="action">Действие при нажатии</param>
        public MenuItem(string itemName, Delegate action)
            : this(itemName, action, ItemShowMode.SHOW_IF_ONE)
        {
        }

        /// <summary>
        /// Создать элемент меню для навигационной панели
        /// </summary>
        /// <param name="itemName">Заголовок</param>
        /// <param name="action">Действие при нажатии</param>
        /// <param name="showMode">Режим проверки разрешений</param>
        protected MenuItem(string itemName, Delegate action, ItemShowMode showMode)
        {
            Name = itemName;
            Tag = action;
            ShowMode = showMode;
        }
    }
}
