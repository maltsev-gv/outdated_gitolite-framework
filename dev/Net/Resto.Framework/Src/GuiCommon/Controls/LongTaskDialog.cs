using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    public partial class LongTaskDialog : XtraForm
    {
        #region Data members

        public delegate void CancelLoadingEventHandler();

        /// <summary>
        /// Событие, которое возникает при отмене процессинга.
        /// </summary>
        public event CancelLoadingEventHandler CancelLoading;

        #endregion Data members

        #region Constructors

        public LongTaskDialog()
        {
            InitializeComponent();
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Культура для потока.
        /// </summary>
        public static CultureInfo CurrentCulture
        {
            private get;
            set;
        }

        /// <summary>
        /// Объект отвечающий за выполнение операции в другом потоке.
        /// </summary>
        public BackgroundWorker BackgroundWorker
        {
            get
            {
                return backgroundWorker;
            }
        }
        #endregion Properties

        #region Events

        public event DoWorkEventHandler DoWork;
        public event RunWorkerCompletedEventHandler RunWorkerCompleted;

        #endregion Events

        #region Methods

        public new DialogResult ShowDialog()
        {
            backgroundWorker.RunWorkerAsync();
            return base.ShowDialog();
        }

        public DialogResult ShowDialog(object argument)
        {
            backgroundWorker.RunWorkerAsync(argument);
            return base.ShowDialog();
        }

        public static DialogResult ShowDialog(string caption, string message, bool supportsCancellation, Action action)
        {
            var dialog = new LongTaskDialog
            {
                SupportsCancellation = supportsCancellation,
                Caption = caption,
                MessageText = message
            };

            dialog.DoWork += (sender, e) => action();
            return dialog.ShowDialog();
        }

        public static DialogResult ShowDialog(bool supportsCancellation, Action<BackgroundWorkerWrapper> action, string caption = "", string message = "")
        {
            var dialog = new LongTaskDialog
                                        {     
                                            SupportsCancellation = supportsCancellation,
                                        };
            if (!string.IsNullOrEmpty(caption))
            {
                dialog.Caption = caption;
            }
            if (!string.IsNullOrEmpty(message))
            {
                dialog.MessageText = message;
            }
            
            dialog.DoWork += (sender, e) => action(new BackgroundWorkerWrapper(dialog.BackgroundWorker));
            return dialog.ShowDialog();
        }

        #endregion Methods

        #region Properties

        public string Caption
        {
            get { return Text; }
            set { Text = value; }
        }

        public string MessageText
        {
            get { return labelMessage.Text; }
            set { labelMessage.Text = value; }
        }

        public string WaitText
        {
            get { return labelWait.Text; }
            set { labelWait.Text = value; }
        }

        public bool SupportsCancellation
        {
            get { return backgroundWorker.WorkerSupportsCancellation; }
            set
            {
                backgroundWorker.WorkerSupportsCancellation = value;
                buttonCancel.Enabled = value;
            }
        }

        #endregion Properties

        #region Event Handlers

        private void OnDoWork(object sender, DoWorkEventArgs e)
        {
            if (CurrentCulture != null)
            {
                Thread.CurrentThread.CurrentUICulture = CurrentCulture;
                Thread.CurrentThread.CurrentCulture = CurrentCulture;
            }

            var handler = DoWork;
            if (handler != null)
            {
                handler(sender, e);
            }
        }

        private void OnRunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            var handler = RunWorkerCompleted;
            if (handler != null)
            {
                handler(sender, e);
            }
            DialogResult = !e.Cancelled ? DialogResult.OK : DialogResult.Cancel;
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            if (!backgroundWorker.IsBusy) return;

            e.Cancel = true;
            buttonCancel.Enabled = false;

            if (CancelLoading != null)
            {
                CancelLoading();
            }

            if (backgroundWorker.WorkerSupportsCancellation)
            {
                e.Cancel = false;
                backgroundWorker.CancelAsync();                
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            if (backgroundWorker.WorkerSupportsCancellation)
            {                
                backgroundWorker.CancelAsync();
            }                
        }

        #endregion Event Handlers
    }
}