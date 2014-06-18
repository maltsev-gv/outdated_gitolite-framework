using DevExpress.Utils;
using Resto.Framework.Properties;
using Resto.Framework.UI.Common;

namespace Resto.Framework.UI.Common
{
    partial class RestoDoubleList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RestoDoubleList));
            Resto.Framework.UI.Common.DefaultMenuItemsFactory defaultMenuItemsFactory2 = new Resto.Framework.UI.Common.DefaultMenuItemsFactory();
            Resto.Framework.UI.Common.DefaultMenuItemsFactory defaultMenuItemsFactory1 = new Resto.Framework.UI.Common.DefaultMenuItemsFactory();
            this.gridFrom = new Resto.Framework.UI.Common.RestoGrid();
            this.gvFirst = new Resto.Framework.UI.Common.RestoGridView();
            this.sbRemove = new DevExpress.XtraEditors.SimpleButton();
            this.sbAdd = new DevExpress.XtraEditors.SimpleButton();
            this.gridTo = new Resto.Framework.UI.Common.RestoGrid();
            this.gvSecond = new Resto.Framework.UI.Common.RestoGridView();
            this.teFilterFrom = new Resto.Framework.UI.Common.RestoTextEdit();
            this.sbFilterFromClear = new DevExpress.XtraEditors.SimpleButton();
            this.sbFilterToClear = new DevExpress.XtraEditors.SimpleButton();
            this.teFilterTo = new Resto.Framework.UI.Common.RestoTextEdit();
            this.sbAddAll = new DevExpress.XtraEditors.SimpleButton();
            this.sbRemoveAll = new DevExpress.XtraEditors.SimpleButton();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.gridFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvFirst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSecond)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.teFilterFrom.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.teFilterTo.Properties)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gridFrom
            // 
            resources.ApplyResources(this.gridFrom, "gridFrom");
            this.tableLayoutPanel1.SetColumnSpan(this.gridFrom, 3);
            this.gridFrom.ColumnsRemovingAvailable = true;
            this.gridFrom.EmptyGridLabel = global::Resto.Framework.Properties.Resources.TheListIsEmpty;
            this.gridFrom.MainView = this.gvFirst;
            this.gridFrom.MenuItemsFactory = defaultMenuItemsFactory2;
            this.gridFrom.Name = "gridFrom";
            this.gridFrom.RestoreLayout = true;
            this.tableLayoutPanel1.SetRowSpan(this.gridFrom, 6);
            this.gridFrom.SaveLayout = false;
            this.gridFrom.ShowAddMenuItem = false;
            this.gridFrom.ShowClipboardMenu = false;
            this.gridFrom.ShowContextMenu = false;
            this.gridFrom.ShowDeleteMenuItem = false;
            this.gridFrom.ShowEditMenuItem = false;
            this.gridFrom.UseMultyColumnSortHelper = false;
            this.gridFrom.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvFirst});
            this.gridFrom.DoubleClick += new System.EventHandler(this.gridFrom_DoubleClick);
            // 
            // gvFirst
            // 
            this.gvFirst.AllowCopy = false;
            this.gvFirst.AllowCut = false;
            this.gvFirst.AllowPaste = false;
            this.gvFirst.Appearance.FocusedCell.BackColor = ((System.Drawing.Color)(resources.GetObject("gvFirst.Appearance.FocusedCell.BackColor")));
            this.gvFirst.Appearance.FocusedCell.ForeColor = ((System.Drawing.Color)(resources.GetObject("gvFirst.Appearance.FocusedCell.ForeColor")));
            this.gvFirst.Appearance.FocusedCell.Options.UseBackColor = true;
            this.gvFirst.Appearance.FocusedCell.Options.UseForeColor = true;
            this.gvFirst.Appearance.FocusedRow.BackColor = ((System.Drawing.Color)(resources.GetObject("gvFirst.Appearance.FocusedRow.BackColor")));
            this.gvFirst.Appearance.FocusedRow.ForeColor = ((System.Drawing.Color)(resources.GetObject("gvFirst.Appearance.FocusedRow.ForeColor")));
            this.gvFirst.Appearance.FocusedRow.Options.UseBackColor = true;
            this.gvFirst.Appearance.FocusedRow.Options.UseForeColor = true;
            this.gvFirst.Appearance.HideSelectionRow.BackColor = ((System.Drawing.Color)(resources.GetObject("gvFirst.Appearance.HideSelectionRow.BackColor")));
            this.gvFirst.Appearance.HideSelectionRow.ForeColor = ((System.Drawing.Color)(resources.GetObject("gvFirst.Appearance.HideSelectionRow.ForeColor")));
            this.gvFirst.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.gvFirst.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.gvFirst.Appearance.HorzLine.BackColor = ((System.Drawing.Color)(resources.GetObject("gvFirst.Appearance.HorzLine.BackColor")));
            this.gvFirst.Appearance.HorzLine.ForeColor = ((System.Drawing.Color)(resources.GetObject("gvFirst.Appearance.HorzLine.ForeColor")));
            this.gvFirst.Appearance.HorzLine.Options.UseBackColor = true;
            this.gvFirst.Appearance.HorzLine.Options.UseForeColor = true;
            this.gvFirst.Appearance.OddRow.BackColor = ((System.Drawing.Color)(resources.GetObject("gvFirst.Appearance.OddRow.BackColor")));
            this.gvFirst.Appearance.OddRow.Options.UseBackColor = true;
            this.gvFirst.Appearance.SelectedRow.BackColor = ((System.Drawing.Color)(resources.GetObject("gvFirst.Appearance.SelectedRow.BackColor")));
            this.gvFirst.Appearance.SelectedRow.ForeColor = ((System.Drawing.Color)(resources.GetObject("gvFirst.Appearance.SelectedRow.ForeColor")));
            this.gvFirst.Appearance.SelectedRow.Options.UseBackColor = true;
            this.gvFirst.Appearance.SelectedRow.Options.UseForeColor = true;
            this.gvFirst.GridControl = this.gridFrom;
            this.gvFirst.Name = "gvFirst";
            this.gvFirst.OptionsBehavior.Editable = false;
            this.gvFirst.OptionsCustomization.AllowColumnMoving = false;
            this.gvFirst.OptionsCustomization.AllowFilter = false;
            this.gvFirst.OptionsCustomization.AllowGroup = false;
            this.gvFirst.OptionsFilter.AllowColumnMRUFilterList = false;
            this.gvFirst.OptionsFilter.AllowFilterEditor = false;
            this.gvFirst.OptionsFilter.AllowMRUFilterList = false;
            this.gvFirst.OptionsMenu.EnableColumnMenu = false;
            this.gvFirst.OptionsMenu.EnableFooterMenu = false;
            this.gvFirst.OptionsMenu.EnableGroupPanelMenu = false;
            this.gvFirst.OptionsView.EnableAppearanceOddRow = true;
            this.gvFirst.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never;
            this.gvFirst.OptionsView.ShowGroupPanel = false;
            this.gvFirst.OptionsView.ShowIndicator = false;
            // 
            // sbRemove
            // 
            resources.ApplyResources(this.sbRemove, "sbRemove");
            this.sbRemove.Name = "sbRemove";
            this.sbRemove.Click += new System.EventHandler(this.sbRemove_Click);
            // 
            // sbAdd
            // 
            resources.ApplyResources(this.sbAdd, "sbAdd");
            this.sbAdd.Name = "sbAdd";
            this.sbAdd.Click += new System.EventHandler(this.sbAdd_Click);
            // 
            // gridTo
            // 
            resources.ApplyResources(this.gridTo, "gridTo");
            this.tableLayoutPanel1.SetColumnSpan(this.gridTo, 3);
            this.gridTo.ColumnsRemovingAvailable = true;
            this.gridTo.EmptyGridLabel = global::Resto.Framework.Properties.Resources.TheListIsEmpty;
            this.gridTo.MainView = this.gvSecond;
            this.gridTo.MenuItemsFactory = defaultMenuItemsFactory1;
            this.gridTo.Name = "gridTo";
            this.gridTo.RestoreLayout = true;
            this.tableLayoutPanel1.SetRowSpan(this.gridTo, 6);
            this.gridTo.SaveLayout = false;
            this.gridTo.ShowAddMenuItem = false;
            this.gridTo.ShowClipboardMenu = false;
            this.gridTo.ShowContextMenu = false;
            this.gridTo.ShowDeleteMenuItem = false;
            this.gridTo.ShowEditMenuItem = false;
            this.gridTo.UseMultyColumnSortHelper = false;
            this.gridTo.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvSecond});
            this.gridTo.DoubleClick += new System.EventHandler(this.gridTo_DoubleClick);
            // 
            // gvSecond
            // 
            this.gvSecond.AllowCopy = false;
            this.gvSecond.AllowCut = false;
            this.gvSecond.AllowPaste = false;
            this.gvSecond.Appearance.FocusedCell.BackColor = ((System.Drawing.Color)(resources.GetObject("gvSecond.Appearance.FocusedCell.BackColor")));
            this.gvSecond.Appearance.FocusedCell.ForeColor = ((System.Drawing.Color)(resources.GetObject("gvSecond.Appearance.FocusedCell.ForeColor")));
            this.gvSecond.Appearance.FocusedCell.Options.UseBackColor = true;
            this.gvSecond.Appearance.FocusedCell.Options.UseForeColor = true;
            this.gvSecond.Appearance.FocusedRow.BackColor = ((System.Drawing.Color)(resources.GetObject("gvSecond.Appearance.FocusedRow.BackColor")));
            this.gvSecond.Appearance.FocusedRow.ForeColor = ((System.Drawing.Color)(resources.GetObject("gvSecond.Appearance.FocusedRow.ForeColor")));
            this.gvSecond.Appearance.FocusedRow.Options.UseBackColor = true;
            this.gvSecond.Appearance.FocusedRow.Options.UseForeColor = true;
            this.gvSecond.Appearance.HideSelectionRow.BackColor = ((System.Drawing.Color)(resources.GetObject("gvSecond.Appearance.HideSelectionRow.BackColor")));
            this.gvSecond.Appearance.HideSelectionRow.ForeColor = ((System.Drawing.Color)(resources.GetObject("gvSecond.Appearance.HideSelectionRow.ForeColor")));
            this.gvSecond.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.gvSecond.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.gvSecond.Appearance.HorzLine.BackColor = ((System.Drawing.Color)(resources.GetObject("gvSecond.Appearance.HorzLine.BackColor")));
            this.gvSecond.Appearance.HorzLine.ForeColor = ((System.Drawing.Color)(resources.GetObject("gvSecond.Appearance.HorzLine.ForeColor")));
            this.gvSecond.Appearance.HorzLine.Options.UseBackColor = true;
            this.gvSecond.Appearance.HorzLine.Options.UseForeColor = true;
            this.gvSecond.Appearance.OddRow.BackColor = ((System.Drawing.Color)(resources.GetObject("gvSecond.Appearance.OddRow.BackColor")));
            this.gvSecond.Appearance.OddRow.Options.UseBackColor = true;
            this.gvSecond.Appearance.SelectedRow.BackColor = ((System.Drawing.Color)(resources.GetObject("gvSecond.Appearance.SelectedRow.BackColor")));
            this.gvSecond.Appearance.SelectedRow.ForeColor = ((System.Drawing.Color)(resources.GetObject("gvSecond.Appearance.SelectedRow.ForeColor")));
            this.gvSecond.Appearance.SelectedRow.Options.UseBackColor = true;
            this.gvSecond.Appearance.SelectedRow.Options.UseForeColor = true;
            this.gvSecond.GridControl = this.gridTo;
            this.gvSecond.Name = "gvSecond";
            this.gvSecond.OptionsBehavior.Editable = false;
            this.gvSecond.OptionsCustomization.AllowColumnMoving = false;
            this.gvSecond.OptionsCustomization.AllowFilter = false;
            this.gvSecond.OptionsCustomization.AllowGroup = false;
            this.gvSecond.OptionsFilter.AllowColumnMRUFilterList = false;
            this.gvSecond.OptionsFilter.AllowFilterEditor = false;
            this.gvSecond.OptionsFilter.AllowMRUFilterList = false;
            this.gvSecond.OptionsMenu.EnableColumnMenu = false;
            this.gvSecond.OptionsMenu.EnableFooterMenu = false;
            this.gvSecond.OptionsMenu.EnableGroupPanelMenu = false;
            this.gvSecond.OptionsView.EnableAppearanceOddRow = true;
            this.gvSecond.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never;
            this.gvSecond.OptionsView.ShowGroupPanel = false;
            this.gvSecond.OptionsView.ShowIndicator = false;
            // 
            // teFilterFrom
            // 
            this.teFilterFrom.AllowNegativNumber = true;
            this.teFilterFrom.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            resources.ApplyResources(this.teFilterFrom, "teFilterFrom");
            this.teFilterFrom.DataType = Resto.Framework.UI.Common.DataType.Text;
            this.teFilterFrom.ErrorCaption = global::Resto.Framework.Properties.Resources.InputError;
            this.teFilterFrom.ErrorMessage = global::Resto.Framework.Properties.Resources.IncorrectlyEnteredData;
            this.teFilterFrom.MaxDecimalValue = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.teFilterFrom.MinDecimalValue = new decimal(new int[] {
            100000000,
            0,
            0,
            -2147483648});
            this.teFilterFrom.Name = "teFilterFrom";
            this.teFilterFrom.Properties.AllowNegativNumber = true;
            this.teFilterFrom.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            this.teFilterFrom.Properties.Appearance.BackColor = ((System.Drawing.Color)(resources.GetObject("teFilterFrom.Properties.Appearance.BackColor")));
            this.teFilterFrom.Properties.Appearance.Options.UseBackColor = true;
            this.teFilterFrom.Properties.ClearValueOnProprtiesChange = false;
            this.teFilterFrom.Properties.DataType = Resto.Framework.UI.Common.DataType.Text;
            this.teFilterFrom.Properties.ErrorCaption = global::Resto.Framework.Properties.Resources.InputError;
            this.teFilterFrom.Properties.ErrorMessage = global::Resto.Framework.Properties.Resources.IncorrectlyEnteredData;
            this.teFilterFrom.Properties.MaxDecimalValue = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.teFilterFrom.Properties.MaxLength = 100;
            this.teFilterFrom.Properties.MinDecimalValue = new decimal(new int[] {
            100000000,
            0,
            0,
            -2147483648});
            this.teFilterFrom.Properties.SelectAllOnEnter = true;
            this.teFilterFrom.SelectAllOnEnter = true;
            this.teFilterFrom.EditValueChanged += new System.EventHandler(this.teFilterFrom_EditValueChanged);
            // 
            // sbFilterFromClear
            // 
            resources.ApplyResources(this.sbFilterFromClear, "sbFilterFromClear");
            this.sbFilterFromClear.Name = "sbFilterFromClear";
            this.sbFilterFromClear.Click += new System.EventHandler(this.sbFilterFromClear_Click);
            // 
            // sbFilterToClear
            // 
            resources.ApplyResources(this.sbFilterToClear, "sbFilterToClear");
            this.sbFilterToClear.Name = "sbFilterToClear";
            this.sbFilterToClear.Click += new System.EventHandler(this.sbFilterToClear_Click);
            // 
            // teFilterTo
            // 
            this.teFilterTo.AllowNegativNumber = true;
            this.teFilterTo.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            resources.ApplyResources(this.teFilterTo, "teFilterTo");
            this.teFilterTo.DataType = Resto.Framework.UI.Common.DataType.Text;
            this.teFilterTo.ErrorCaption = global::Resto.Framework.Properties.Resources.InputError;
            this.teFilterTo.ErrorMessage = global::Resto.Framework.Properties.Resources.IncorrectlyEnteredData;
            this.teFilterTo.MaxDecimalValue = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.teFilterTo.MinDecimalValue = new decimal(new int[] {
            100000000,
            0,
            0,
            -2147483648});
            this.teFilterTo.Name = "teFilterTo";
            this.teFilterTo.Properties.AllowNegativNumber = true;
            this.teFilterTo.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            this.teFilterTo.Properties.Appearance.BackColor = ((System.Drawing.Color)(resources.GetObject("teFilterTo.Properties.Appearance.BackColor")));
            this.teFilterTo.Properties.Appearance.Options.UseBackColor = true;
            this.teFilterTo.Properties.ClearValueOnProprtiesChange = false;
            this.teFilterTo.Properties.DataType = Resto.Framework.UI.Common.DataType.Text;
            this.teFilterTo.Properties.ErrorCaption = global::Resto.Framework.Properties.Resources.InputError;
            this.teFilterTo.Properties.ErrorMessage = global::Resto.Framework.Properties.Resources.IncorrectlyEnteredData;
            this.teFilterTo.Properties.MaxDecimalValue = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.teFilterTo.Properties.MaxLength = 100;
            this.teFilterTo.Properties.MinDecimalValue = new decimal(new int[] {
            100000000,
            0,
            0,
            -2147483648});
            this.teFilterTo.Properties.SelectAllOnEnter = true;
            this.teFilterTo.SelectAllOnEnter = true;
            this.teFilterTo.EditValueChanged += new System.EventHandler(this.teFilterTo_EditValueChanged);
            // 
            // sbAddAll
            // 
            resources.ApplyResources(this.sbAddAll, "sbAddAll");
            this.sbAddAll.Name = "sbAddAll";
            this.sbAddAll.Click += new System.EventHandler(this.sbAddAll_Click);
            // 
            // sbRemoveAll
            // 
            resources.ApplyResources(this.sbRemoveAll, "sbRemoveAll");
            this.sbRemoveAll.Name = "sbRemoveAll";
            this.sbRemoveAll.Click += new System.EventHandler(this.sbRemoveAll_Click);
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.sbRemoveAll, 3, 4);
            this.tableLayoutPanel1.Controls.Add(this.sbAddAll, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.sbRemove, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.sbAdd, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.sbFilterFromClear, 2, 6);
            this.tableLayoutPanel1.Controls.Add(this.teFilterFrom, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.teFilterTo, 5, 6);
            this.tableLayoutPanel1.Controls.Add(this.sbFilterToClear, 6, 6);
            this.tableLayoutPanel1.Controls.Add(this.gridFrom, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.gridTo, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelControl1, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.labelControl2, 4, 6);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // labelControl1
            // 
            resources.ApplyResources(this.labelControl1, "labelControl1");
            this.labelControl1.Name = "labelControl1";
            // 
            // labelControl2
            // 
            resources.ApplyResources(this.labelControl2, "labelControl2");
            this.labelControl2.Name = "labelControl2";
            // 
            // RestoDoubleList
            // 
            this.Appearance.BackColor = ((System.Drawing.Color)(resources.GetObject("RestoDoubleList.Appearance.BackColor")));
            this.Appearance.Options.UseBackColor = true;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "RestoDoubleList";
            ((System.ComponentModel.ISupportInitialize)(this.gridFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvFirst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSecond)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.teFilterFrom.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.teFilterTo.Properties)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private RestoGrid gridFrom;
        private Resto.Framework.UI.Common.RestoGridView gvFirst;
        private DevExpress.XtraEditors.SimpleButton sbRemove;
        private DevExpress.XtraEditors.SimpleButton sbAdd;
        private RestoGrid gridTo;
        private Resto.Framework.UI.Common.RestoGridView gvSecond;
        private RestoTextEdit teFilterFrom;
        private DevExpress.XtraEditors.SimpleButton sbFilterFromClear;
        private DevExpress.XtraEditors.SimpleButton sbFilterToClear;
        private RestoTextEdit teFilterTo;
        private DevExpress.XtraEditors.SimpleButton sbAddAll;
        private DevExpress.XtraEditors.SimpleButton sbRemoveAll;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;

    }
}
