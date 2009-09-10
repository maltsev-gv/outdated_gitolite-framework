using DevExpress.XtraPivotGrid;
using DevExpress.XtraPivotGrid.Data;

namespace Resto.Framework.UI.Common
{
    public class PivotGridExternalDataSource : PivotGridNativeDataSource
    {
        public PivotGridExternalDataSource(PivotGridData pivotGridData)
            : base(pivotGridData)
        { }

        protected override object[] GetUniqueFieldValuesCore(PivotGridFieldBase field)
        {
            RestoPivotGridViewInfoData data = GridData as RestoPivotGridViewInfoData;
            if (data != null)
            {
                RestoPivotGrid grid = data.GridControl as RestoPivotGrid;
                if ((grid != null) && grid.IsCustomFieldUniqueValuesEnabled)
                {
                    return grid.GetCustomFieldUniqueValue(field);
                }
            }
            return base.GetUniqueFieldValuesCore(field);
        }
    }
}