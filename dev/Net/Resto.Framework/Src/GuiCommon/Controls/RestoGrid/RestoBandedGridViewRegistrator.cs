using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Registrator;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

// ReSharper disable CheckNamespace
namespace Resto.Framework.UI.Common
// ReSharper restore CheckNamespace
{
    /// <summary>
    /// Класс регистратор пользовательского вида таблицы DevExpress
    /// </summary>
    /// <remarks>
    /// Требуется по правилам DevExpress для собственной реализации наследоников <see cref="GridView"/>
    /// </remarks>
    public class RestoBandedGridViewRegistrator : GridInfoRegistrator
    {
        /// <summary>
        /// Уникальное имя вида (требуется по правилам DevExpress)
        /// </summary>
        public override string ViewName
        {
            get { return "RestoBandedGridView"; }
        }

        /// <summary>
        /// Создание пользовательского вида (требуется по правилам DevExpress)
        /// </summary>
        public override BaseView CreateView(GridControl grid)
        {
            return new RestoBandedGridView { GridControl = grid };
        }
    }
}