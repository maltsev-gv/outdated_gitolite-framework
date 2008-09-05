using System;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Заголовок подгруппы в меню навигационной панели
    /// </summary>
    public class MenuSubGroupLabel : BaseMenuItem
    {
        /// <summary>
        /// Заголовок подгруппы
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Создать заголовок подгруппы
        /// </summary>
        /// <param name="labelName">Заголовок</param>
        public MenuSubGroupLabel(string labelName)
        {
            Name = labelName;
        }
    }
}
