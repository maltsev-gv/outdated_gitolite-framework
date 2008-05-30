using System;
using System.Collections.Generic;
using System.Text;

namespace Resto.Framework.UI.Common
{
    public class RestoClipboardData
    {
        private List<Dictionary<string, object>> dataSource =
            new List<Dictionary<string, object>>();

        public List<Dictionary<string, object>> DataSource
        {
            get { return dataSource; }
            set { dataSource = value; }
        }

        private List<int> clipboardDataIndexes = new List<int>();

        public List<int> ClipboardDataIndexes
        {
            get { return clipboardDataIndexes; }
            set { clipboardDataIndexes = value; }
        }
    }
}
