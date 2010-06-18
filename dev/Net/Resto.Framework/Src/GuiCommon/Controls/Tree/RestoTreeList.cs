using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Nodes;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common.Tree
{
    public partial class RestoTreeList : TreeList
    {
        #region Fields
        private readonly Dictionary<TreeListNode, CheckState> checkedNodes = new Dictionary<TreeListNode, CheckState>();
        private bool enableChecking;
        #endregion

        #region Constructor
        public RestoTreeList()
        {
            InitializeComponent();
            AddCheckImages();
        }
        #endregion

        #region Properties
        [DefaultValue(false)]
        [Category("Behavior")]
        [Description("Enable checking.")]
        public virtual bool EnableChecking
        {
            get { return enableChecking; }
            set
            {
                enableChecking = value;
                StateImageList = enableChecking ? imageList : null;
                Invalidate();
            }
        }
        #endregion

        #region Events

        public EventHandler<NodeCheckStateChangedEventArgs> NodeCheckStateChanged;

        protected virtual void OnNodeCheckStateChanged(NodeCheckStateChangedEventArgs args)
        {
            var handler = NodeCheckStateChanged;
            if (handler != null)
                handler(this, args);
        }
        #endregion

        #region Public Methods
        public virtual CheckState GetCheckState(TreeListNode node)
        {
            return checkedNodes.ContainsKey(node) ? checkedNodes[node] : CheckState.Unchecked;
        }
        public virtual void SetCheckState(TreeListNode node, CheckState state)
        {
            if (GetCheckState(node) != state)
            {
                BeginUpdate();
                checkedNodes[node] = state;
                OnNodeCheckStateChanged(new NodeCheckStateChangedEventArgs(node, state));
                SetCheckStateForChildNodes(node, state);
                SetCheckStateForParentNodes(node, state);
                EndUpdate();
            }
        }
        public virtual void ChangeCheckState(TreeListNode node)
        {
            SetCheckState(node, GetCheckState(node) == CheckState.Unchecked ? CheckState.Checked : CheckState.Unchecked);
        }
        #endregion

        #region Private Methods
        private void AddCheckImages()
        {
            Size size = new Size(16, 16);
            imageList.Images.Add("checked", DrawUtil.DrawCheckBox(size, true));
            imageList.Images.Add("unchecked", DrawUtil.DrawCheckBox(size, false));
            imageList.Images.Add("indeterminate", DrawUtil.DrawCheckBox(size, null));
        }

        protected virtual void SetCheckStateForChildNodes(TreeListNode node, CheckState state)
        {
            if (node.Nodes != null)
            {
                foreach (TreeListNode child in node.Nodes)
                {
                    if (GetCheckState(child) != state)
                    {
                        checkedNodes[child] = state;
                        OnNodeCheckStateChanged(new NodeCheckStateChangedEventArgs(child, state));
                        SetCheckStateForChildNodes(child, state);
                    }
                }
            }
        }

        protected virtual void SetCheckStateForParentNodes(TreeListNode node, CheckState state)
        {
            if (node.ParentNode != null)
            {
                bool indeterminate = node.ParentNode.Nodes.Cast<TreeListNode>().Any(child => state != GetCheckState(child));
                CheckState parentState = indeterminate ? CheckState.Indeterminate : state;
                if (GetCheckState(node.ParentNode) != parentState)
                {
                    checkedNodes[node.ParentNode] = parentState;
                    OnNodeCheckStateChanged(new NodeCheckStateChangedEventArgs(node.ParentNode, parentState));
                    SetCheckStateForParentNodes(node.ParentNode, state);
                }
            }
        }

        #endregion

        #region Event Handlers
        private void RestoTreeList_GetStateImage(object sender, GetStateImageEventArgs e)
        {
            if (!enableChecking)
                e.NodeImageIndex = -1;
            else
            {
                switch (GetCheckState(e.Node))
                {
                    case CheckState.Checked:
                        e.NodeImageIndex = 0;
                        break;
                    case CheckState.Unchecked:
                        e.NodeImageIndex = 1;
                        break;
                    case CheckState.Indeterminate:
                        e.NodeImageIndex = 2;
                        break;
                    default:
                        throw new RestoException();
                }
            }
        }
        private void RestoTreeList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Space)
                ChangeCheckState(FocusedNode);
        }
        private void RestoTreeList_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                TreeListHitInfo hitInfo = CalcHitInfo(new Point(e.X, e.Y));
                if (hitInfo.HitInfoType == HitInfoType.StateImage)
                    ChangeCheckState(hitInfo.Node);
            }
        }
        #endregion

    }
}
