using System;

namespace Resto.Framework.Src.GuiCommon.Controls.SplitContainterControl
{
    [Serializable]
    public class SplitContainerControlSettings
    {
        /// <summary>
        /// Позиция разделителя
        /// </summary>
        public int SplitterPosition;

        public SplitContainerControlSettings()
        {
        }

        public SplitContainerControlSettings(int splitterPosition)
        {
            SplitterPosition = splitterPosition;
        }
    }
}
