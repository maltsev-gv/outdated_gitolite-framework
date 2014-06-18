using System;
using System.Threading;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Resto.Framework.UI.Common
{
    public interface IProgressForm
    {
        void SetProgress(int position);
        void CloseProgress();
    }

    public partial class ProgressBarForm : XtraForm, IProgressForm
    {
        private bool closingStarted;
        private readonly SynchronizationContext uiContext;

        public ProgressBarForm()
        {
            InitializeComponent();
            DialogResult = DialogResult.OK;
            uiContext = SynchronizationContext.Current;
        }

        private void RunInUiThread(Action action)
        {
            if (closingStarted || IsDisposed) return;
            uiContext.Post(
                delegate
                    {
                        if (closingStarted || IsDisposed) return;
                        action();
                    },
                null);
        }

        public void SetProgress(int position)
        {
            RunInUiThread(() =>
                              {
                                  progress.Position = position;
                                  // в начале операции, как правило, выполн€ютс€ т€желые операции, которые лучше не прерывать
                                  // сделаем доступной кнопку ќтмена, только по достижении 1%
                                  if ((position > 0) && (!buttonCancel.Enabled))
                                  {
                                      buttonCancel.Enabled = true;
                                      Activate();
                                  }
                              });
        }

        public void CloseProgress()
        {
            RunInUiThread(Close);
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            closingStarted = true;
        }

    }
}