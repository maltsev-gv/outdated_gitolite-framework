using DevExpress.XtraPivotGrid;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Wrapper для работы с <see cref="FieldValueCell"/>.
    /// </summary>
    public class RestoFieldValueCell
    {
        private FieldValueCell cell;

        public RestoFieldValueCell(FieldValueCell cell)
        {
            Cell = cell;
        }

        /// <summary>
        /// Ячейка.
        /// </summary>
        public FieldValueCell Cell { private set; get; }

        /// <summary>
        /// Возвращает состояние - удалена ли.
        /// </summary>
        public bool IsRemoved { set; get; }

        /// <summary>
        /// Значение ячейки.
        /// </summary>
        public object Value
        {
            get { return Cell.Value; }
        }

        /// <summary>
        /// Если тип <see cref="PivotGridValueType.Value"/>.
        /// </summary>
        public bool IsValue
        {
            get { return Cell.ValueType == PivotGridValueType.Value; }
        }

        /// <summary>
        /// Если тип <see cref="PivotGridValueType.CustomTotal"/>.
        /// </summary>
        public bool IsCustomTotal
        {
            get { return Cell.ValueType == PivotGridValueType.CustomTotal; }
        }
    }
}
