using System;
using DevExpress.XtraEditors;

namespace Resto.Framework.Src.GuiCommon.Controls.SplitContainterControl
{
    /// <summary>
    /// Настройки сохранения layout'а для SplitContainerControl
    /// </summary>
    [Serializable]
    public sealed class SplitContainerControlSettings
    {
        /// <summary>
        /// Позиция разделителя SplitContainterControl'а, выраженная в соотношении к размеру всего SplitContainterControl'а.
        /// </summary>
        public decimal SplitterPositionPercentage;

        /// <summary>
        /// Видимость панелей сплит-контейнера
        /// </summary>
        public SplitPanelVisibility PanelVisibility;

        public SplitContainerControlSettings()
        {
        }

        public SplitContainerControlSettings(decimal splitterPositionPercentage, SplitPanelVisibility panelVisibility)
        {
            SplitterPositionPercentage = splitterPositionPercentage;
            PanelVisibility = panelVisibility;
        }
    }
}
