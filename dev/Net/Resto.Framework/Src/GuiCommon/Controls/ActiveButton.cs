using System;
using System.Collections.Generic;
using DevExpress.XtraEditors;
using System.Windows.Forms;
using System.Drawing;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraTab;
using Resto.Framework.Common;
using Resto.Framework.UI.Common;

namespace Resto.Framework.UI.Common
{
    public enum ActiveButtonType
    {
        RefreshButton,
        ApplyButton
    }

    public interface IChangeable
    {
        event EventHandler Changed;
    }
    
    /// <summary>
    /// Кнопка подписывающаяся на изменения значений контролов и изменяющая свой вид.
    /// </summary>
    public class ActiveButton : SimpleButton
    {
        private ActiveButtonType type = ActiveButtonType.RefreshButton;
        private SubscribedControlWrap[] subscribedControls;
        private UserControl mainControl;

        private static readonly Dictionary<ActiveButtonType, string> buttonTextByType = new Dictionary<ActiveButtonType, string>();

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

        void ActiveButton_ParentChanged(object sender, EventArgs e)
        {
            if ((mainControl != null) || !(sender is Control))
            {
                return;
            }

            Control parent = ((Control) sender).Parent;

            if (parent == null)
            {
                return;
            }

            if (parent is XtraTabPage)
            {
                mainControl = TabManager.INSTANCE.GetControlById(parent.Tag.ToString());
                Type = type;
                return;
            }

            parent.ParentChanged += ActiveButton_ParentChanged;
        }

        #region Classes

        public class SubscribedControlWrap
        {
            private Control subscribedControl;

            public SubscribedControlWrap()
            {
            }

            public SubscribedControlWrap(Control control)
            {
                SubscribedControl = control;
            }

            public Control SubscribedControl
            {
                get
                {
                    return subscribedControl;
                }
                set
                {
                    if (!(value is BaseEdit || value is IChangeable))
                    {
                        throw new RestoException(
                            "Добавляемый контрол должен быть унаследован от BaseEdit из DevExpress.XtraEditors, " +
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
                    Font = new Font(Font, FontStyle.Bold);
                    break;

                case ActiveButtonType.ApplyButton:
                    Enabled = true;
                    break;
            }
        }

        private bool UseCustomeText()
        {
            if(String.IsNullOrEmpty(Text))
            {
                return false;
            }

            foreach(ActiveButtonType buttonType in buttonTextByType.Keys)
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
            get
            {
                return type;
            }
            set
            {
                type = value;

                ShortcutHelper.UnSubscribeToShortcut(mainControl, this);

                if (!UseCustomeText())
                {
                    base.Text = buttonTextByType[type];
                }

                switch (type)
                {
                    case ActiveButtonType.RefreshButton:
                        ShortcutHelper.SubscribeToShortcut(mainControl, this, (Keys.Control | Keys.R));
                        ShortcutHelper.SubscribeToShortcut(mainControl, this, Keys.F5);
                        break;
                    case ActiveButtonType.ApplyButton:
                        ShortcutHelper.SubscribeToShortcut(mainControl, this, (Keys.Control | Keys.S));
                        break;
                }

                Enabled = (type != ActiveButtonType.ApplyButton);
            }
        }

        public SubscribedControlWrap[] SubscribedControls
        {
            get
            {
                return subscribedControls;
            }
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
                    if (cw.SubscribedControl == null || list.Contains(cw.SubscribedControl))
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

        #endregion

        /*private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);

        }*/

    }
}
