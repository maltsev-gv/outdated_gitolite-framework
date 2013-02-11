using DevExpress.XtraPivotGrid;
using DevExpress.XtraPivotGrid.Data;

namespace Resto.Framework.UI.Common
{
    public class PivotGridExternalDataSource : PivotGridNativeDataSource
    {
        public PivotGridExternalDataSource(PivotGridData pivotGridData)
            : base(pivotGridData)
        { }

        protected override object[] GetUniqueFieldValuesCore(PivotGridFieldBase field, bool sortValues)
        {
            object[] values = null;
            RestoPivotGridViewInfoData data = GridData as RestoPivotGridViewInfoData;
            if (data != null)
            {
                RestoPivotGrid grid = data.GridControl as RestoPivotGrid;
                if ((grid != null) && grid.IsCustomFieldUniqueValuesEnabled)
                {
                    values = grid.GetCustomFieldUniqueValue(field);
                }
            }
            return values ?? base.GetUniqueFieldValuesCore(field, sortValues);
        }
    }
}