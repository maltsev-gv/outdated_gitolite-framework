using System;
using DevExpress.XtraEditors;

namespace Resto.Framework.Src.GuiCommon.Controls.SplitContainterControl
{
    /// <summary>
    /// Настройки сохранения layout'а для SplitContainerControl
    /// </summary>
    [Serializable]
    public class SplitContainerControlSettings
    {
        /// <summary>
        /// Позиция разделителя
        /// </summary>
        public int SplitterPosition;

        /// <summary>
        /// Видимость панелей сплит-контейнера
        /// </summary>
        public SplitPanelVisibility PanelVisibility;

        public SplitContainerControlSettings()
        {
        }

        public SplitContainerControlSettings(int splitterPosition, SplitPanelVisibility panelVisibility)
        {
            SplitterPosition = splitterPosition;
            PanelVisibility = panelVisibility;
        }
    }
}
