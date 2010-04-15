using System.Collections.Generic;
using DevExpress.XtraGrid.Views.Grid;

namespace Resto.Framework.UI.Common
{

    public interface IRestoClipboardDataLoader
    {
        List<object> LoadData(RestoClipboardData data,GridView gridView);
    }
}
