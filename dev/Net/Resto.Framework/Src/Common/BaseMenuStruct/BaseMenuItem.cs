using System;
using DevExpress.XtraNavBar;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Базовый класс элемента меню для навигационной панели
    /// </summary>
    public class BaseMenuItem
    {
        /// <summary>
        /// Элемент меню в контроле <see cref="NavBarControl"/>
        /// </summary>
        public NavBarItem NavBarItem { get; set; }
    }
}
