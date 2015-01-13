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
            var data = GridData as RestoPivotGridViewInfoData;
            if (data != null)
            {
                var grid = data.GridControl as RestoPivotGrid;
                if ((grid != null) && grid.IsCustomFieldUniqueValuesEnabled)
                {
                    values = grid.GetCustomFieldUniqueValue(field);
                }
            }
            return values ?? base.GetUniqueFieldValuesCore(field, sortValues);
        }
    }
}