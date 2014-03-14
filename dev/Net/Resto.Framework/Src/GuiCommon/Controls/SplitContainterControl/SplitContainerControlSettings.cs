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
        /// Размер первой панели (Panel1) SplitContainterControl'а, выраженный в процентном соотношении к размеру всего SplitContainterControl'а.
        /// </summary>
        public decimal Panel1SizePercentage;

        /// <summary>
        /// Видимость панелей сплит-контейнера
        /// </summary>
        public SplitPanelVisibility PanelVisibility;

        public SplitContainerControlSettings()
        {
        }

        public SplitContainerControlSettings(decimal panel1SizePercentage, SplitPanelVisibility panelVisibility)
        {
            Panel1SizePercentage = panel1SizePercentage;
            PanelVisibility = panelVisibility;
        }
    }
}
