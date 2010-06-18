using System;
using System.Windows.Forms;
using DevExpress.XtraTreeList.Nodes;

namespace Resto.Framework.UI.Common.Tree
{
    public class NodeCheckStateChangedEventArgs : EventArgs
    {
        protected NodeCheckStateChangedEventArgs() {}

        public NodeCheckStateChangedEventArgs(TreeListNode node, CheckState state)
        {
            Node = node;
            State = state;
        }

        public TreeListNode Node { get; protected set; }

        public CheckState State { get; protected set; }
    }
}