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
        readonly Dictionary<string, List<RestoFieldValueCell>> countValuesInGroup = new Dictionary<string, List<RestoFieldValueCell>>();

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
        public void Filter([NotNull]RestoFieldValueCell restoCell, [NotNull]PivotCustomFieldValueCellsEventArgs e)
        {
            if (!enable)
            {
                return;
            }

            FieldValueCell parent = restoCell.Cell.Parent;

            while (parent != null && parent.Value == null)
            {
                parent = parent.Parent;
            }

            string parentKey = parent != null && parent.Value != null ? parent.Value.ToString() + parent.StartLevel : string.Empty;
            string keyCell = CreateCellKey(restoCell.Cell);

            if (restoCell.Value != null && restoCell.IsCustomTotal)
            {
                // запоминаем итоговую ячейку
                countValuesInGroup.Add(keyCell, new List<RestoFieldValueCell>());
                countValuesInGroup[keyCell].Add(restoCell);
            }
            else if (restoCell.Value != null && countValuesInGroup.ContainsKey(parentKey) && restoCell.IsValue)
            {
                countValuesInGroup[parentKey].Add(restoCell);

                if (countValuesInGroup.ContainsKey(keyCell))
                {
                    RemoveCell(keyCell, e);
                }
            }
            else if (restoCell.Value != null && countValuesInGroup.ContainsKey(keyCell) && restoCell.IsValue)
            {
                // если главная ячейка с итогами содержит только одно поле, то итоги удаляем
                RemoveCell(keyCell, e);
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

        /// <summary>
        /// Удаляем ячейку.
        /// </summary>
        private void RemoveCell(string key, [NotNull]PivotCustomFieldValueCellsEventArgs e)
        {
            if (countValuesInGroup[key].Count == 1 && !countValuesInGroup[key].First().IsRemoved)
            {
                e.Remove(countValuesInGroup[key].First().Cell);
                countValuesInGroup[key].First().IsRemoved = true;
            }
            countValuesInGroup.Remove(key);            
        }
    }
}
