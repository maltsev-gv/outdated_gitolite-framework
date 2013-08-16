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
        /// Режим вычисления разрешений по умолчанию
        /// </summary>
        public const ItemShowMode DefaultItemShowMode = ItemShowMode.SHOW_IF_ONE;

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
        /// <param name="showMode">Режим вычисления разрешений</param>
        public MenuItem(BaseTabPage tabPage, ItemShowMode showMode = DefaultItemShowMode)
        {
            Name = tabPage.TabBaseName;
            Tag = tabPage;
            ShowMode = showMode;
        }

        /// <summary>
        /// Создать элемент меню для навигационной панели
        /// </summary>
        /// <param name="itemName">Заголовок</param>
        /// <param name="action">Действие при нажатии</param>
        /// <param name="showMode">Режим вычисления разрешений</param>
        public MenuItem(string itemName, Delegate action, ItemShowMode showMode = DefaultItemShowMode)
        {
            Name = itemName;
            Tag = action;
            ShowMode = showMode;
        }
    }
}
