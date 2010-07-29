using System.Collections.Generic;
using DevExpress.XtraGrid.Views.Grid;

namespace Resto.Framework.UI.Common
{

    public interface IRestoClipboardDataLoader
    {
        List<int> LoadData(RestoClipboardData data, RestoGridClipboard clipboard, GridView gridView);
    }
}
