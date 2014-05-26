using System;

using DevExpress.XtraBars;

// ReSharper disable CheckNamespace


namespace Resto.Framework.UI.Common
// ReSharper restore CheckNamespace
{
    public class RestoGridMenuItem
    {
        /// <summary>
        /// Обработчик нажатия меню "Winforms"
        /// </summary>
        private event EventHandler WinformsClick;

        /// <summary>
        /// Обработчик нажатия меню "Winforms"
        /// </summary>
        public event ItemClickEventHandler DevExpressClick;

        #region Constructors

        public RestoGridMenuItem(string text, ActionType actionType)
        {
            Text = text;
            ActionType = actionType;
        }

        #endregion

        #region Properties

        public string Text { get; set; }

        public ActionType ActionType { get; set; }

        #endregion
    }
}