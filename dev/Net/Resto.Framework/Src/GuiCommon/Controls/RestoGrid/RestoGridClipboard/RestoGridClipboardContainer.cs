using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.XtraGrid.Views.Grid;
using System.Collections;

namespace Resto.Framework.UI.Common
{
    public class RestoGridClipboardContainer
    {
        private List<Dictionary<string, object>> dataSource = 
            new List<Dictionary<string, object>>();
        private GridView gridView = null;

        public RestoGridClipboardContainer(GridView gridView)
        {
            this.gridView = gridView;           
        }

        public void CopyToClipboard()
        {

        }

        public void PasteFromClipBoard()
        {
            
        }
    }
}
