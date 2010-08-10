using System;
using System.Windows.Forms;
using DevExpress.XtraTreeList.Nodes;

namespace Resto.Framework.UI.Common.Tree
{
    /// <summary>
    /// Параметр события изменения метки узла.
    /// </summary>
    public class NodeCheckStateChangedEventArgs : EventArgs
    {
        protected NodeCheckStateChangedEventArgs() {}

        /// <summary>
        /// Конструктор.
        /// </summary>
        /// <param name="node">Узел, для которого произошло событие.</param>
        /// <param name="state">Состояние метки.</param>
        public NodeCheckStateChangedEventArgs(TreeListNode node, CheckState state)
        {
            Node = node;
            State = state;
        }
        
        /// <summary>
        /// Возвращает узел, для которого произошло событие.
        /// </summary>
        public TreeListNode Node { get; protected set; }

        /// <summary>
        /// Возвращает состояние метки.
        /// </summary>
        public CheckState State { get; protected set; }
    }
}