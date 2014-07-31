using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

using DevExpress.XtraBars;

// ReSharper disable CheckNamespace
namespace Resto.Framework.UI.Common
// ReSharper restore CheckNamespace
{
    public class RestoPopupMenu : PopupMenu
    {
        #region Constructors

        public RestoPopupMenu()
        {
        }

        public RestoPopupMenu(IContainer container) : base(container)
        {
        }

        #endregion

        #region Properties

        /// <summary>
        /// Текущий список элементов меню <see cref="BarItem"/>
        /// </summary>
        public IList<BarItem> Items
        {
            get { return (from BarItemLink link in ItemLinks select link.Item).ToList(); }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Вставка в меню группы элементов
        /// </summary>
        /// <param name="index">Позиция в меню, с которой выполняется вставка (0 - первый элемент)</param>
        /// <param name="addItems">Добавляемые позиции</param>
        public void InsertItems(int index, IEnumerable<BarItem> addItems)
        {
            if (index < 0)
            {
                index = 0;
            }

            foreach (var item in addItems)
            {
                var beforeLink = (index < ItemLinks.Count) ? ItemLinks[index] : null;

                InsertItem(beforeLink, item);

                index++;
            }
        }

        #endregion
    }
}