using System;
using System.Collections.Generic;
using System.Globalization;

using DevExpress.Data;
using DevExpress.XtraEditors.Mask;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Utils;

namespace Resto.Framework.UI.Common
{
    internal static class XtraMasksHelper
    {
        private static readonly CultureInfo XLS_FORMATTING_CULTURE = new CultureInfo("en-US", false);

        private static readonly object syncObj = new object();

        internal static bool TryConvertColumnMaskToExcelMask(GridColumn clmn, out string excelMask)
        {
            lock (syncObj)
            {
                excelMask = null;

                if (String.IsNullOrEmpty(clmn.DisplayFormat.FormatString))
                    return false;

                switch (clmn.DisplayFormat.FormatType)
                {
                    case FormatType.Numeric:
                        string xtraMask = NumericFormatter.Expand(clmn.DisplayFormat.FormatString,
                                                                  XLS_FORMATTING_CULTURE);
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
                    case FormatType.None:
                    default:
                        break;
                }

                return !String.IsNullOrEmpty(excelMask);
            }
        }

        internal static Dictionary<int, string> BuildExcelMasksForGridView(GridView view)
        {
            lock (syncObj)
            {
                Dictionary<int, string> result = new Dictionary<int, string>();
                foreach (GridColumn clmn in view.Columns)
                {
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
}