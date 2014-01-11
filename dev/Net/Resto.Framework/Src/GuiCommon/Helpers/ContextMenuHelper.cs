using System;
using DevExpress.XtraGrid.Menu;
using DevExpress.Utils.Menu;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Вспомогательный класс с общими методами работы с контекстным меню грида
    /// </summary>
    public static class ContextMenuHelper
    {
        /// <summary>
        /// Добавить элемент меню
        /// </summary>
        /// <param name="menu">Меню</param>
        /// <param name="itemName">Название элемента</param>
        /// <param name="dataObject">Объект, который будет передан в обработчик нажатия</param>
        /// <param name="clickHandler">Обработчик нажатия элемента меню</param>
        public static void AddMenuItem(ViewMenu menu, string itemName, object dataObject,
            EventHandler clickHandler)
        {
            AddMenuItem(menu, itemName, dataObject, clickHandler, false, true);
        }

        /// <summary>
        /// Добавить элемент меню
        /// </summary>
        /// <param name="menu">Меню</param>
        /// <param name="itemName">Название элемента</param>
        /// <param name="dataObject">Объект, который будет передан в обработчик нажатия</param>
        /// <param name="clickHandler">Обработчик нажатия элемента меню</param>
        /// <param name="beginGroup">true - нарисовать линию-разделитель групп</param>
        /// <param name="isEnabled">true - элемент меню активен</param>
        public static void AddMenuItem(ViewMenu menu, string itemName, object dataObject, 
            EventHandler clickHandler, bool beginGroup, bool isEnabled)
        {
            DXMenuItem menuItem = new DXMenuItem(itemName, clickHandler);
            menuItem.Enabled = isEnabled;
            menuItem.BeginGroup = beginGroup;
            menuItem.Tag = dataObject;
            menu.Items.Add(menuItem);
        }

        /// <summary>
        /// Проверить корректность вызывающего объекта, определить объект данных
        /// </summary>
        /// <typeparam name="T">Тип объекта данных</typeparam>
        /// <param name="sender">вызывающий объект</param>
        /// <param name="dataObject">объект данных</param>
        /// <returns>true - вызывающий объект является элементом меню и содержит корректный объект данных</returns>
        public static bool CheckMenuItem<T>(object sender, out T dataObject)
        {
            dataObject = default(T);
            if (!(sender is DXMenuItem))
                return false;
            DXMenuItem item = (DXMenuItem)sender;
            if ((item.Tag != null) && (!(item.Tag is T)))
                return false;
            dataObject = item.Tag == null ? default(T) : (T)item.Tag;
            return true;

        }
    }
}