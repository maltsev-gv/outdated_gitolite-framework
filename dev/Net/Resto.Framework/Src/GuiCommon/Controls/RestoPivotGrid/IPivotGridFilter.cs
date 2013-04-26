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
        /// Фильтрация данннных.
        /// </summary>
        void Filter([NotNull] RestoFieldValueCell cell, [NotNull] PivotCustomFieldValueCellsEventArgs e);
    }


}
