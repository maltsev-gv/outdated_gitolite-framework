using System;
using System.Windows.Forms;

namespace Resto.Framework.UI.Common
{
    //public delegate void VoidDelegate();

    public partial class ProgressBarForm : DevExpress.XtraEditors.XtraForm
    {
        private delegate void SetPositionDelegate(int position);
        private delegate void SetEnabledDelegate(bool enabled);

        private readonly SetPositionDelegate setProgressPosition;
        private readonly SetEnabledDelegate setEnabled;

        /// <summary>
        /// Required designer variable.
        /// </summary>
        public ProgressBarForm()
        {
            InitializeComponent();

            setProgressPosition = (SetPositionDelegate)Delegate.CreateDelegate(
                typeof(SetPositionDelegate), progress, "set_Position");

            setEnabled = (SetEnabledDelegate)Delegate.CreateDelegate(
                typeof(SetEnabledDelegate), buttonCancel, "set_Enabled");

            DialogResult = DialogResult.OK;

        }

        /*public static void Show()
        {
            ProgressBarForm frm = new ProgressBarForm();
            frm.ShowDialog();
        }*/

        /*private VoidDelegate onCancel;
        public VoidDelegate OnCancel
        {
            get { return onCancel; }
            set { onCancel = value; }
        }*/

        public void SetProgress(object sender, int position)
        {
            progress.Invoke(setProgressPosition, position);
            // в начале операции, как правило, выполн€ютс€ т€желые операции, которые лучше не прерывать
            // сделаем доступной кнопку ќтмена, только по достижении 1%
            if ((position > 0) && (!buttonCancel.Enabled))
            {
                buttonCancel.Invoke(setEnabled, true);
                Invoke(new MethodInvoker(Activate));
            }
        }

        private void ProgressBarForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            //e.Cancel = (e.CloseReason == CloseReason.UserClosing);
            DialogResult = DialogResult.Cancel;
        }

        public void CloseNormal()
        {
            Close();
            DialogResult = DialogResult.OK;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            /*if (OnCancel != null)
            {
                OnCancel();
            }*/
            //DialogResult = DialogResult.Cancel;
            Close();
        }

    }
}