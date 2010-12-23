using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    public enum ActiveButtonType
    {
        RefreshButton,
        ApplyButton,
        SensitiveButton
    }

    public interface IChangeable
    {
        event EventHandler Changed;
    }

    /// <summary>
    /// Кнопка, подписывающаяся на изменения значений контролов и изменяющая свой вид.
    /// </summary>
    public class ActiveButton : SimpleButton
    {
        private static readonly Dictionary<ActiveButtonType, string> buttonTextByType =
            new Dictionary<ActiveButtonType, string>();

        private SubscribedControlWrap[] subscribedControls;
        private ActiveButtonType type = ActiveButtonType.RefreshButton;

        static ActiveButton()
        {
            buttonTextByType[ActiveButtonType.RefreshButton] = "Обновить";
            buttonTextByType[ActiveButtonType.ApplyButton] = "Применить";
        }

        public ActiveButton()
        {
            Click += ActiveButton_Click;
            ParentChanged += ActiveButton_ParentChanged;
        }

        private void ActiveButton_ParentChanged(object sender, EventArgs e)
        {
            SubscribeToShortcuts();
        }

        private void SubscribeToShortcuts()
        {
            switch (type)
            {
                case ActiveButtonType.RefreshButton:
                    {
                        ShortcutHelper.SubscribeControl(
                            this,
                            this,
                            ActiveButton_ParentChanged,
                            (Keys.Control | Keys.R));

                        ShortcutHelper.SubscribeControl(
                            this,
                            this,
                            ActiveButton_ParentChanged,
                            Keys.F5);

                        break;
                    }

                case ActiveButtonType.ApplyButton:
                    {
                        ShortcutHelper.SubscribeControl(
                            this,
                            this,
                            ActiveButton_ParentChanged,
                            (Keys.Control | Keys.S));

                        break;
                    }
            }
        }

        private void SubscribeControls(IEnumerable<SubscribedControlWrap> subscribedControlWraps)
        {
            SubscribeControls(subscribedControlWraps, false);
        }

        private void UnSubscribeControls(IEnumerable<SubscribedControlWrap> subscribedControlWraps)
        {
            SubscribeControls(subscribedControlWraps, true);
        }

        private void SubscribeControls(IEnumerable<SubscribedControlWrap> subscribedControlWraps, bool unSubscribe)
        {
            if (subscribedControlWraps == null)
            {
                return;
            }

            foreach (SubscribedControlWrap cw in subscribedControlWraps)
            {
                Control control = cw.SubscribedControl;

                if (control is BaseEdit)
                {
                    if (unSubscribe)
                    {
                        ((BaseEdit)control).EditValueChanging -= BaseEdit_EditValueChanging;
                    }
                    else
                    {
                        ((BaseEdit)control).EditValueChanging += BaseEdit_EditValueChanging;
                    }
                }
                if (control is BaseCheckedListBoxControl)
                {
                    if (unSubscribe)
                    {
                        ((BaseCheckedListBoxControl)control).ItemCheck -= MakeChanged;
                    }
                    else
                    {
                        ((BaseCheckedListBoxControl)control).ItemCheck += MakeChanged;
                    }
                }
                else if (control is IChangeable)
                {
                    if (unSubscribe)
                    {
                        ((IChangeable)control).Changed -= IChangeable_Changed;
                    }
                    else
                    {
                        ((IChangeable)control).Changed += IChangeable_Changed;
                    }
                }
            }
        }

        private void MakeChanged(object sender, EventArgs e)
        {
            Changed();
        }

        private void BaseEdit_EditValueChanging(object sender, ChangingEventArgs e)
        {
            Changed();
        }

        private void IChangeable_Changed(object sender, EventArgs e)
        {
            Changed();
        }

        private void ActiveButton_Click(object sender, EventArgs e)
        {
            NoChanged();
        }

        private void Changed()
        {
            switch (type)
            {
                case ActiveButtonType.RefreshButton:
                case ActiveButtonType.SensitiveButton:
                    Font = new Font(Font, FontStyle.Bold);
                    break;

                case ActiveButtonType.ApplyButton:
                    Enabled = true;
                    break;
            }
        }

        private bool UseCustomeText()
        {
            if (String.IsNullOrEmpty(Text))
            {
                return false;
            }

            foreach (ActiveButtonType buttonType in buttonTextByType.Keys)
            {
                if (Text == buttonTextByType[buttonType])
                {
                    return false;
                }
            }

            return true;
        }

        public void NoChanged()
        {
            switch (type)
            {
                case ActiveButtonType.RefreshButton:
                case ActiveButtonType.SensitiveButton:
                    Font = new Font(Font, FontStyle.Regular);
                    break;

                case ActiveButtonType.ApplyButton:
                    Enabled = false;
                    break;
            }
        }

        #region Properties

        public ActiveButtonType Type
        {
            get { return type; }
            set
            {
                type = value;

                if (!UseCustomeText())
                {
                    base.Text = buttonTextByType[type];
                }

                SubscribeToShortcuts();

                Enabled = (type != ActiveButtonType.ApplyButton);
            }
        }

        public SubscribedControlWrap[] SubscribedControls
        {
            get { return subscribedControls; }
            set
            {
                UnSubscribeControls(subscribedControls);

                if (value == null)
                {
                    subscribedControls = null;
                    return;
                }

                List<Control> list = new List<Control>();

                for (int i = 0; i < value.Length; i++)
                {
                    SubscribedControlWrap cw = value[i];

                    if (cw.SubscribedControl == null ||
                        list.Contains(cw.SubscribedControl))
                    {
                        continue;
                    }

                    list.Add(cw.SubscribedControl);
                }

                subscribedControls = new SubscribedControlWrap[list.Count];

                for (int i = 0; i < list.Count; i++)
                {
                    subscribedControls[i] = new SubscribedControlWrap(list[i]);
                }

                SubscribeControls(subscribedControls);
            }
        }

        #endregion Properties

        #region Classes

        public class SubscribedControlWrap
        {
            private Control subscribedControl;

            public static implicit operator SubscribedControlWrap(Control control)
            {
                return new SubscribedControlWrap(control);
            }

            public SubscribedControlWrap()
            {
            }

            public SubscribedControlWrap(Control control)
            {
                SubscribedControl = control;
            }

            public Control SubscribedControl
            {
                get { return subscribedControl; }
                set
                {
                    if (!(value is BaseEdit || value is IChangeable || value is BaseCheckedListBoxControl))
                    {
                        throw new RestoException(
                            "Добавляемый контрол должен быть унаследован от BaseEdit, BaseCheckedListBoxControl из DevExpress.XtraEditors, " +
                            "либо реализовывать интерфейс IChangeable из Resto.Framework.UI.Common."
                            );
                    }
                    subscribedControl = value;
                }
            }

            public override string ToString()
            {
                if (subscribedControl != null)
                {
                    return subscribedControl.Name;
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        #endregion

        /*private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);

        }*/
    }
}