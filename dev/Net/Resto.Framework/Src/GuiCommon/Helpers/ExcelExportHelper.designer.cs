using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common.ExcelExport
{
    partial class excelExportHelperDummyForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private readonly System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gridExportDummy = new DevExpress.XtraGrid.GridControl();
            this.gridExportDummyView = new Resto.Framework.UI.Common.RestoGridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridExportDummy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridExportDummyView)).BeginInit();
            this.SuspendLayout();
            // 
            // gridExportDummy
            // 
            this.gridExportDummy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridExportDummy.EmbeddedNavigator.Name = "";
            this.gridExportDummy.Location = new System.Drawing.Point(0, 0);
            this.gridExportDummy.MainView = this.gridExportDummyView;
            this.gridExportDummy.Name = "gridExportDummy";
            this.gridExportDummy.Size = new System.Drawing.Size(662, 475);
            this.gridExportDummy.TabIndex = 0;
            this.gridExportDummy.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridExportDummyView});
            // 
            // gridExportDummyView
            // 
            this.gridExportDummyView.GridControl = this.gridExportDummy;
            this.gridExportDummyView.Name = "gridExportDummyView";
            this.gridExportDummyView.OptionsSelection.MultiSelect = true;
            // 
            // excelExportHelperDummyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(662, 475);
            this.Controls.Add(this.gridExportDummy);
            this.Location = new System.Drawing.Point(5000, 5000);
            this.Name = "excelExportHelperDummyForm";
            this.RightToLeftLayout = true;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = CurrencyResources.ExportToMSExcel;
            this.Load += new System.EventHandler(this.excelExportHelperDummyForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridExportDummy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridExportDummyView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Resto.Framework.UI.Common.RestoGridView gridExportDummyView;
        internal DevExpress.XtraGrid.GridControl gridExportDummy;
    }
}