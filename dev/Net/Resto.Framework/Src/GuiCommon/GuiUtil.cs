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

using Resto.Framework.Properties;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Вывод разных видов MessageBox
    /// </summary>
    public static class GuiUtil
    {
        #region Delegates

        public delegate void Runnable();

        public delegate void ShowErrorFormDelegate(string text, IWin32Window parent, bool skipLogging = false);

        #endregion

        #region Fields

        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(GuiUtil));

        public static ShowErrorFormDelegate ShowErrorForm;

        #endregion

        #region Properties

        public static Color ErrorBackColor
        {
            get { return Color.Pink; }
        }

        #endregion

        #region Methods

        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Winapi)]
        internal static extern IntPtr GetFocus();

        public static Control GetFocusedControl()
        {
            Control focusedControl = null;
            // To get hold of the focused control:
            var focusedHandle = GetFocus();
            if (focusedHandle != IntPtr.Zero)
            {
                // Note that if the focused Control is not a .Net control, then this will return null.
                focusedControl = Control.FromHandle(focusedHandle);
            }
            return focusedControl;
        }

        public static Form GetParentForm(Control childControl)
        {
            var form = MainFormInstance.MainForm;
            for (var control = childControl; control != null; control = control.Parent)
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
        /// <param name="runnable">Экземпляр делегата для исполнения в UI-потоке.</param>
        public static void InvokeLater(Runnable runnable)
        {
            var form = MainFormInstance.MainForm;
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
                        Exception originalException = null;
                        string originalStackTrace = null;
                        DateTime? originalDateTime = null;
                        try
                        {
                            form.Invoke(new MethodInvoker(() =>
                            {
                                try
                                {
                                    runnable();
                                }
                                catch (Exception e)
                                {
                                    originalDateTime = DateTime.Now;
                                    originalException = e;
                                    originalStackTrace = e.StackTrace;
                                    throw;
                                }
                            }));
                        }
                        catch (Exception e)
                        {
                            logWrapper.Log.Error(
                                string.Format("GuiUtil.ExecLater failed for {0}:{1}", runnable.Target,
                                    runnable.Method), e);

                            if (originalException != null && originalDateTime != null)
                            {
                                // Выводим изначально перехваченное исключение, чтобы не потерять стек трейс.
                                logWrapper.Log.Error(string.Format(
                                    "The exception that originally has been caught on {0} in the UI thread was{1}{2}: {3}{4}", 
                                    originalDateTime.Value.ToString("dd.MM.yyyy HH:mm:ss,fff"), 
                                    Environment.NewLine, 
                                    originalException.GetType(), 
                                    originalException.Message, 
                                    string.IsNullOrEmpty(originalStackTrace) ? string.Empty : Environment.NewLine + originalStackTrace));
                            }
                        }
                    });
            }
        }

        public static bool CheckForClose(UserControl control)
        {
            var checkControl = control as ICheckForClose;
            if (checkControl == null)
            {
                return true;
            }
            return checkControl.CheckForClose();
        }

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

                var args = new XtraMessageBoxArgs(owner, text, caption, buttons,
                    icon.ToSystemIcon(),
                    buttons.IndexOf(defaultButton));

                // Контекстное меню для возможности копирование текста из MessageBox
                var item = new MenuItem(Resources.CopyToClipboard, CopyToClipboardAsText) { Tag = args };
                dialog.ContextMenu = new ContextMenu(new[] { item });
                dialog.Tag = args;

                return dialog.ShowMessageBoxDialog(args);
            }
        }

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
        /// Показывает модальный диалог с кнопками подтверждения и отмены. Заголовок кнопки подтверждения и отмены можно менять.
        /// </summary>
        public static DialogResult ShowConfirmationDialog(IWin32Window owner, string text, string caption,
            string confirmButtonCaption, string cancelButtonCaption)
        {
            return ShowMessageBox(owner, text, caption, new[] { DialogResult.OK, DialogResult.Cancel },
                MessageBoxIcon.Question, DialogResult.OK, DialogResult.Cancel,
                new Dictionary<DialogResult, string> { { DialogResult.OK, confirmButtonCaption }, { DialogResult.Cancel, cancelButtonCaption } });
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

        /// <summary>
        /// Показывает модальный диалог с кнопками "ОК" и "Отмена", в котором
        /// клавиша Escape работает как нажатие кнопки "Отмена"
        /// </summary>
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

        /// <summary>
        /// Показывает диалог вопроса удаления элемента(ов)
        /// </summary>
        /// <returns>true - Пользователь подтвердил продолжение удаления</returns>
        public static bool ShowDeleteMessageBox(IWin32Window owner, bool isMulti)
        {
            var result = ShowYesNoMessageBox(owner,
                isMulti ? Resources.DeleteSelectedItemsQuestion : Resources.DeleteSelectedItemQuestion,
                Resources.DeleteActionCaption);

            return result == DialogResult.Yes;
        }

        /// <summary>
        /// Копирование данных c MessageBox в буфер обмена
        /// </summary>
        private static void CopyToClipboardAsText(object sender, EventArgs e)
        {
            var item = sender as MenuItem;

            if (item == null)
            {
                return;
            }

            var args = item.Tag as XtraMessageBoxArgs;

            if (args == null)
            {
                return;
            }

            var list = new List<string>
            {
                string.Format("Caption: '{0}'", args.Caption),
                "Text",
                "-----------------",
                string.Format("{0}", args.Text),
                "-----------------"
            };

            var text = list.Join(Environment.NewLine);

            Clipboard.SetText(text);
        }

        /// <summary>
        /// Основной методы вывод MessageBox
        /// </summary>
        /// <param name="owner">Handle окна-владельца</param>
        /// <param name="text">Текст сообщения</param>
        /// <param name="caption">Текст заголовка окна</param>
        /// <param name="buttons">Кнопки диалога</param>
        /// <param name="icon">Иконка диалога</param>
        /// <param name="defaultButton">Индекс кнопки по умолчанию в массиве <see cref="buttons"/></param>
        /// <returns>Результат нажатия</returns>
        public static DialogResult ShowMessageBox(
            IWin32Window owner,
            string text,
            string caption,
            DialogResult[] buttons,
            Icon icon,
            int defaultButton)
        {
            using (var form = new XtraMessageBoxForm())
            {
                form.KeyDown +=
                    (sender, e) =>
                    {
                        if (e.KeyCode == Keys.Escape)
                        {
                            form.DialogResult = DialogResult.No;
                            form.Close();
                        }
                    };

                var args = new XtraMessageBoxArgs(owner, text, caption, buttons, icon, defaultButton);

                // Контекстное меню для возможности копирование текста из MessageBox
                var item = new MenuItem(Resources.CopyToClipboard, CopyToClipboardAsText) { Tag = args };
                form.ContextMenu = new ContextMenu(new[] { item });

                form.FormBorderStyle = FormBorderStyle.FixedSingle;
                form.StartPosition = FormStartPosition.CenterParent;
                form.ControlBox = true;
                form.Tag = args;

                return form.ShowMessageBoxDialog(args);
            }
        }

        /// <summary>
        /// Показ окна MessageBox (с указанием кнопки по умолчанию в виде enum)
        /// </summary>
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

            return ShowMessageBox(owner, text, caption, buttons.ToDialogResults(), icon.ToSystemIcon(), defButtonIndex);
        }

        /// <summary>
        /// Показ окна MessageBox (общая форма без указания кнопки по умолчанию)
        /// </summary>
        public static DialogResult ShowMessageBox(IWin32Window owner, string text, string caption,
            MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return ShowMessageBox(owner, text, caption, buttons, icon, MessageBoxDefaultButton.Button1);
        }

        /// <summary>
        /// Преобразование перечисления <see cref="MessageBoxButtons"/> в массив <see cref="DialogResult"/>
        /// </summary>
        public static DialogResult[] ToDialogResults(this MessageBoxButtons buttons)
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

        /// <summary>
        /// Получение системной иконки по типу
        /// </summary>
        public static Icon ToSystemIcon(this MessageBoxIcon icon)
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
                    return null;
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
            ShowMessageBox(owner, text, caption, new[] { DialogResult.OK }, SystemIcons.Error, 0);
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
                SystemIcons.Warning, 0);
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
                SystemIcons.Information, 0);
        }

        /// <summary>
        /// Показывает модальный диалог информационного сообщения с заголовком по умолчанию.
        /// </summary>
        /// <param name="owner">An object that serves as a dialog box's top-level window and owner.</param>
        /// <param name="text">Текст информационного сообщения.</param>
        public static void ShowInfoMessage(IWin32Window owner, string text)
        {
            ShowMessageBox(owner, text, Resources.GuiUtilInfoMessageCaption, new[] { DialogResult.OK },
                SystemIcons.Information, 0);
        }

        /// <summary>
        /// Показывает модальный диалог ">Несохраненные изменения будут утеряны. Продолжить?"
        /// </summary>
        public static DialogResult ContinueWithUnsavedData(IWin32Window owner)
        {
            return ShowConfirmationDialog(owner, Resources.GuiUtilContinueWithUnsavedDataMessage,
                Resources.GuiUtilWarningMessageCaption, Resources.Yes);
        }

        /// <summary>
        /// Показывает модальный диалог "Сохранить изменения?"
        /// </summary>
        public static DialogResult SaveDataQuestion(IWin32Window owner)
        {
            return ShowMessageBox(owner, Resources.GuiUtilSaveDataQuestionMessage,
                Resources.GuiUtilWarningMessageCaption, MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
        }

        public static Color MakeDarker(Color color)
        {
            const double factor = 0.7;
            var a = Math.Max(0, (int)(color.A * factor));
            var r = Math.Max(0, (int)(color.R * factor));
            var g = Math.Max(0, (int)(color.G * factor));
            var b = Math.Max(0, (int)(color.B * factor));
            return Color.FromArgb(a, r, g, b);
        }

        public static Color MakeBrighter(Color color)
        {
            const double factor = 0.7;
            var a = Math.Min(255, (int)(color.A / factor));
            var r = Math.Min(255, (int)(color.R / factor));
            var g = Math.Min(255, (int)(color.G / factor));
            var b = Math.Min(255, (int)(color.B / factor));
            return Color.FromArgb(a, r, g, b);
        }

        public static void SetTextBackColor(Control control, bool errorCondition)
        {
            control.BackColor = errorCondition ? ErrorBackColor : Color.White;
        }

        /// <summary>
        /// Определение масштаба монитора (100%, 125%, 150%, пользовательский)
        /// </summary>
        public static int GetScreenScale()
        {
            using (var btn = new Button())
            {
                int dpi;
                using (var g = btn.CreateGraphics())
                {
                    dpi = (int)g.DpiX;
                }

                return (int)Math.Round((dpi * 100) / (decimal)96);
            }
        }

        #endregion
    }
}