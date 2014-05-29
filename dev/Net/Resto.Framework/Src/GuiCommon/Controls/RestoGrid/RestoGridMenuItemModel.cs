using System;

// ReSharper disable CheckNamespace
namespace Resto.Framework.UI.Common
// ReSharper restore CheckNamespace
{
    /// <summary>
    /// Класс-абстракция для представления элемента конекстного меню
    /// для Winforms и DevExpress
    /// </summary>
    public class RestoGridMenuItemModel
    {
        #region Constructors

        /// <summary>
        /// Конструктор для представления "Разделителя" (separator)
        /// </summary>
        public RestoGridMenuItemModel() : this(string.Empty, ActionType.NONE, null)
        {
        }

        /// <summary>
        /// Конструктор для представления полноценного элемента меню
        /// </summary>
        /// <param name="text">Имя элемента меню</param>
        /// <param name="actionType">Тип действия</param>
        /// <param name="action">Действие</param>
        public RestoGridMenuItemModel(string text, ActionType actionType, Action action)
        {
            Text = text;
            ActionType = actionType;
            Action = action;
        }

        #endregion

        #region Properties

        public string Text { get; private set; }

        public ActionType ActionType { get; private set; }

        public Action Action { get; private set; }

        #endregion
    }
}