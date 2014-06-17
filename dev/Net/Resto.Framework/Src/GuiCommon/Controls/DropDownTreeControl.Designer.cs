using DevExpress.XtraEditors;
using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common
{
    public partial class DropDownTreeControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DropDownTreeControl));
            this.treeList = new DevExpress.XtraTreeList.TreeList();
            this.listColumn = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.imageCheckMarks = new System.Windows.Forms.ImageList(this.components);
            this.popupContainerEdit = new DevExpress.XtraEditors.PopupContainerEdit();
            this.popupContainerControl = new DevExpress.XtraEditors.PopupContainerControl();
            ((System.ComponentModel.ISupportInitialize)(this.treeList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.popupContainerEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.popupContainerControl)).BeginInit();
            this.popupContainerControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // treeList
            // 
            this.treeList.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.treeList.Columns.AddRange(new DevExpress.XtraTreeList.Columns.TreeListColumn[] {
            this.listColumn});
            resources.ApplyResources(this.treeList, "treeList");
            this.treeList.ImageIndexFieldName = "InMenu";
            this.treeList.KeyFieldName = "Id";
            this.treeList.Name = "treeList";
            this.treeList.OptionsBehavior.AllowExpandOnDblClick = false;
            this.treeList.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.treeList.OptionsView.ShowColumns = false;
            this.treeList.OptionsView.ShowIndicator = false;
            this.treeList.ParentFieldName = "ParentId";
            this.treeList.SelectImageList = this.imageCheckMarks;
            // 
            // listColumn
            // 
            this.listColumn.Caption = global::Resto.Framework.Properties.Resources.Developments;
            this.listColumn.FieldName = "Name";
            resources.ApplyResources(this.listColumn, "listColumn");
            this.listColumn.Name = "listColumn";
            this.listColumn.OptionsColumn.AllowEdit = false;
            this.listColumn.OptionsColumn.AllowMove = false;
            this.listColumn.OptionsColumn.AllowSort = false;
            // 
            // imageCheckMarks
            // 
            this.imageCheckMarks.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageCheckMarks.ImageStream")));
            this.imageCheckMarks.TransparentColor = System.Drawing.Color.Magenta;
            this.imageCheckMarks.Images.SetKeyName(0, "");
            this.imageCheckMarks.Images.SetKeyName(1, "");
            this.imageCheckMarks.Images.SetKeyName(2, "");
            // 
            // popupContainerEdit
            // 
            resources.ApplyResources(this.popupContainerEdit, "popupContainerEdit");
            this.popupContainerEdit.Name = "popupContainerEdit";
            this.popupContainerEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(((DevExpress.XtraEditors.Controls.ButtonPredefines)(resources.GetObject("popupContainerEdit.Properties.Buttons"))))});
            this.popupContainerEdit.Properties.PopupControl = this.popupContainerControl;
            this.popupContainerEdit.Properties.UsePopupControlMinSize = true;
            // 
            // popupContainerControl
            // 
            resources.ApplyResources(this.popupContainerControl, "popupContainerControl");
            this.popupContainerControl.Controls.Add(this.treeList);
            this.popupContainerControl.Name = "popupContainerControl";
            // 
            // DropDownTreeControl
            // 
            this.Appearance.BackColor = ((System.Drawing.Color)(resources.GetObject("DropDownTreeControl.Appearance.BackColor")));
            this.Appearance.Options.UseBackColor = true;
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.popupContainerEdit);
            this.Name = "DropDownTreeControl";
            ((System.ComponentModel.ISupportInitialize)(this.treeList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.popupContainerEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.popupContainerControl)).EndInit();
            this.popupContainerControl.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraTreeList.TreeList treeList;
        private System.Windows.Forms.ImageList imageCheckMarks;
        private DevExpress.XtraTreeList.Columns.TreeListColumn listColumn;

        private PopupContainerEdit popupContainerEdit;
        private PopupContainerControl popupContainerControl;
    }
}
