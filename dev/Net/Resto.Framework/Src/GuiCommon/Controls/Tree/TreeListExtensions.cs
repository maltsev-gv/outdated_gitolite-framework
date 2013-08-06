using System.Diagnostics.Contracts;
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList.Nodes.Operations;
using JetBrains.Annotations;

namespace Resto.Framework.UI.Common.Tree
{
    public static class TreeListExtensions
    {
        public static T GetFocusedRecord<T>([NotNull]this TreeList treeList) where T : class 
        {
            Contract.Requires(treeList != null);

            if(treeList.FocusedNode == null)
            {
                return null;
            }
            return GetRecord<T>(treeList, treeList.FocusedNode);
        }

        public static T GetRecord<T>([NotNull]this TreeList treeList, [NotNull]TreeListNode node) where T : class
        {
            Contract.Requires(treeList != null);
            Contract.Requires(node != null);

            if (treeList.FocusedNode == null)
            {
                return null;
            }
            return treeList.GetDataRecordByNode(node) as T;
        }

        /// <summary>
        /// Set "Expanded" property of every node with level less or equal than given level
        /// </summary>
        /// <param name="treeList"></param>
        /// <param name="expanded">Value of "Expanded" property for nodes handling</param>
        /// <param name="level">Threshold level</param>
        public static void CollapseExpandToLevel([NotNull] this TreeList treeList, bool expanded, int level)
        {
            var op = new TreeListOperationCollapseExpandToLevel(expanded, level);
            treeList.NodesIterator.DoOperation(op);
        }

        private sealed class TreeListOperationCollapseExpandToLevel : TreeListOperation
        {
            private readonly bool expanded;
            private readonly int level;
            public TreeListOperationCollapseExpandToLevel(bool expanded, int level)
            {
                this.expanded = expanded;
                this.level = level;
            }
            public override void Execute(TreeListNode node)
            {
                if (node.Level <= level)
                    node.Expanded = expanded;
            }
        }

        /// <summary>
        /// Set "Visible" property of all nodes
        /// </summary>
        /// <param name="treeList"></param>
        /// <param name="visible">Value of "Visible" property for nodes handling</param>
        public static void HideShowAllRecords([NotNull] this TreeList treeList, bool visible)
        {
            var op = new TreeListOperationHideShowAllRecords(visible);
            treeList.NodesIterator.DoOperation(op);
        }

        private sealed class TreeListOperationHideShowAllRecords : TreeListOperation
        {
            private readonly bool visible;
            public TreeListOperationHideShowAllRecords(bool visible)
            {
                this.visible = visible;
            }

            public override void Execute(TreeListNode node)
            {
                node.Visible = visible;
            }
        }
    }
}