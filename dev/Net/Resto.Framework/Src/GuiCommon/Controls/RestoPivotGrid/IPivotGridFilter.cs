using System.Collections.Generic;
using DevExpress.XtraPivotGrid;
using JetBrains.Annotations;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Интерфейс для фильтрации данных в <see cref="RestoPivotGrid"/>-
    /// 
    /// </summary>
    public interface IPivotGridFilter
    {
        /// <summary>
        /// Вкл./выклю. фильтр.
        /// </summary>
        bool Enable { set; }

        /// <summary>
        /// Метод выполняется перед фильтрацией.
        /// </summary>
        void Prepare([NotNull] PivotCustomFieldValueCellsEventArgs e);

        /// <summary>
        /// Возвращает ячейку, которую нужно удалить (удаление ячейки приводит к удалению всей строки).
        /// </summary>
        List<FieldValueCell> GetUnnecessaryCell([NotNull] FieldValueCell cell);
    }


}
