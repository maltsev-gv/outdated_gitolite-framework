using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Nodes;

namespace Resto.Framework.UI.Common
{
    public partial class DropDownTreeControl : XtraUserControl
    {
        #region Delegates

        public delegate void BeforOpen();
        public delegate void Closed();
        public delegate void Updated(bool closed);

        #endregion
        
        public event BeforOpen OnBeforOpen;
        public event Closed OnClosed;
        public event Updated OnUpdated;

        private bool inheritChecking = true;

        public DropDownTreeControl()
        {
            InitializeComponent();

            this.treeList.GetStateImage += new DevExpress.XtraTreeList.GetStateImageEventHandler(this.treeList1_GetStateImage);
            this.treeList.MouseDown += new System.Windows.Forms.MouseEventHandler(this.treeList1_MouseDown);
            this.treeList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.treeList1_KeyDown);

            this.popupContainerEdit.Popup += new System.EventHandler(this.popupContainerEditGroup_Popup);
            this.popupContainerEdit.Closed += new ClosedEventHandler(popupContainerEditGroup_Closed);
        }

        [DefaultValue(true)]
        [Browsable(true)]
        public bool InheritChecking
        {
            get { return inheritChecking; }
            set { inheritChecking = value; }
        }

        public TreeList TreeList
        {
            get { return treeList; }
            set { treeList = value; }
        }

        /// <summary>
        /// Признак необходимости предотвращения скрытия popup контрола при клике на свободном месте внутри данного контрола
        /// </summary>
        [Description("Если true, предотвращает скрытие контрола при клике на свободном месте внутри данного контрола")]
        public bool PopupClosingOnEmptyHitDisabled
        {
            get;
            set;
        }

        public void SetCaption(String caption)
        {
            popupContainerEdit.Text = caption;
            popupContainerEdit.ToolTip = caption;
        }

        private void popupContainerEditGroup_Popup(object sender, EventArgs e)
        {
            if (OnBeforOpen != null)
                OnBeforOpen();
        }

        void popupContainerEditGroup_Closed(object sender, ClosedEventArgs e)
        {
            if (OnClosed != null)
                OnClosed();
            if (OnUpdated != null)
                OnUpdated(true);
        }

        #region TreeList

        // TODO нужно что-то сделать с этим багом
        public void InitFirst()
        {
            //Без этого шаманизма дерево нормально не инициализируется 
            //см. http://www.devexpress.com/Support/Center/p/Q107848.aspx?searchtext=TreeList+DataSource+popup&tid=4b2d6f97-c4ae-48fc-87f6-8c5da6541e40&pid=-1
            Size s1 = popupContainerEdit.Size;
            this.popupContainerEdit.Properties.PopupControl = this.popupContainerControl;
            Size s2 = popupContainerControl.Size;
            popupContainerEdit.Size = new Size(0, 0);
            popupContainerControl.Size = new Size(0, 0);
            this.popupContainerEdit.Popup -= new System.EventHandler(this.popupContainerEditGroup_Popup);
            this.popupContainerEdit.Closed -= new ClosedEventHandler(popupContainerEditGroup_Closed);
            popupContainerEdit.ShowPopup();
            popupContainerEdit.CancelPopup();
            this.popupContainerEdit.Popup += new System.EventHandler(this.popupContainerEditGroup_Popup);
            this.popupContainerEdit.Closed += new ClosedEventHandler(popupContainerEditGroup_Closed);
            popupContainerControl.Size = s2;
            popupContainerEdit.Size = s1;
        }

        /// <summary>
        /// <para>Обновляет свойство объекта <see cref="TreeList" />, если в этом есть необходимость.</para>
        /// <para>Необходимость есть, если коллекция элементов в действительности изменилась.</para>
        /// </summary>
        /// <param name="newDataSource">Новая коллекция элементов</param>
        /// <returns>true, если обновление свойства произошло и false в противном случае</returns>
        public bool ResetDataSourceIfNecessary(IEnumerable<TreeNode> newDataSource)
        {
            IEnumerable<TreeNode> currentDataSource = TreeList.DataSource as IEnumerable<TreeNode>;
            bool reset = currentDataSource == null
                         || !HaveEqualContent(currentDataSource, newDataSource);
            if (reset)
            {
                TreeList.DataSource = newDataSource;
            }
            return reset;
        }

        /// <summary>
        /// Сравнивает две коллекции элементов без учета порядка их следования
        /// </summary>
        private bool HaveEqualContent(IEnumerable<TreeNode> nodesCollection1, IEnumerable<TreeNode> nodesCollection2)
        {
            bool result = nodesCollection1 == nodesCollection2;

            if (!result)
            {
                result = true;

                if (nodesCollection1 == null || nodesCollection2 == null || nodesCollection1.Count() != nodesCollection2.Count())
                {
                    result = false;
                }
                else
                {
                    foreach (var node in nodesCollection1)
                    {
                        if (!nodesCollection2.Contains(node))
                        {
                            result = false;
                            break;
                        }
                    }
                }
            }

            return result;
        }

        public void UpdateTreeList(bool bFirstUpdate)
        {
            if(!bFirstUpdate)
                return;

            UpdateTreeListData(bFirstUpdate);
            treeList.RefreshDataSource();
        }

        public void UpdateTreeListData(bool bFirstUpdate)
        {
            for(int i = 0; i < treeList.Nodes.Count; i++)
            {
                UpdateNode(treeList.Nodes[i], bFirstUpdate);
            }
        }

        private void UpdateNode(TreeListNode node, bool bFirstUpdate)
        {
            TreeNode treeNode = node.Tag as TreeNode;
            if (!bFirstUpdate || treeNode == null)
            {
                treeNode = (TreeNode) treeList.GetDataRecordByNode(node);
                treeNode.TreeListNode = node;
                node.Tag = treeNode;
            }

            node.Visible = treeNode.Visible;

            int visibleCount = 0;
            int countGroupNodes = 0;
            for (int i = 0; i < node.Nodes.Count; i++)
            {
                UpdateNode(node.Nodes[i], bFirstUpdate);
                if (node.Nodes[i].Visible)
                {
                    visibleCount++;
                    if ((node.Nodes[i].Tag as TreeNode).IsGroupNode())
                        countGroupNodes++; 
                }

            } 
            
            if (bFirstUpdate)
            {
                SetCheckedParentNodes(node, treeNode.InMenu);
            }
            
            if (bFirstUpdate && treeNode.IsGroupNode())
            {
                if (visibleCount == 0)
                {
                    node.Visible = false;
                    treeNode.Visible = false;
                }
                if (countGroupNodes == 0)
                {
                    node.Expanded = false;
                }
                else
                {
                    node.Expanded = true;
                }
            }
        }

        private TreeNode GetTreeNode(TreeListNode node)
        {
            TreeNode treeNode = node.Tag as TreeNode; 
            if(treeNode != null)
                return treeNode;
            treeNode = (TreeNode)treeList.GetDataRecordByNode(node);
            treeNode.TreeListNode = node;
            node.Tag = treeNode;
            return treeNode;
        }

        private CheckState GetCheckState(TreeListNode node)
        {
            return GetTreeNode(node).InMenu;
        }

        private void SetCheckState(TreeListNode node, CheckState state)
        {
            GetTreeNode(node).InMenu = state;
        }

        public List<TreeNode> GetCheckedNodes(TreeListNode node)
        {
            var checkedNodes = new List<TreeNode>();
            var treeNode = GetTreeNode(node);
            
            if (!treeNode.Visible)
                return checkedNodes;

            if (treeNode.IsGroupNode())
            {
                if (treeNode.InMenu == CheckState.Checked)
                {
                    checkedNodes.Add(treeNode);
                    return checkedNodes;
                }
                else if (treeNode.InMenu == CheckState.Unchecked)
                {
                    return checkedNodes;
                }
                else
                {
                    foreach (TreeListNode n in node.Nodes)
                    {
                        checkedNodes.AddRange(GetCheckedNodes(n));
                    }
                }
            }
            else
            {
                if (treeNode.InMenu == CheckState.Checked)
                {
                    checkedNodes.Add(treeNode);
                    return checkedNodes;
                }
            }
            return checkedNodes;
        }

        public void SetCheckedNode(TreeListNode node)
        {
            CheckState check = GetCheckState(node);
            if (check == CheckState.Indeterminate || check == CheckState.Unchecked)
                check = CheckState.Checked;
            else
                check = CheckState.Unchecked;
            SetCheckedNode(node, check);
        }

        public void SetCheckedNode(TreeListNode node, CheckState check)
        {
            treeList.BeginUpdate();
            SetCheckState(node, check);
            SetCheckedChildNodes(node, check);
            SetCheckedParentNodes(node, check);
            treeList.EndUpdate();
        }

        private void SetCheckedChildNodes(TreeListNode node, CheckState check)
        {
            if (!inheritChecking)
                return;
            for (int i = 0; i < node.Nodes.Count; i++)
            {
                //if (!GetTreeNode(node.Nodes[i]).Visible)
                //    continue;
                SetCheckState(node.Nodes[i], check);
                SetCheckedChildNodes(node.Nodes[i], check);
            }
        }


        private void SetCheckedParentNodes(DevExpress.XtraTreeList.Nodes.TreeListNode node, CheckState check)
        {
            if(!inheritChecking)
                return;
            if (node.ParentNode != null)
            {
                bool b = false;
                CheckState state;
                for (int i = 0; i < node.ParentNode.Nodes.Count; i++)
                {
                    if (!node.ParentNode.Nodes[i].Visible)
                        continue;
                    state = GetCheckState(node.ParentNode.Nodes[i]);
                    if (!check.Equals(state))
                    {
                        b = !b;
                        break;
                    }
                }
                SetCheckState(node.ParentNode, b ? CheckState.Indeterminate : check);
                SetCheckedParentNodes(node.ParentNode, check);
            }
        }

        private void treeList1_GetStateImage(object sender, DevExpress.XtraTreeList.GetStateImageEventArgs e)
        {
            CheckState check = GetCheckState(e.Node);
            if (check == CheckState.Unchecked)
                e.NodeImageIndex = 0;
            else if (check == CheckState.Checked)
                e.NodeImageIndex = 1;
            else e.NodeImageIndex = 2;
        }

        private void treeList1_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyData == Keys.Space)
            {
                SetCheckedNode(treeList.FocusedNode);
                if (OnClosed != null)
                    OnClosed();
                if (OnUpdated != null)
                    OnUpdated(false);
            }
        }

        private void treeList1_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                DevExpress.XtraTreeList.TreeListHitInfo hInfo = treeList.CalcHitInfo(new Point(e.X, e.Y));
                if (hInfo.HitInfoType == HitInfoType.Column)
                {
                    return;
                }
                if (hInfo == null || hInfo.Node == null)
                {
                    if(!PopupClosingOnEmptyHitDisabled)
                    {
                        popupContainerEdit.ClosePopup();
                    }
                    return;
                }
                if (hInfo.HitInfoType == HitInfoType.SelectImage)//StateImage)
                    SetCheckedNode(hInfo.Node);
                if (OnClosed != null)
                    OnClosed();
                if (OnUpdated != null)
                    OnUpdated(false);
            }
        }

        #endregion

        public abstract class TreeNode
        {
            protected CheckState inMenu;
            protected string name;
            protected Guid? parentGuid;
            protected Guid? thisId;
            private Boolean visible = true;
            private DevExpress.XtraTreeList.Nodes.TreeListNode treeListNode;

            public TreeNode(Guid? thisId, Guid? parentGuid, CheckState inMenu, string name)
            {
                this.thisId = thisId;
                this.parentGuid = parentGuid;
                this.inMenu = inMenu;
                this.name = name;
            }

            public string Name
            {
                get { return name; }
            }

            public CheckState InMenu
            {
                get { return inMenu; }
                set { inMenu = value; }
            }

            public Guid Id
            {
                get { return thisId.HasValue ? thisId.Value : Guid.Empty; }
            }

            public Guid? ParentId
            {
                get
                {
                    if (parentGuid.HasValue)
                        return parentGuid;
                    return Guid.Empty;
                }
            }

            public Boolean Visible
            {
                get { return visible; }
                set { visible = value; }
            }

            public DevExpress.XtraTreeList.Nodes.TreeListNode TreeListNode
            {
                get { return treeListNode; }
                set { treeListNode = value; }
            }

            abstract public Boolean IsGroupNode();
        }
    }
}