using DevExpress.XtraPivotGrid.Data;
using DevExpress.XtraPivotGrid.ViewInfo;

namespace Resto.Framework.UI.Common
{
    public class RestoPivotGridViewInfoData : PivotGridViewInfoData
    {
        public RestoPivotGridViewInfoData() : this(null) { }
        public RestoPivotGridViewInfoData(IViewInfoControl control)
            : base(control)
        { }

        public IViewInfoControl GridControl { get { return Control; } }

        protected override IPivotGridDataSource CreatePivotDataSource()
        {
            return string.IsNullOrEmpty(OLAPConnectionString) ? new PivotGridExternalDataSource(this) : base.CreatePivotDataSource();
        }
    }
}