using System;

namespace Resto.Framework.Src.GuiCommon.Controls.Tree
{
    [Serializable]
    public sealed class TreeListColumnSettings
    {
        /// <summary>
        /// Имя столбца
        /// </summary>
        public string Name;

        /// <summary>
        /// Field name assigned to the current column from a datasource
        /// </summary>
        public string FieldName;

        /// <summary>
        /// Ширина столбца
        /// </summary>
        public int Width;

        public TreeListColumnSettings()
        {
        }

        public TreeListColumnSettings(string name, string fieldName, int width)
        {
            Name = name;
            FieldName = fieldName;
            Width = width;
        }
    }
}
