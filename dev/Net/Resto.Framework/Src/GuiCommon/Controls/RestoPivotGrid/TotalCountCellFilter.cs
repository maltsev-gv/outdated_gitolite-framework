using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraPivotGrid;
using JetBrains.Annotations;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Класс осуществляет фильтрацию строк с нулевым план-фактом.
    /// </summary>
    public class TotalCountCellFilter : IPivotGridFilter
    {
        readonly Dictionary<string, List<FieldValueCell>> valuesInGroup = new Dictionary<string, List<FieldValueCell>>();

        private bool enable;

        /// <summary>
        /// Включить/выключить фильтр.
        /// </summary>
        public bool Enable
        {
            set
            {
                enable = value;
            }
            get { return enable; }
        }

        /// <summary>
        /// Возвращает ячейку, которую нужно удалить (удаление ячейки приводит к удалению всей строки).
        /// </summary>
        public List<FieldValueCell> GetUnnecessaryCell([NotNull] FieldValueCell cell)
        {
            List<FieldValueCell> result = new List<FieldValueCell>();

            if (!enable || cell.Value == null)
            {
                return null;
            }
            
            FieldValueCell parent = cell.Parent;
            while (parent != null && parent.Value == null)
            {
                parent = parent.Parent;
            }

            string cellKey = CreateCellKey(cell);

            if (cell.ValueType == PivotGridValueType.CustomTotal)
            {
                var list = new List<FieldValueCell> {cell};
                // запоминаем итоговую ячейку
                valuesInGroup.Add(cellKey, list);
            }
            else if (cell.ValueType == PivotGridValueType.Value)
            {
                if (parent != null && valuesInGroup.ContainsKey(CreateCellKey(parent)))
                {
                    valuesInGroup[CreateCellKey(parent)].Add(cell);
                }

                if (valuesInGroup.ContainsKey(cellKey))
                {
                    // если главная ячейка с итогами содержит только одно поле, то итоги удаляем
                    if (valuesInGroup[cellKey].All(v => v.ValueType != PivotGridValueType.Value))
                    {
                        result.Add(valuesInGroup[cellKey].First());
                    }
                    valuesInGroup.Remove(cellKey);
                }
            }
            
            return result;
        }

        /// <summary>
        /// Подготовка перед фильтрацией.
        /// </summary>
        public void Prepare([NotNull] PivotCustomFieldValueCellsEventArgs e)
        {
            if (enable)
            {
                valuesInGroup.Clear();
            }            
        }

        /// <summary>
        /// Возвращает ключ ячейки.
        /// </summary>
        private string CreateCellKey([NotNull]FieldValueCell cell)
        {
            return cell.Value.ToString() + cell.StartLevel;
        }
    }
}
