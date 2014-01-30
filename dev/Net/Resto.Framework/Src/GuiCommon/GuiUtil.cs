using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using DevExpress.Utils.Controls;
using DevExpress.XtraEditors;
using JetBrains.Annotations;
using Microsoft.Practices.Unity;
using Resto.Framework.Properties;

namespace Resto.Framework.Common
{
    public static class GuiUtilFactory
    {
        public static IGuiUtil Instance
        {
            get { return UnityHelper.GetFactoryContainer().Resolve<IGuiUtil>(); }
        }
    }

    public interface IGuiUtil
    {
        void ShowErrorMessage(IWin32Window owner, string text, string caption);
        void ShowErrorMessage(IWin32Window owner, string text);
        DialogResult ShowYesNoMessageBox(IWin32Window owner, string message);

        DialogResult ShowMessageBox(IWin32Window owner, string text, string caption,
                                    MessageBoxButtons buttons, MessageBoxIcon icon,
                                    MessageBoxDefaultButton defButton);
    }

    internal class GuiUtilInternal : IGuiUtil
    {
        #region IGuiUtil Members

        public void ShowErrorMessage(IWin32Window owner, string text, string caption)
        {
            GuiUtil.ShowErrorMessage(owner, text, caption);
        }

        public void ShowErrorMessage(IWin32Window owner, string text)
        {
            GuiUtil.ShowErrorMessage(owner, text);
        }

        public DialogResult ShowYesNoMessageBox(IWin32Window owner, string message)
        {
            return GuiUtil.ShowYesNoMessageBox(owner, message);
        }

        public DialogResult ShowMessageBox(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defButton)
        {
            return GuiUtil.ShowMessageBox(owner, text, caption, buttons, icon, defButton);
        }

        #endregion
    }

    public static class GuiUtil
    {
        #region Delegates

        public delegate void Runnable();

        public delegate void ShowErrorFormDelegate(string text, IWin32Window parent);

        #endregion

        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(GuiUtil));
        public static ShowErrorFormDelegate ShowErrorForm;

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
                            logWrapper.Log.Error(
                                string.Format("GuiUtil.ExecLater failed for {0}:{1}", runnable.Target,
                                              runnable.Method), e);
                        }
                    });
            }
        }

        public static bool CheckForClose(UserControl control)
        {
            var checkControl = control as ICheckForClose;
            if (checkControl == null)
                return true;
            return checkControl.CheckForClose();
        }

        #region Dialogs

        #region General

        /// <summary>
        /// Выводит модальный диалог.
        /// </summary>
        /// <param name="owner">Родительская форма.</param>
        /// <param name="text">Сообщение.</param>
        /// <param name="caption">Заголовок.</param>
        /// <param name="buttons">Кнопки.</param>
        /// <param name="icon">Иконка</param>
        /// <param name="defaultButton">Кнопка по умолчанию. Срабатывает по Enter.</param>
        /// <param name="cancelButton">Кнопка отмены. Срабатывает по Esc.</param>
        /// <param name="buttonCaptions">Текст для кнопок. Может содержать только кнопки для замены, для тех,
        /// которые не будут перечислены будет использован текст по умолчанию.</param>
        /// <returns>Результат, нажатой кнопки.</returns>
        public static DialogResult ShowMessageBox(IWin32Window owner, string text, string caption,
                                                  [NotNull] DialogResult[] buttons,
                                                  MessageBoxIcon icon, DialogResult defaultButton,
                                                  DialogResult cancelButton,
                                                  [NotNull] IDictionary<DialogResult, string> buttonCaptions)
        {
            using (var dialog = new XtraMessageBoxForm())
            {
                if (cancelButton != DialogResult.None)
                {
                    dialog.KeyDown +=
                        (sender, e) =>
                        {
                            if (e.KeyCode == Keys.Escape)
                            {
                                dialog.DialogResult = cancelButton;
                                dialog.Close();
                            }
                        };
                }
                if (buttonCaptions.Any())
                {
                    dialog.ControlAdded +=
                        (sender, e) =>
                        {
                            var button = e.Control as SimpleButton;
                            if (button != null && buttonCaptions.ContainsKey(button.DialogResult))
                            {
                                button.MinimumSize = button.Size;
                                button.Text = buttonCaptions[button.DialogResult];
                                button.Width = ((IXtraResizableControl)button).MinSize.Width;
                            }
                        };
                }
                return
                    dialog.ShowMessageBoxDialog(new XtraMessageBoxArgs(owner, text, caption, buttons,
                                                                       icon.ToSystemIcon(),
                                                                       buttons.IndexOf(defaultButton)));
            }
        }

        #endregion

        #region Confirmation

        /// <summary>
        /// Показывает модальный диалог с кнопками подтверждения и отмены с заголовком диалога по умолчанию.
        /// </summary>
        /// <param name="owner">An object that serves as a dialog box's top-level window and owner.</param>
        /// <param name="message">Текст для отображения в диалоге.</param>
        /// <param name="confirmButtonCaption">Текст для отображения в кнопке подтверждения.</param>
        public static DialogResult ShowConfirmationDialog(IWin32Window owner, string message,
                                                          string confirmButtonCaption)
        {
            return ShowConfirmationDialog(owner, message, Resources.DefaultConfirmationDialogCaption,
                                          confirmButtonCaption);
        }

        /// <summary>
        /// Показывает модальный диалог с кнопками подтверждения и отмены. Заголовок кнопки подтверждения можно менять.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="text"></param>
        /// <param name="caption"></param>
        /// <param name="confirmButtonCaption"></param>
        /// <returns></returns>
        public static DialogResult ShowConfirmationDialog(IWin32Window owner, string text, string caption,
                                                          string confirmButtonCaption)
        {
            return ShowMessageBox(owner, text, caption, new[] { DialogResult.Yes, DialogResult.Cancel },
                                  MessageBoxIcon.Question, DialogResult.Yes, DialogResult.Cancel,
                                  new Dictionary<DialogResult, string> { { DialogResult.Yes, confirmButtonCaption } });
        }

        /// <summary>
        /// Показывает модальный диалог с кнопками подтверждения, альтернативного выбора и отмены. 
        /// Заголовок кнопки подтверждения и альтернативного выбора можно менять.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="text"></param>
        /// <param name="caption"></param>
        /// <param name="yesButtonCaption"></param>
        /// <param name="noButtonCaption"></param>
        /// <returns></returns>
        public static DialogResult ShowExtraConfirmationDialog(IWin32Window owner, string text, string caption,
                                                               string yesButtonCaption, string noButtonCaption)
        {
            return ShowMessageBox(owner, text, caption, new[] { DialogResult.Yes, DialogResult.No, DialogResult.Cancel },
                                  MessageBoxIcon.Question, DialogResult.Yes, DialogResult.Cancel,
                                  new Dictionary<DialogResult, string> { { DialogResult.Yes, yesButtonCaption }, { DialogResult.No, noButtonCaption } });
        }

        /// <summary>
        /// Показывает модальный диалог с кнопками подтверждения, альтернативного выбора и отмены. 
        /// Заголовок всех кнопок можно менять.
        /// </summary>
        public static DialogResult ShowExtraConfirmationDialog(IWin32Window owner, string text, string caption,
                                                               string yesButtonCaption, string noButtonCaption, string cancelButtonCaption)
        {
            return ShowMessageBox(owner, text, caption, new[] { DialogResult.Yes, DialogResult.No, DialogResult.Cancel },
                                  MessageBoxIcon.Question, DialogResult.Yes, DialogResult.Cancel,
                                  new Dictionary<DialogResult, string> { { DialogResult.Yes, yesButtonCaption }, { DialogResult.No, noButtonCaption }, { DialogResult.Cancel, cancelButtonCaption } });
        }
        #endregion

        #region Yes/No

        /// <summary>
        /// Показывает модальный диалог с кнопками "Да" и "Нет", в котором
        /// клавиша Escape работает как нажатие кнопки "Нет"
        /// </summary>
        public static DialogResult ShowYesNoMessageBox(IWin32Window owner, string message)
        {
            return ShowYesNoMessageBox(owner, message, Resources.DefaultConfirmationDialogCaption);
        }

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
                ShowMessageBox(owner, message, caption, new[] { DialogResult.Yes, DialogResult.No },
                               MessageBoxIcon.Question, DialogResult.Yes, DialogResult.No,
                               new Dictionary<DialogResult, string>());
        }

        /// <summary>
        /// Показывает модальный диалог с кнопками "Да" и "Отмена"
        /// </summary>
        public static DialogResult ShowYesCancelMessageBox(IWin32Window owner, string message)
        {
            return
                ShowMessageBox(owner, message, Resources.DefaultConfirmationDialogCaption,
                               new[] { DialogResult.Yes, DialogResult.Cancel },
                               MessageBoxIcon.Question, DialogResult.Yes, DialogResult.Cancel,
                               new Dictionary<DialogResult, string>());
        }

        /// <summary>
        /// Показывает модальный диалог с кнопками "Да", "Нет" и "Отмена"
        /// </summary>
        public static DialogResult ShowYesNоCancelMessageBox(IWin32Window owner, string message)
        {
            return
                ShowMessageBox(owner, message, Resources.DefaultConfirmationDialogCaption,
                               new[] { DialogResult.Yes, DialogResult.No, DialogResult.Cancel },
                               MessageBoxIcon.Question, DialogResult.Yes, DialogResult.Cancel,
                               new Dictionary<DialogResult, string>());
        }

        #endregion

        #region Ok/Cancel

        /// <summary>
        /// Показывает модальный диалог с кнопками "ОК" и "Отмена", в котором
        /// клавиша Escape работает как нажатие кнопки "Отмена"
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="message"></param>
        /// <param name="caption"></param>
        public static DialogResult ShowOkCancelMessageBox(IWin32Window owner, string message, string caption)
        {
            return ShowMessageBox(owner, message, caption,
                                 new[] { DialogResult.OK, DialogResult.Cancel },
                                 MessageBoxIcon.Question, DialogResult.OK, DialogResult.Cancel,
                                 new Dictionary<DialogResult, string>());
        }

        public static DialogResult ShowOkCancelMessageBox(IWin32Window owner, string message)
        {
            return ShowOkCancelMessageBox(owner, message, Resources.DefaultConfirmationDialogCaption);
        }


        #endregion

        public static DialogResult ShowMessageBox(IWin32Window owner, string text, string caption,
                                                  DialogResult[] buttons, Icon icon, int defaultButton,
                                                  MessageBoxIcon messageBeepSound)
        {
            var form = new XtraMessageBoxForm();
            form.KeyDown +=
                (sender, e) =>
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
                                                  MessageBoxButtons buttons, MessageBoxIcon icon,
                                                  MessageBoxDefaultButton defButton)
        {
            int defButtonIndex;
            switch (defButton)
            {
                case MessageBoxDefaultButton.Button2:
                    defButtonIndex = 1;
                    break;
                case MessageBoxDefaultButton.Button3:
                    defButtonIndex = 2;
                    break;
                default:
                    defButtonIndex = 0;
                    break;
            }
            return ShowMessageBox(owner, text, caption, buttons.ToDialogResults(), icon.ToSystemIcon(), defButtonIndex,
                                  MessageBoxIcon.None);
        }

        public static DialogResult ShowMessageBox(IWin32Window owner, string text, string caption,
                                                  MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return ShowMessageBox(owner, text, caption, buttons, icon, MessageBoxDefaultButton.Button1);
        }

        private static DialogResult[] ToDialogResults(this MessageBoxButtons buttons)
        {
            switch (buttons)
            {
                case MessageBoxButtons.OK:
                    return new[] { DialogResult.OK };
                case MessageBoxButtons.OKCancel:
                    return new[] { DialogResult.OK, DialogResult.Cancel };
                case MessageBoxButtons.YesNo:
                    return new[] { DialogResult.Yes, DialogResult.No };
                case MessageBoxButtons.RetryCancel:
                    return new[] { DialogResult.Retry, DialogResult.Cancel };
                case MessageBoxButtons.YesNoCancel:
                    return new[] { DialogResult.Yes, DialogResult.No, DialogResult.Cancel };
                case MessageBoxButtons.AbortRetryIgnore:
                    return new[] { DialogResult.Abort, DialogResult.Retry, DialogResult.Ignore };
                default:
                    return new[] { DialogResult.OK };
            }
        }


        private static Icon ToSystemIcon(this MessageBoxIcon icon)
        {
            switch (icon)
            {
                case MessageBoxIcon.Question:
                    return SystemIcons.Question;
                case MessageBoxIcon.Warning:
                    return SystemIcons.Warning;
                case MessageBoxIcon.Error:
                    return SystemIcons.Error;
                case MessageBoxIcon.Information:
                    return SystemIcons.Information;
                default:
                    return SystemIcons.Information;
            }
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
            return ShowMessageBox(owner, text, Resources.GuiUtilWarningMessageCaption,
                                  new[] { DialogResult.Yes, DialogResult.Cancel },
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
            ShowMessageBox(owner, text, caption, new[] { DialogResult.OK },
                           SystemIcons.Information, 0, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Показывает модальный диалог информационного сообщения с заголовком по умолчанию.
        /// </summary>
        /// <param name="owner">An object that serves as a dialog box's top-level window and owner.</param>
        /// <param name="text">Текст информационного сообщения.</param>
        public static void ShowInfoMessage(IWin32Window owner, string text)
        {
            ShowMessageBox(owner, text, Resources.GuiUtilInfoMessageCaption, new[] { DialogResult.OK },
                           SystemIcons.Information, 0, MessageBoxIcon.Information);
        }

        public static DialogResult ContinueWithUnsavedData(IWin32Window owner)
        {
            return ShowConfirmationDialog(owner, Resources.GuiUtilContinueWithUnsavedDataMessage,
                                          Resources.GuiUtilWarningMessageCaption, Resources.Yes);
        }

        public static DialogResult SaveDataQuestion(IWin32Window owner)
        {
            return ShowMessageBox(owner, Resources.GuiUtilSaveDataQuestionMessage,
                                  Resources.GuiUtilWarningMessageCaption, MessageBoxButtons.YesNoCancel,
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
            const double factor = 0.7;
            int a = Math.Max(0, (int)(color.A * factor));
            int r = Math.Max(0, (int)(color.R * factor));
            int g = Math.Max(0, (int)(color.G * factor));
            int b = Math.Max(0, (int)(color.B * factor));
            return Color.FromArgb(a, r, g, b);
        }

        public static Color MakeBrighter(Color color)
        {
            const double factor = 0.7;
            int a = Math.Min(255, (int)(color.A / factor));
            int r = Math.Min(255, (int)(color.R / factor));
            int g = Math.Min(255, (int)(color.G / factor));
            int b = Math.Min(255, (int)(color.B / factor));
            return Color.FromArgb(a, r, g, b);
        }

        public static void SetTextBackColor(Control control, bool errorCondition)
        {
            control.BackColor = errorCondition ? ErrorBackColor : Color.White;
        }

        #endregion
    }
}