using System.Drawing;
using DevExpress.XtraNavBar;
using JetBrains.Annotations;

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
        /// Цвет плиток стартовой страницы для данной группы по умолчанию.
        /// </summary>
        public Color? DefaultStartPageTileItemsColor { get; set; }

        /// <summary>
        /// Идентификатор группы (используется для стартовой страницы).
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Пиктограмма группы меню.
        /// </summary>
        [CanBeNull]
        public Image Icon { get; set; }

        /// <summary>
        /// Создать группу
        /// </summary>
        /// <param name="groupName">Заголовок</param>
        /// <param name="menuItems">Элементы меню</param>
        /// <param name="groupId">Идентификатор данной группы.</param>
        /// <param name="defaultStartPageTileItemsColor">Цвет плиток стартовой страницы для данной группы по умолчанию.</param>
        public MenuGroup(string groupName, BaseMenuItem[] menuItems, [NotNull] string groupId, Color? defaultStartPageTileItemsColor = null)
        {
            Name = groupName;
            Items = menuItems;
            Id = groupId;
            DefaultStartPageTileItemsColor = defaultStartPageTileItemsColor;
        }
    }
}
