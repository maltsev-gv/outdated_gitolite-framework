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
            SHOW_IF_ONE,
            SHOW_IF_ALL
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
        {
            Name = tabPage.TabBaseName;
            Tag = tabPage;
            ShowMode = ItemShowMode.SHOW_IF_ONE;
        }

        /// <summary>
        /// Создать элемент меню для навигационной панели
        /// </summary>
        /// <param name="itemName">Заголовок</param>
        /// <param name="action">Действие при нажатии</param>
        public MenuItem(string itemName, Delegate action)
        {
            Name = itemName;
            Tag = action;
            ShowMode = ItemShowMode.SHOW_IF_ONE;
        }

        //ItemShowMode не является необходимым параметром для корректрого конструирования
        //поскольку у потомков MenuItem и так очень много разнообразных конструкторов
        //а ItemShowMode по сути нигде не задается отличным от зн-ия по умолчанию, то нужно удалить такие конструкторы

        /// <summary>
        /// Создать элемент меню для навигационной панели, заголовок определяется вкладкой
        /// </summary>
        /// <param name="tabPage">Вкладка, отображаемая при нажатии</param>
        /// <param name="showMode">Режим проверки разрешений</param>
        protected MenuItem(BaseTabPage tabPage, ItemShowMode showMode):this(tabPage)
        {
            ShowMode = showMode;
        }

        /// <summary>
        /// Создать элемент меню для навигационной панели
        /// </summary>
        /// <param name="itemName">Заголовок</param>
        /// <param name="action">Действие при нажатии</param>
        /// <param name="showMode">Режим проверки разрешений</param>
        protected MenuItem(string itemName, Delegate action, ItemShowMode showMode):this(itemName,action)
        {
            ShowMode = showMode;
        }

    }
}
