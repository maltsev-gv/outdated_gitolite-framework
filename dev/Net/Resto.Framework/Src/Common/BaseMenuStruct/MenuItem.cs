using System;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Linq;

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
        /// при нажатии, либо вложенный (актуальный) пункт меню.
        /// </summary>
        public object Tag { get; private set; }

        /// <summary>
        /// Режим проверки разрешений. Списки разрешений реализуются в потомках
        /// </summary>
        public ItemShowMode ShowMode { get; private set; }

        /// <summary>
        /// Идентификатор пункта меню (для стартовой страницы).
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Создать элемент меню для навигационной панели
        /// </summary>
        /// <param name="tabPage">Вкладка, отображаемая при нажатии</param>
        /// <param name="showMode">Режим вычисления разрешений</param>
        /// <param name="qualifyingId">
        /// Уточняющая часть id (будет использована для формирования <see cref="MenuItem.Id"/> вместо имени метода/свойства).
        /// </param>
        public MenuItem(BaseTabPage tabPage, ItemShowMode showMode = DefaultItemShowMode, string qualifyingId = null)
        {
            Name = tabPage.TabBaseName;
            Tag = tabPage;
            ShowMode = showMode;

            SetId(qualifyingId);
        }

        /// <summary>
        /// Создать элемент меню для навигационной панели
        /// </summary>
        /// <param name="itemName">Заголовок</param>
        /// <param name="action">Действие при нажатии</param>
        /// <param name="showMode">Режим вычисления разрешений</param>
        /// <param name="qualifyingId">
        /// Уточняющая часть id (будет использована для формирования <see cref="MenuItem.Id"/> вместо имени метода/свойства).
        /// </param>
        public MenuItem(string itemName, Delegate action, ItemShowMode showMode = DefaultItemShowMode, string qualifyingId = null)
        {
            Name = itemName;
            Tag = action;
            ShowMode = showMode;

            SetId(qualifyingId);
        }


        /// <summary>
        /// Создать элемент меню для навигационной панели
        /// </summary>
        /// <param name="itemName">Заголовок</param>
        /// <param name="nestedMenuItem">"Вложенный" (эффективный) пункт меню.</param>
        /// <param name="showMode">Режим вычисления разрешений</param>
        /// <param name="qualifyingId">
        /// Уточняющая часть id (будет использована для формирования <see cref="MenuItem.Id"/> вместо имени метода/свойства).
        /// </param>
        public MenuItem(string itemName, MenuItem nestedMenuItem, ItemShowMode showMode = DefaultItemShowMode, string qualifyingId = null)
        {
            Name = itemName;
            Tag = nestedMenuItem;
            ShowMode = showMode;

            SetId(qualifyingId);
        }

        /// <summary>
        /// <para>Проставляет идентификатор пункта меню по умолчанию.</para>
        /// <para>Идентификатор формируется как имя класса + имя свойства, в котором определен данный пункт меню.</para>
        /// </summary>
        private void SetId(string qualifyingId = null)
        {
            string id = Name;

            var stackTrace = new StackTrace();
            var frames = stackTrace.GetFrames();

            if (frames != null)
            {
                var menuItemType = typeof(MenuItem);

                var initialMethod = frames.First(frame => !menuItemType.IsAssignableFrom(frame.GetMethod().DeclaringType)).GetMethod();
                if (initialMethod.DeclaringType != null)
                {
                    if (string.IsNullOrEmpty(qualifyingId))
                    {
                        string methodName = initialMethod.Name;

                        if (initialMethod.IsSpecialName && methodName.StartsWith("get_"))
                        {
                            methodName = methodName.Substring(4);
                        }

                        qualifyingId = methodName;
                    }

                    id = initialMethod.DeclaringType.FullName + " " + qualifyingId;
                }
            }

            Id = id;
        }
    }
}
