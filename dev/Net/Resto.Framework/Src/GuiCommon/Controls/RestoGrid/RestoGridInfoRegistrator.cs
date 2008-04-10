using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Registrator;
using DevExpress.XtraGrid.Views.Base;

namespace Resto.Framework.UI.Common
{
    public class RestoGridInfoRegistrator : GridInfoRegistrator
    {
        public override string ViewName { get { return "RestoGridView"; } }
        public override BaseView CreateView(GridControl grid)
        {
            var view = new RestoGridView();
            view.SetGridControl(grid);
            return view;
        }
    }
}
