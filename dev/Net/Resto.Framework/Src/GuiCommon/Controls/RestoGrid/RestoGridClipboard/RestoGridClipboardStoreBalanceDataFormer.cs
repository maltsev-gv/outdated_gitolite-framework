using System.Collections;
using System.Collections.Generic;
using System;

namespace Resto.Framework.UI.Common
{
    public class RestoGridClipboardStoreBalanceDataFormer:RestoGridClipboardDataFormer
    {
        public RestoGridClipboardStoreBalanceDataFormer():base()
        {
        }

        protected override List<Dictionary<string, object>> FormClipboardData(IList data, List<RestoClipBoardGridColumn> columns)
        {
            if (data != null)
            {
                Type type = data.GetType();
                bool isRecordsByStore = type.IsGenericType && type.GetGenericArguments()[0] == typeof()
                foreach (object obj in data)
                {
                    if(data is )
                }
            }
            return base.FormClipboardData(data, columns);
        }
    }
}