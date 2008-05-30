using System;
using System.Collections.Generic;
using System.Text;

namespace Resto.Framework.UI.Common
{
    public interface IRestoClipboard
    {
        void CopyToClipboard(RestoClipboardData data);
        RestoClipboardData LoadFromClipboard();
    }
}
