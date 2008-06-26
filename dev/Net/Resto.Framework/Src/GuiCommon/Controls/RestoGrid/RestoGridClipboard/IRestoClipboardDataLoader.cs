using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.XtraGrid.Views.Grid;

namespace Resto.Framework.UI.Common
{

    public interface IRestoClipboardDataLoader
    {
        List<int> LoadData(RestoClipboardData data,GridView gridView);
        event RestoClipboardPasteRecordDelegate PasteRecord;        
    }
}
