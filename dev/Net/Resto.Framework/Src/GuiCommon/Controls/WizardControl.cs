using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    public partial class WizardControl : XtraForm
    {
        #region WizardPage Class

        public class WizardPage : XtraUserControl
        {
            #region Data Members

            protected WizardControl parentWizard;
            private string caption = String.Empty;
            private string description = String.Empty;

            #endregion

            #region Methods

            public virtual bool BeforeNext()
            {
                return true;
            }

            public virtual void OnActivate(bool byNextButton) {}

            //Проверка состояния страницы. Если ф-я возвращает false, то перехода 
            //на следующую страницу не происходит. В этом случае, в validationResult 
            //необходимо записать сообщение о причине фола для показа в диалоговом окне.
            public virtual bool ValidatePageState(out string validationResult) 
            {
                validationResult = "";
                return true; 
            }

            #endregion

            #region Properties

            public WizardControl Wizard
            {
                get { return parentWizard; }
                set { parentWizard = value; }
            }

            public string Caption
            {
                get { return caption; }
                set { caption = value; }
            }

            public string Description
            {
                get { return description; }
                set { description = value; }
            }

            #endregion
        } ;

        #endregion WizardPage Class

        #region Data Members

        private string lastNextName = "Завершить";
        private List<WizardPage> wizardPages = new List<WizardPage>();
        private int pageIndex = 0;
        private WizardPage visiblePage = null;

        #endregion

        #region Constructor

        public WizardControl()
        {
            Owner = MainFormInstance.MainForm;

            InitializeComponent();
        }

        #endregion

        #region Properties

        public WizardPage this[int index]
        {
            get
            {
                return (index < 0 || index >= wizardPages.Count) ? null : wizardPages[index];
            }
        }

        public int PageCount
        {
            get
            {
                if (this.wizardPages != null)
                {
                    return this.wizardPages.Count;
                }
                else
                {
                    return 0;
                }
            }
        }

        public string PageCaption
        {
            get { return lbPageCaption.Text; }
            set { lbPageCaption.Text = value; }
        }

        public string PageDescription
        {
            get { return lbPageDescription.Text; }
            set { lbPageDescription.Text = value; }
        }

        public string LastNextName
        {
            get { return lastNextName; }
            set { lastNextName = value; }
        }

        #endregion

        #region Methods

        public void AddPage(WizardPage page)
        {
            if (page == null)
            {
                throw new NullReferenceException(string.Empty);
            }

            wizardPages.Add(page);
            //page.Parent
            page.Wizard = this;
        }

        public void RemovePage(WizardPage page)
        {
            if (page != null)
            {
                wizardPages.Remove(page);
                page.Wizard = null;
            }
        }

        public void Next()
        {
            if (pageIndex == wizardPages.Count - 1)
            {
                if (visiblePage != null)
                {
                    visiblePage.Visible = false;
                    visiblePage = null;
                }

                DialogResult = DialogResult.OK;
            }
            else if (pageIndex < wizardPages.Count)
            {
                pageIndex++;
                PageIndexChanged(true);
            }
        }

        public void Prev()
        {
            if (pageIndex > 0)
            {
                pageIndex--;
                PageIndexChanged(false);
            }
        }

        public DialogResult DoModal(Control parentControl)
        {
            if (wizardPages.Count == 0)
            {
                throw new RestoException("Wizard must have at least one page to run.");
            }

            pageIndex = 0;

            return ShowDialog(parentControl);
        }

        #endregion

        #region Implementation

        private void PageIndexChanged(bool byNextButton)
        {
            buttonBack.Enabled = pageIndex != 0;
            buttonBack.Visible = this.wizardPages.Count > 1;
            buttonNext.Enabled = true;
            buttonNext.Text = pageIndex == (wizardPages.Count - 1) ? lastNextName : "Далее >";

            //buttonNext.Image = pageIndex == (wizardPages.Count - 1) ? null : Resources.Right;
            //buttonNext.ImageAlignment = pageIndex == (wizardPages.Count - 1) ? HorzAlignment.Default : HorzAlignment.Far;

            if (visiblePage != null)
            {
                visiblePage.Visible = false;
            }

            visiblePage = wizardPages[pageIndex];
            visiblePage.Dock = DockStyle.Fill;
            visiblePage.Parent = panelControl;
            visiblePage.Visible = true;

            lbPageCaption.Text = visiblePage.Caption;
            lbPageDescription.Text = visiblePage.Description;

            visiblePage.Focus();
            visiblePage.OnActivate(byNextButton);
        }

        #endregion

        #region Event Handlers

        private void buttonNext_Click(object sender, EventArgs e)
        {
            if (visiblePage != null && !visiblePage.BeforeNext())
                return;

            string validationResult;
            if (visiblePage.ValidatePageState(out validationResult))
            {
                Next();
            }
            else
            {
                if (!string.IsNullOrEmpty(validationResult))
                {
                    GuiUtil.ShowMessageBox(this, validationResult, this.Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Prev();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            if (visiblePage != null)
            {
                visiblePage.Visible = false;
                visiblePage = null;
            }

            DialogResult = DialogResult.Cancel;
        }

        private void WizardControl_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (visiblePage != null &&
                e.CloseReason == CloseReason.UserClosing)
            {
                visiblePage.Visible = false;
                visiblePage = null;
            }
        }

        private void WizardControl_Shown(object sender, EventArgs e)
        {
            PageIndexChanged(true);
        }

        #endregion
    }
}