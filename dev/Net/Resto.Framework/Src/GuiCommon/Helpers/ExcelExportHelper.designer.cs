using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common.ExcelExport
{
    partial class ExcelExportHelperDummyForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(excelExportHelperDummyForm));
            this.gridExportDummy = new DevExpress.XtraGrid.GridControl();
            this.gridExportDummyView = new Resto.Framework.UI.Common.RestoGridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridExportDummy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridExportDummyView)).BeginInit();
            this.SuspendLayout();
            // 
            // gridExportDummy
            // 
            resources.ApplyResources(this.gridExportDummy, "gridExportDummy");
            this.gridExportDummy.MainView = this.gridExportDummyView;
            this.gridExportDummy.Name = "gridExportDummy";
            this.gridExportDummy.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridExportDummyView});
            // 
            // gridExportDummyView
            // 
            this.gridExportDummyView.AllowCopy = false;
            this.gridExportDummyView.AllowCut = false;
            this.gridExportDummyView.AllowPaste = false;
            this.gridExportDummyView.GridControl = this.gridExportDummy;
            this.gridExportDummyView.Name = "gridExportDummyView";
            this.gridExportDummyView.OptionsSelection.MultiSelect = true;
            // 
            // excelExportHelperDummyForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridExportDummy);
            this.Name = "ExcelExportHelperDummyForm";
            this.ShowInTaskbar = false;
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