using DevExpress.XtraBars;

// ReSharper disable CheckNamespace
namespace Resto.Framework.UI.Common
// ReSharper restore CheckNamespace
{
    /// <summary>
    /// Класс-тип для определения среди элементов контекстного меню
    /// элементов, созданных в таблице <see cref="RestoGrid"/>
    /// </summary>
    public sealed class RestoGridMenuItem : BarButtonItem
    {
        public RestoGridMenuItem(BarManager manager, string caption)
            : base(manager, caption)
        {
        }
    }
}