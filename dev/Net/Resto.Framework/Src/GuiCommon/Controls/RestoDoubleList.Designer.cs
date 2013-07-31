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
            this.gridFrom.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.SetColumnSpan(this.gridFrom, 3);
            this.gridFrom.ColumnsRemovingAvailable= true;
            this.gridFrom.EmbeddedNavigator.Name = "";
            this.gridFrom.EmptyGridLabel = CurrencyResources.TheListIsEmpty;
            this.gridFrom.Location = new System.Drawing.Point(3, 3);
            this.gridFrom.MainView = this.gvFirst;
            this.gridFrom.Name = "gridFrom";
            this.gridFrom.RestoreLayout = true;
            this.tableLayoutPanel1.SetRowSpan(this.gridFrom, 6);
            this.gridFrom.SaveLayout = false;
            this.gridFrom.Size = new System.Drawing.Size(252, 488);
            this.gridFrom.TabIndex = 0;
            this.gridFrom.UseMultyColumnSortHelper = false;
            this.gridFrom.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvFirst});
            this.gridFrom.DoubleClick += new System.EventHandler(this.gridFrom_DoubleClick);
            // 
            // gvFirst
            // 
            this.gvFirst.Appearance.FocusedCell.BackColor = System.Drawing.Color.LightSteelBlue;
            this.gvFirst.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.gvFirst.Appearance.FocusedCell.Options.UseBackColor = true;
            this.gvFirst.Appearance.FocusedCell.Options.UseForeColor = true;
            this.gvFirst.Appearance.FocusedRow.BackColor = System.Drawing.Color.LightSteelBlue;
            this.gvFirst.Appearance.FocusedRow.ForeColor = System.Drawing.Color.Black;
            this.gvFirst.Appearance.FocusedRow.Options.UseBackColor = true;
            this.gvFirst.Appearance.FocusedRow.Options.UseForeColor = true;
            this.gvFirst.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.LightSteelBlue;
            this.gvFirst.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.Black;
            this.gvFirst.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.gvFirst.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.gvFirst.Appearance.SelectedRow.BackColor = System.Drawing.Color.LightSteelBlue;
            this.gvFirst.Appearance.SelectedRow.ForeColor = System.Drawing.Color.Black;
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
            this.gvFirst.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never;
            this.gvFirst.OptionsView.ShowGroupPanel = false;
            this.gvFirst.OptionsView.ShowIndicator = false;
            // 
            // sbRemove
            // 
            this.sbRemove.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.sbRemove.Location = new System.Drawing.Point(261, 63);
            this.sbRemove.Name = "sbRemove";
            this.sbRemove.Size = new System.Drawing.Size(29, 24);
            this.sbRemove.TabIndex = 5;
            this.sbRemove.Text = "<";
            this.sbRemove.Click += new System.EventHandler(this.sbRemove_Click);
            // 
            // sbAdd
            // 
            this.sbAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.sbAdd.Location = new System.Drawing.Point(261, 33);
            this.sbAdd.Name = "sbAdd";
            this.sbAdd.Size = new System.Drawing.Size(29, 24);
            this.sbAdd.TabIndex = 4;
            this.sbAdd.Text = ">";
            this.sbAdd.Click += new System.EventHandler(this.sbAdd_Click);
            // 
            // gridTo
            // 
            this.gridTo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.SetColumnSpan(this.gridTo, 3);
            this.gridTo.ColumnsRemovingAvailable = true;
            this.gridTo.EmbeddedNavigator.Name = "";
            this.gridTo.EmptyGridLabel = CurrencyResources.TheListIsEmpty;
            this.gridTo.Location = new System.Drawing.Point(296, 3);
            this.gridTo.MainView = this.gvSecond;
            this.gridTo.Name = "gridTo";
            this.gridTo.RestoreLayout = true;
            this.tableLayoutPanel1.SetRowSpan(this.gridTo, 6);
            this.gridTo.SaveLayout = false;
            this.gridTo.Size = new System.Drawing.Size(253, 488);
            this.gridTo.TabIndex = 8;
            this.gridTo.UseMultyColumnSortHelper = false;
            this.gridTo.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvSecond});
            this.gridTo.DoubleClick += new System.EventHandler(this.gridTo_DoubleClick);
            // 
            // gvSecond
            // 
            this.gvSecond.Appearance.FocusedCell.BackColor = System.Drawing.Color.LightSteelBlue;
            this.gvSecond.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.gvSecond.Appearance.FocusedCell.Options.UseBackColor = true;
            this.gvSecond.Appearance.FocusedCell.Options.UseForeColor = true;
            this.gvSecond.Appearance.FocusedRow.BackColor = System.Drawing.Color.LightSteelBlue;
            this.gvSecond.Appearance.FocusedRow.ForeColor = System.Drawing.Color.Black;
            this.gvSecond.Appearance.FocusedRow.Options.UseBackColor = true;
            this.gvSecond.Appearance.FocusedRow.Options.UseForeColor = true;
            this.gvSecond.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.LightSteelBlue;
            this.gvSecond.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.Black;
            this.gvSecond.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.gvSecond.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.gvSecond.Appearance.SelectedRow.BackColor = System.Drawing.Color.LightSteelBlue;
            this.gvSecond.Appearance.SelectedRow.ForeColor = System.Drawing.Color.Black;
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
            this.gvSecond.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never;
            this.gvSecond.OptionsView.ShowGroupPanel = false;
            this.gvSecond.OptionsView.ShowIndicator = false;
            // 
            // teFilterFrom
            // 
            this.teFilterFrom.AllowNegativNumber = true;
            this.teFilterFrom.AllowNullInput = DefaultBoolean.True;
            this.teFilterFrom.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.teFilterFrom.DataType = Resto.Framework.UI.Common.DataType.Text;
            this.teFilterFrom.ErrorCaption = CurrencyResources.InputError;
            this.teFilterFrom.ErrorMessage = CurrencyResources.IncorrectlyEnteredData;
            this.teFilterFrom.Location = new System.Drawing.Point(43, 499);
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
            this.teFilterFrom.EditValue = "";
            this.teFilterFrom.Name = "teFilterFrom";
            this.teFilterFrom.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window;
            this.teFilterFrom.Properties.Appearance.Options.UseBackColor = true;
            this.teFilterFrom.Properties.MaxLength = 100;
            this.teFilterFrom.SelectAllOnEnter = true;
            this.teFilterFrom.Size = new System.Drawing.Size(94, 20);
            this.teFilterFrom.TabIndex = 2;
            this.teFilterFrom.EditValueChanged += new System.EventHandler(this.teFilterFrom_EditValueChanged);
            // 
            // sbFilterFromClear
            // 
            this.sbFilterFromClear.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.sbFilterFromClear.Location = new System.Drawing.Point(143, 499);
            this.sbFilterFromClear.Name = "sbFilterFromClear";
            this.sbFilterFromClear.Size = new System.Drawing.Size(75, 20);
            this.sbFilterFromClear.TabIndex = 3;
            this.sbFilterFromClear.Text = CurrencyResources.Clean;
            this.sbFilterFromClear.Click += new System.EventHandler(this.sbFilterFromClear_Click);
            // 
            // sbFilterToClear
            // 
            this.sbFilterToClear.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.sbFilterToClear.Location = new System.Drawing.Point(436, 499);
            this.sbFilterToClear.Name = "sbFilterToClear";
            this.sbFilterToClear.Padding = new System.Windows.Forms.Padding(5);
            this.sbFilterToClear.Size = new System.Drawing.Size(75, 20);
            this.sbFilterToClear.TabIndex = 11;
            this.sbFilterToClear.Text = CurrencyResources.Clean;
            this.sbFilterToClear.Click += new System.EventHandler(this.sbFilterToClear_Click);
            // 
            // teFilterTo
            // 
            this.teFilterTo.AllowNegativNumber = true;
            this.teFilterTo.AllowNullInput = DefaultBoolean.True;
            this.teFilterTo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.teFilterTo.DataType = Resto.Framework.UI.Common.DataType.Text;
            this.teFilterTo.ErrorCaption = CurrencyResources.InputError;
            this.teFilterTo.ErrorMessage = CurrencyResources.IncorrectlyEnteredData;
            this.teFilterTo.Location = new System.Drawing.Point(336, 499);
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
            this.teFilterTo.EditValue = "";
            this.teFilterTo.Name = "teFilterTo";
            this.teFilterTo.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window;
            this.teFilterTo.Properties.Appearance.Options.UseBackColor = true;
            this.teFilterTo.Properties.MaxLength = 100;
            this.teFilterTo.SelectAllOnEnter = true;
            this.teFilterTo.Size = new System.Drawing.Size(94, 20);
            this.teFilterTo.TabIndex = 10;
            this.teFilterTo.EditValueChanged += new System.EventHandler(this.teFilterTo_EditValueChanged);
            // 
            // sbAddAll
            // 
            this.sbAddAll.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.sbAddAll.Location = new System.Drawing.Point(261, 93);
            this.sbAddAll.Name = "sbAddAll";
            this.sbAddAll.Size = new System.Drawing.Size(29, 24);
            this.sbAddAll.TabIndex = 6;
            this.sbAddAll.Text = ">>";
            this.sbAddAll.Click += new System.EventHandler(this.sbAddAll_Click);
            // 
            // sbRemoveAll
            // 
            this.sbRemoveAll.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.sbRemoveAll.Location = new System.Drawing.Point(261, 123);
            this.sbRemoveAll.Name = "sbRemoveAll";
            this.sbRemoveAll.Size = new System.Drawing.Size(29, 24);
            this.sbRemoveAll.TabIndex = 7;
            this.sbRemoveAll.Text = "<<";
            this.sbRemoveAll.Click += new System.EventHandler(this.sbRemoveAll_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 7;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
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
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(552, 524);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // labelControl1
            // 
            this.labelControl1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.labelControl1.Location = new System.Drawing.Point(3, 502);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(34, 13);
            this.labelControl1.TabIndex = 1;
            this.labelControl1.Text = CurrencyResources.Search;
            // 
            // labelControl2
            // 
            this.labelControl2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.labelControl2.Location = new System.Drawing.Point(296, 502);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(34, 13);
            this.labelControl2.TabIndex = 9;
            this.labelControl2.Text = CurrencyResources.Search;
            // 
            // RestoDoubleList
            // 
            this.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "RestoDoubleList";
            this.Size = new System.Drawing.Size(552, 524);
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
