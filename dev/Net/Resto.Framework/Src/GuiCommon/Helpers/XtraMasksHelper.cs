using System;
using System.Collections.Generic;
using System.Globalization;

using DevExpress.Data;
using DevExpress.Data.Mask;
using DevExpress.XtraEditors.Mask;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Utils;

namespace Resto.Framework.UI.Common
{
    internal static class XtraMasksHelper
    {
        private static readonly CultureInfo XLS_FORMATTING_CULTURE = new CultureInfo("en-US", false);

        internal static bool TryConvertColumnMaskToExcelMask(GridColumn clmn, out string excelMask)
        {
            excelMask = null;

            if (String.IsNullOrEmpty(clmn.DisplayFormat.FormatString))
                return false;

            switch (clmn.DisplayFormat.FormatType)
            {
                case FormatType.Numeric:
                    string xtraMask = NumericFormatter.Expand(
                        clmn.DisplayFormat.FormatString, XLS_FORMATTING_CULTURE);
                    if (!String.IsNullOrEmpty(xtraMask))
                    {
                        excelMask = xtraMask.Split(';')[0];
                    }
                    break;
                case FormatType.Custom:
                    if (clmn.UnboundType == UnboundColumnType.DateTime)
                    {
                        excelMask = clmn.DisplayFormat.FormatString;
                    }
                    break;
                case FormatType.DateTime:
                    if (clmn.DisplayFormat.FormatString.Length != 1)
                    {
                        excelMask = clmn.DisplayFormat.FormatString;
                    }
                    break;
                //case FormatType.None:
                default:
                    break;
            }

            return !String.IsNullOrEmpty(excelMask);
        }

        internal static Dictionary<int, string> BuildExcelMasksForGridView(GridView view)
        {
            Dictionary<int, string> result = new Dictionary<int, string>();
            foreach (GridColumn clmn in view.Columns)
            {
                if ((!clmn.Visible) || (clmn.VisibleIndex < 0) || (clmn.GroupIndex >= 0))
                    continue;

                string excelMask;
                if (TryConvertColumnMaskToExcelMask(clmn, out excelMask))
                {
                    result.Add(1 + view.GroupedColumns.Count + clmn.VisibleIndex, excelMask);
                }
            }
            return result;
        }
    }
}