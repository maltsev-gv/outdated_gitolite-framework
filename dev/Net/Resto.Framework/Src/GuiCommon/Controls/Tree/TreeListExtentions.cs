using System.Diagnostics.Contracts;
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Nodes;
using JetBrains.Annotations;

namespace Resto.Framework.UI.Common.Tree
{
    public static class TreeListExtentions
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
    }
}