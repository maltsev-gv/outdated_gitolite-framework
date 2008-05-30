using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.XtraGrid.Views.Grid;

namespace Resto.Framework.UI.Common
{
    public interface IRestoClipboardDataFormer
    {
        RestoClipboardData FormClipboardData(RestoClipboardOperationType operationType,
            GridView gridView);
    }
}
