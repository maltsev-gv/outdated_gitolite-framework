using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraPivotGrid;
using JetBrains.Annotations;
using Resto.Framework.UI.Common;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Класс осуществляет фильтрацию строк с нулевым план-фактом.
    /// </summary>
    public class TotalCountCellFilter : IPivotGridFilter
    {
        readonly Dictionary<string, List<FieldValueCell>> countValuesInGroup = new Dictionary<string, List<FieldValueCell>>();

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
        }

        /// <summary>
        /// Выполняет фильтрацию.
        /// </summary>
        public void Filter([NotNull]FieldValueCell cell, [NotNull]PivotCustomFieldValueCellsEventArgs e)
        {
            if (!enable)
            {
                return;
            }

            FieldValueCell parent = cell.Parent;

            while (parent != null && parent.Value == null)
            {
                parent = parent.Parent;
            }

            string parentKey = parent != null && parent.Value != null ? parent.Value.ToString() + parent.StartLevel : string.Empty;
            string keyCell = CreateCellKey(cell);

            if (cell.Value != null && cell.ValueType == PivotGridValueType.CustomTotal)
            {
                // запоминаем итоговую ячейку
                countValuesInGroup.Add(keyCell, new List<FieldValueCell>());
                countValuesInGroup[keyCell].Add(cell);
            }
            else if (cell.Value != null && countValuesInGroup.ContainsKey(parentKey) && cell.ValueType == PivotGridValueType.Value)
            {
                countValuesInGroup[parentKey].Add(cell);

                if (countValuesInGroup.ContainsKey(keyCell))
                {
                    if (countValuesInGroup[keyCell].Count == 1)
                    {
                        e.Remove(countValuesInGroup[keyCell].First());
                    }
                    countValuesInGroup.Remove(keyCell);
                }
            }
            else if (cell.Value != null && countValuesInGroup.ContainsKey(keyCell) && cell.ValueType == PivotGridValueType.Value)
            {
                // если главная ячейка содержит только одно поле, то итоги удаляем
                if (countValuesInGroup[keyCell].Count == 1)
                {
                    e.Remove(countValuesInGroup[keyCell].First());
                }
                countValuesInGroup.Remove(keyCell);
            }
        }

        /// <summary>
        /// Подготовка перед фильтрацией.
        /// </summary>
        public void Prepare([NotNull] PivotCustomFieldValueCellsEventArgs e)
        {
            if (enable)
            {
                countValuesInGroup.Clear();
            }            
        }

        /// <summary>
        /// Возвращает ключ ячейки.
        /// </summary>
        private string CreateCellKey([NotNull]FieldValueCell cell)
        {
            return cell.Value != null ? cell.Value.ToString() + cell.StartLevel : string.Empty;
        }
    }
}
