using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    public delegate void ShortcutActionDelegate();

    /// <summary>
    /// Класс помогающий подписывать контролы на горячие клавиши
    /// </summary>
    public static class ShortcutHelper
    {
        private static readonly Dictionary<Keys, string> altKeys = new Dictionary<Keys, string>();

        private static readonly Dictionary<UserControl, Dictionary<SimpleButton, List<Keys>>> controlButtonKeysAssoc =
            new Dictionary<UserControl, Dictionary<SimpleButton, List<Keys>>>();

        private static readonly Dictionary<UserControl, Dictionary<Keys, ShortcutActionDelegate>> delegateAssocList =
            new Dictionary<UserControl, Dictionary<Keys, ShortcutActionDelegate>>();

        private static readonly string keysSeparator = "+";

        static ShortcutHelper()
        {
            Form mainForm = MainFormInstance.MainForm;

            if (mainForm != null)
            {
                mainForm.KeyPreview = true;
                mainForm.KeyDown += MainForm_KeyDown;
            }

            altKeys[Keys.Control] = "Ctrl";
            altKeys[Keys.Alt] = "Alt";
            altKeys[Keys.Shift] = "Shift";
        }

        // Если обработчик KeyDown инициирует появление диалогового окна 
        // (например, сообщение "Нельзя провести документ только с нулевыми строками.", см. RMS-30144),
        // то событие OnKeyDown может перегенериться. Похоже, что это глюк WinForms или DevExpress,
        // делаем костыль, не позволяющий повторно вызываться обработчику события
        private static bool handlingKeyDown = false;

        /// <summary>
        /// Обрабатываем нажатия клавиш
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private static void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (handlingKeyDown) return;

            handlingKeyDown = true;
            try
            {
                UserControl curControl = TabManager.INSTANCE.GetCurrentControl();
                if (curControl == null)
                {
                    return;
                }

                if (controlButtonKeysAssoc.ContainsKey(curControl))
                {
                    Dictionary<SimpleButton, List<Keys>> buttonKeysAssoc = controlButtonKeysAssoc[curControl];

                    foreach (SimpleButton button in buttonKeysAssoc.Keys)
                    {
                        List<Keys> keysList = buttonKeysAssoc[button];
                        if (keysList != null && keysList.Contains(e.KeyData))
                        {
                            button.PerformClick();

                            if (!controlButtonKeysAssoc.ContainsKey(curControl))
                            {
                                // если контрол был удалён из списка <see cref="control_Disposed" />
                                break;
                            }
                        }
                    }
                }
                else if (delegateAssocList.ContainsKey(curControl) &&
                         delegateAssocList[curControl].ContainsKey(e.KeyData))
                {
                    delegateAssocList[curControl][e.KeyData].Invoke();
                }
            }
            finally
            {
                handlingKeyDown = false;
            }
        }

        /// <summary>
        /// Подписываем контрол на горячую клавишу
        /// </summary>
        /// <param name="parent">Родительский контрол</param>
        /// <param name="dlg">Делегат, вызываемый по горячей клавише</param>
        /// <param name="ParentChanged"></param>
        /// <param name="keys">Клавиша</param>
        public static void SubscribeControl(Control parent, ShortcutActionDelegate dlg, EventHandler ParentChanged,
                                            Keys keys)
        {
            while (parent != null)
            {
                XtraTabPage page = parent.Parent as XtraTabPage;
                UserControl ctrl = parent as UserControl;
                if (ctrl != null)
                {
                    if (page != null)
                    {
                        page.ParentChanged += ParentChanged;
                    }
                    UnSubscribeToShortcut(ctrl, keys, dlg);
                    SubscribeToShortcut(ctrl, keys, dlg);

                    return;
                }
                parent.ParentChanged += ParentChanged;
                parent = parent.Parent;
            }
        }

        /// <summary>
        /// Подписываем кнопку на горячую клавишу
        /// </summary>
        /// <param name="parent">Родительский контрол</param>
        /// <param name="button">Кнопка, подписываемая на клавишу</param>
        /// <param name="ParentChanged"></param>
        /// <param name="keys">Клавиша</param>
        public static void SubscribeControl(Control parent, SimpleButton button, EventHandler ParentChanged, Keys keys)
        {
            while (parent != null)
            {
                XtraTabPage page = parent.Parent as XtraTabPage;
                UserControl ctrl = parent as UserControl;
                if (ctrl != null)
                {
                    if (page != null)
                    {
                        page.ParentChanged += ParentChanged;
                    }
                    SubscribeToShortcut(ctrl, button, keys);

                    return;
                }
                parent.ParentChanged += ParentChanged;
                parent = parent.Parent;
            }
        }

        /// <summary>
        /// Подписываем книпку на горячую клавишу
        /// </summary>
        /// <param name="ctrl">Родительский контрол</param>
        /// <param name="button">Кнопка</param>
        /// <param name="keys">Клавиша</param>
        public static void SubscribeToShortcut(UserControl ctrl, SimpleButton button, Keys keys)
        {
            if (ctrl == null || button == null || keys == Keys.None)
            {
                return;
            }

            if (!controlButtonKeysAssoc.ContainsKey(ctrl))
            {
                controlButtonKeysAssoc[ctrl] = new Dictionary<SimpleButton, List<Keys>>();
                ctrl.Disposed += new EventHandler(control_Disposed);
            }

            if (!controlButtonKeysAssoc[ctrl].ContainsKey(button) ||
                controlButtonKeysAssoc[ctrl][button] == null)
            {
                controlButtonKeysAssoc[ctrl][button] = new List<Keys>();
            }

            controlButtonKeysAssoc[ctrl][button].Add(keys);

            button.ToolTip = GetToolTip(ctrl, button);
        }

        private static void control_Disposed(object sender, EventArgs e)
        {
            UserControl control = (UserControl)sender;
            if (controlButtonKeysAssoc.ContainsKey(control))
            {
                Dictionary<SimpleButton, List<Keys>> shortcuts = controlButtonKeysAssoc[control];
                if (shortcuts != null && shortcuts.Count > 0)
                {
                    // Так как при вызове UnSubscribeToShortcut коллекция изменяется, предварительно копируем элементы.
                    SimpleButton[] buttons = new SimpleButton[shortcuts.Keys.Count];
                    shortcuts.Keys.CopyTo(buttons, 0);
                    foreach (SimpleButton button in buttons)
                    {
                        UnSubscribeToShortcut(control, button);
                    }
                }
                controlButtonKeysAssoc.Remove(control);
            }
            if (delegateAssocList.ContainsKey(control))
            {
                delegateAssocList.Remove(control);
            }
        }

        /// <summary>
        /// Отписываем кнопку от горячих клавиш
        /// </summary>
        /// <param name="ctrl"></param>
        /// <param name="button"></param>
        public static void UnSubscribeToShortcut(UserControl ctrl, SimpleButton button)
        {
            if (ctrl == null || button == null)
            {
                return;
            }

            if (controlButtonKeysAssoc.ContainsKey(ctrl) && controlButtonKeysAssoc[ctrl].ContainsKey(button))
            {
                controlButtonKeysAssoc[ctrl].Remove(button);
                button.ToolTip = string.Empty;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ctrl"></param>
        /// <param name="keys"></param>
        /// <param name="dlg"></param>
        public static void SubscribeToShortcut(UserControl ctrl, Keys keys, ShortcutActionDelegate dlg)
        {
            if (!delegateAssocList.ContainsKey(ctrl))
            {
                delegateAssocList[ctrl] = new Dictionary<Keys, ShortcutActionDelegate>();
                ctrl.Disposed += new EventHandler(control_Disposed);
            }
            delegateAssocList[ctrl][keys] = dlg;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ctrl"></param>
        /// <param name="keys"></param>
        /// <param name="dlg"></param>
        public static void UnSubscribeToShortcut(UserControl ctrl, Keys keys, ShortcutActionDelegate dlg)
        {
            if (delegateAssocList.ContainsKey(ctrl) && delegateAssocList[ctrl].ContainsKey(keys))
            {
                delegateAssocList[ctrl].Remove(keys);
            }
        }

        /// <summary>
        /// Создаем тултип для клавиши
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        private static string KeysToString(Keys keys)
        {
            string str = string.Empty;

            foreach (Keys altKey in altKeys.Keys)
            {
                if ((keys & altKey) != altKey)
                {
                    continue;
                }

                keys = altKey ^ keys;

                if (str != string.Empty)
                {
                    str += keysSeparator;
                }
                str += altKeys[altKey];
            }

            if (str != string.Empty)
            {
                str += keysSeparator;
            }
            str += keys.ToString();

            return str;
        }

        /// <summary>
        /// Создаем тултип для клавиши
        /// </summary>
        /// <param name="control"></param>
        /// <param name="button"></param>
        /// <returns></returns>
        private static string GetToolTip(UserControl control, SimpleButton button)
        {
            if (!controlButtonKeysAssoc.ContainsKey(control) ||
                !controlButtonKeysAssoc[control].ContainsKey(button))
            {
                return string.Empty;
            }

            List<Keys> keysList = controlButtonKeysAssoc[control][button];

            if (keysList == null)
            {
                return string.Empty;
            }

            string str = string.Empty;
            List<string> usedStrings = new List<string>();

            foreach (Keys keys in keysList)
            {
                string keyString = KeysToString(keys);
                if (keyString != string.Empty && !usedStrings.Contains(keyString))
                {
                    if (str != String.Empty)
                        str += ", ";
                    str += keyString;
                }
                usedStrings.Add(keyString);
            }

            return str;
        }
    }
}