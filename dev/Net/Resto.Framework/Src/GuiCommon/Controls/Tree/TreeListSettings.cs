using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Resto.Framework.Src.GuiCommon.Controls.Tree
{
    /// <summary>
    /// Настройки сохранения layout'а для TreeList
    /// </summary>
    [Serializable]
    public sealed class TreeListSettings
    {
        /// <summary>
        /// Настройки layout'а для отдельных столбцов
        /// </summary>
        public List<TreeListColumnSettings> Columns;

        public TreeListSettings()
        {
        }

        public TreeListSettings([NotNull] List<TreeListColumnSettings> columns)
        {
            Columns = columns;
        }
    }
}
