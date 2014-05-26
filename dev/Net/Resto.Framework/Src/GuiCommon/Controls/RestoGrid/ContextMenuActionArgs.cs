using System;

using Resto.Framework.UI.Common;

// ReSharper disable CheckNamespace
namespace Resto.Framework.UI.Common
// ReSharper restore CheckNamespace
{
    public class ContextMenuActionArgs : EventArgs
    {
        public ContextMenuActionArgs(int rowHandle, ActionType action)
        {
            RowHandle = rowHandle;
            Action = action;
        }

        public ActionType Action { get; private set; }

        public int RowHandle { get; private set; }
    }
}