using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Resto.Framework.Properties;

namespace Resto.Framework.Common
{
    public static class GuiUtil
    {
        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(GuiUtil));

        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Winapi)]
        internal static extern IntPtr GetFocus();

        public static Control GetFocusedControl()
        {
            Control focusedControl = null;
            // To get hold of the focused control:
            IntPtr focusedHandle = GetFocus();
            if (focusedHandle != IntPtr.Zero)
                // Note that if the focused Control is not a .Net control, then this will return null.
                focusedControl = Control.FromHandle(focusedHandle);
            return focusedControl;
        }

        public static Form GetParentForm(Control childControl)
        {
            Form form = MainFormInstance.MainForm;
            for (Control control = childControl; control != null; control = control.Parent)
            {
                if (control is Form)
                {
                    form = (Form)control;
                    break;
                }
            }
            return form;
        }

        public delegate void Runnable();

        public delegate void ShowErrorFormDelegate(string text, IWin32Window parent);

        public static ShowErrorFormDelegate ShowErrorForm;

        /// <summary>
        /// Выполняет runnable в GUI-потоке после всех событий в очереди.
        /// </summary>
        /// <param name="runnable"></param>
        public static void InvokeLater(Runnable runnable)
        {
            Form form = MainFormInstance.MainForm;
            if (form == null || form.Disposing)
            {
                runnable();
            }
            else
            {
                //TODO: придумать способ получше
                ThreadPool.QueueUserWorkItem(
                    delegate
                    {
                        try
                        {
                            form.Invoke(runnable);
                        }
                        catch (Exception e)
                        {
                            logWrapper.Log.Error("GuiUtil.ExecLater failed for " + runnable.Target + ":" + runnable.Method, e);
                        }
                    });
            }
        }

        #region Confirmation dialogs
        /// <summary>
        /// Показывает модальный диалог с кнопками "Да" и "Нет", в котором
        /// клавиша Escape работает как нажатие кнопки "Нет"
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="message"></param>
        /// <param name="caption"></param>
        /// <returns></returns>
        public static DialogResult ShowYesNoMessageBox(IWin32Window owner, string message, string caption)
        {
            return
                ShowMessageBox(owner, message, caption,
                               new DialogResult[] { DialogResult.Yes, DialogResult.No }, SystemIcons.Question, 0,
                               MessageBoxIcon.Question);
        }

        /// <summary>
        /// Показывает модальный диалог с кнопками "Да" и "Нет", в котором
        /// клавиша Escape работает как нажатие кнопки "Нет"
        /// </summary>
        public static DialogResult ShowYesNoMessageBox(IWin32Window owner, string message)
        {
            return ShowYesNoMessageBox(owner, message, Resources.DefaultConfirmationDialogCaption);
        }

        public static DialogResult ShowMessageBox(IWin32Window owner, string text, string caption,
                                                  DialogResult[] buttons, Icon icon, int defaultButton,
                                                  MessageBoxIcon messageBeepSound)
        {
            XtraMessageBoxForm form = new XtraMessageBoxForm();
            form.KeyDown +=
                delegate(object sender, KeyEventArgs e)
                {
                    if (e.KeyCode == Keys.Escape)
                    {
                        form.DialogResult = DialogResult.No;
                        form.Close();
                    }
                };
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.StartPosition = FormStartPosition.CenterParent;
            form.ControlBox = true;
            return
                form.ShowMessageBoxDialog(
                    new XtraMessageBoxArgs(owner, text, caption, buttons, icon, defaultButton));
        }

        public static DialogResult ShowMessageBox(IWin32Window owner, string text, string caption,
                                                  MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defButton)
        {
            DialogResult[] resultButtons = null;
            switch (buttons)
            {
                case MessageBoxButtons.OK:
                    resultButtons = new DialogResult[] { DialogResult.OK };
                    break;
                case MessageBoxButtons.OKCancel:
                    resultButtons = new DialogResult[] { DialogResult.OK, DialogResult.Cancel };
                    break;
                case MessageBoxButtons.YesNo:
                    resultButtons = new DialogResult[] { DialogResult.Yes, DialogResult.No };
                    break;
                case MessageBoxButtons.RetryCancel:
                    resultButtons = new DialogResult[] { DialogResult.Retry, DialogResult.Cancel };
                    break;
                case MessageBoxButtons.YesNoCancel:
                    resultButtons = new DialogResult[] { DialogResult.Yes, DialogResult.No, DialogResult.Cancel };
                    break;
                case MessageBoxButtons.AbortRetryIgnore:
                    resultButtons = new DialogResult[] { DialogResult.Abort, DialogResult.Retry, DialogResult.Ignore };
                    break;
            }
            Icon drawIcon = null;
            switch (icon)
            {
                case MessageBoxIcon.Question: drawIcon = SystemIcons.Question; break;
                //case MessageBoxIcon.Stop: drawIcon = SystemIcons.Stop; break;
                case MessageBoxIcon.Warning: drawIcon = SystemIcons.Warning; break;
                //case MessageBoxIcon.Exclamation: drawIcon = SystemIcons.Exclamation; break;
                case MessageBoxIcon.Error: drawIcon = SystemIcons.Error; break;
            }
            int defButtonIndex;
            switch (defButton)
            {
                case MessageBoxDefaultButton.Button2: defButtonIndex = 1; break;
                case MessageBoxDefaultButton.Button3: defButtonIndex = 2; break;
                default: defButtonIndex = 0; break;
            }
            return ShowMessageBox(owner, text, caption, resultButtons, drawIcon, defButtonIndex, MessageBoxIcon.None);
        }

        public static DialogResult ShowMessageBox(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return ShowMessageBox(owner, text, caption, buttons, icon, MessageBoxDefaultButton.Button1);
        }

        /// <summary>
        /// Показывает модальный диалог с кнопками подтверждения и отмены. Заголовок кнопки подтверждения можно менять.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="message"></param>
        /// <param name="caption"></param>
        /// <param name="confirmButtonCaption"></param>
        /// <returns></returns>
        public static DialogResult ShowConfirmationDialog(IWin32Window owner, string message, string caption, string confirmButtonCaption)
        {
            return ShowConfirmationDialog(owner, message, caption, confirmButtonCaption, DialogResult.Cancel);
        }

        /// <summary>
        /// Показывает модальный диалог с кнопками подтверждения и отмены с заголовком диалога по умолчанию.
        /// </summary>
        /// <param name="owner">An object that serves as a dialog box's top-level window and owner.</param>
        /// <param name="message">Текст для отображения в диалоге.</param>
        /// <param name="confirmButtonCaption">Текст для отображения в кнопке подтверждения.</param>
        public static DialogResult ShowConfirmationDialog(IWin32Window owner, string message, string confirmButtonCaption)
        {
            return ShowConfirmationDialog(owner, message, Resources.DefaultConfirmationDialogCaption, confirmButtonCaption);
        }

        /// <summary>
        /// Показывает модальный диалог с кнопками подтверждения и отмены. Заголовок кнопки подтверждения можно менять.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="message"></param>
        /// <param name="caption"></param>
        /// <param name="confirmButtonCaption"></param>
        /// <param name="cancelResult"></param>
        /// <returns></returns>
        public static DialogResult ShowConfirmationDialog(IWin32Window owner, string message, string caption, string confirmButtonCaption, DialogResult cancelResult)
        {
            XtraMessageBoxForm form = new XtraMessageBoxForm();
            form.KeyDown +=
                delegate(object sender, KeyEventArgs e)
                {
                    if (e.KeyCode == Keys.Escape)
                    {
                        form.DialogResult = DialogResult.Cancel;
                        form.Close();
                    }
                };
            form.ControlAdded += delegate(object sender, ControlEventArgs e)
            {
                if (e.Control.Text == Localizer.Active.GetLocalizedString(StringId.XtraMessageBoxYesButtonText))
                {
                    e.Control.Text = confirmButtonCaption;
                }
                if (e.Control is SimpleButton)
                    e.Control.Width += 20;
            };
            return
                form.ShowMessageBoxDialog(
                    new XtraMessageBoxArgs(null, owner, message, caption, new DialogResult[] { DialogResult.Yes, cancelResult }, SystemIcons.Question, 1));
        }

        /// <summary>
        /// Показывает модальный диалог с кнопками подтверждения, альтернативного выбора и отмены. 
        /// Заголовок кнопки подтверждения и альтернативного выбора можно менять.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="message"></param>
        /// <param name="caption"></param>
        /// <param name="yesButtonCaption"></param>
        /// <param name="noButtonCaption"></param>
        /// <returns></returns>
        public static DialogResult ShowExtraConfirmationDialog(IWin32Window owner, string message, string caption, string yesButtonCaption, string noButtonCaption)
        {
            XtraMessageBoxForm form = new XtraMessageBoxForm();
            form.KeyDown += delegate(object sender, KeyEventArgs e)
                {
                    if (e.KeyCode == Keys.Escape)
                    {
                        form.DialogResult = DialogResult.Cancel;
                        form.Close();
                    }
                };
            form.ControlAdded += delegate(object sender, ControlEventArgs e)
            {
                if (e.Control.Text == Localizer.Active.GetLocalizedString(StringId.XtraMessageBoxYesButtonText))
                {
                    e.Control.Text = yesButtonCaption;
                }
                if (e.Control is SimpleButton)
                    e.Control.Width += 20;
            };

            form.ControlAdded += delegate(object sender, ControlEventArgs e)
            {
                if (e.Control.Text == Localizer.Active.GetLocalizedString(StringId.XtraMessageBoxNoButtonText))
                {
                    e.Control.Text = noButtonCaption;
                }
                if (e.Control is SimpleButton)
                    e.Control.Width += 20;
            };

            return form.ShowMessageBoxDialog(
                   new XtraMessageBoxArgs(null, owner, message, caption, new DialogResult[] { DialogResult.Yes, DialogResult.No, DialogResult.Cancel }, SystemIcons.Question, 1));
        }

        /// <summary>
        /// Показывает модальный диалог сообщения об ошибке с данным текстом сообщения 
        /// и данным заголовком.
        /// </summary>
        /// <param name="owner">An object that serves as a dialog box's top-level window and owner.</param>
        /// <param name="text">Текст сообщения об ошибке.</param>
        /// <param name="caption">Заголовок окна сообщения.</param>
        public static void ShowErrorMessage(IWin32Window owner, string text, string caption)
        {
            ShowMessageBox(owner, text, caption, new[] { DialogResult.OK },
                SystemIcons.Error, 0, MessageBoxIcon.Error);
        }

        /// <summary>
        /// Показывает модальный диалог сообщения об ошибке с данным текстом сообщения и с заголовком по умолчанию.
        /// </summary>
        /// <param name="owner">An object that serves as a dialog box's top-level window and owner. </param>
        /// <param name="text">Текст сообщения об ошибке.</param>
        public static void ShowErrorMessage(IWin32Window owner, string text)
        {
            ShowErrorMessage(owner, text, Resources.ErrorMessageCaption);
        }

        /// <summary>
        /// Показывает модальный диалог сообщения предупреждения с кнопками "Да", "Отмена".
        /// </summary>
        /// <param name="owner">An object that serves as a dialog box's top-level window and owner.</param>
        /// <param name="text">Текст предупреждающего сообщения.</param>
        public static DialogResult ShowWarningMessage(IWin32Window owner, string text)
        {
            return ShowMessageBox(owner, text, "Предупреждение", new DialogResult[] { DialogResult.Yes, DialogResult.Cancel },
                SystemIcons.Warning, 0, MessageBoxIcon.Warning);        
        }

        /// <summary>
        /// Показывает модальный диалог информационного сообщения.
        /// </summary>
        /// <param name="owner">An object that serves as a dialog box's top-level window and owner.</param>
        /// <param name="text">Текст информационного сообщения.</param>
        /// <param name="caption">Заголовок сообщения.</param>
        public static void ShowInfoMessage(IWin32Window owner, string text, string caption)
        {
            ShowMessageBox(owner, text, caption, new DialogResult[] { DialogResult.OK },
                SystemIcons.Information, 0, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Показывает модальный диалог информационного сообщения с заголовком по умолчанию.
        /// </summary>
        /// <param name="owner">An object that serves as a dialog box's top-level window and owner.</param>
        /// <param name="text">Текст информационного сообщения.</param>
        public static void ShowInfoMessage(IWin32Window owner, string text)
        {
            ShowMessageBox(owner, text, "Сообщение", new DialogResult[] { DialogResult.OK },
                SystemIcons.Information, 0, MessageBoxIcon.Information);
        }

        public static DialogResult ContinueWithUnsavedData(IWin32Window owner)
        {
            return ShowConfirmationDialog(owner, "Несохраненные изменения будут утеряны. Продолжить?",
                                                      "Предупреждение", "Да");
        }

        public static DialogResult SaveDataQuestion(IWin32Window owner)
        {
            return ShowMessageBox(owner, "Сохранить изменения?", "Предупреждение", MessageBoxButtons.YesNoCancel,
                                  MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
        }

        #endregion

        #region Работа с Color
        public static Color ErrorBackColor
        {
            get { return Color.Pink; }
        }

        public static Color MakeDarker(Color color)
        {
            double factor = 0.7;
            int a = Math.Max(0, (int)(color.A * factor));
            int r = Math.Max(0, (int)(color.R * factor));
            int g = Math.Max(0, (int)(color.G * factor));
            int b = Math.Max(0, (int)(color.B * factor));
            return Color.FromArgb(a, r, g, b);
        }

        public static Color MakeBrighter(Color color)
        {
            double factor = 0.7;
            int a = Math.Min(255, (int)(color.A / factor));
            int r = Math.Min(255, (int)(color.R / factor));
            int g = Math.Min(255, (int)(color.G / factor));
            int b = Math.Min(255, (int)(color.B / factor));
            return Color.FromArgb(a, r, g, b);
        }

        public static void SetTextBackColor(Control control, bool errorCondition)
        {
            control.BackColor = errorCondition ? GuiUtil.ErrorBackColor : Color.White;
        }

        #endregion

        public static bool CheckForClose(UserControl control)
        {
            ICheckForClose checkControl = control as ICheckForClose;
            if (checkControl == null)
                return true;
            return checkControl.CheckForClose();
        }

    }
}