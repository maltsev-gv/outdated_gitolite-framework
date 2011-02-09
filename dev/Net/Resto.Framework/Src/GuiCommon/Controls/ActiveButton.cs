using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using JetBrains.Annotations;
using Resto.Framework.Common;
using Resto.Framework.Properties;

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

        [CanBeNull]
        private SubscribedControlWrap[] subscribedControls;
        private ActiveButtonType type = ActiveButtonType.RefreshButton;

        static ActiveButton()
        {
            buttonTextByType[ActiveButtonType.RefreshButton] = Resources.Refresh;
            buttonTextByType[ActiveButtonType.ApplyButton] = Resources.Apply;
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

        private void SubscribeControls([NotNull] IEnumerable<SubscribedControlWrap> subscribedControlWraps)
        {
            foreach (var control in subscribedControlWraps.Select(cw => cw.SubscribedControl))
            {
                if (control is BaseEdit)
                    ((BaseEdit)control).EditValueChanging += BaseEdit_EditValueChanging;

                if (control is BaseCheckedListBoxControl)
                    ((BaseCheckedListBoxControl)control).ItemCheck += MakeChanged;
                else if (control is IChangeable)
                    ((IChangeable)control).Changed += IChangeable_Changed;
            }
        }

        private void UnSubscribeControls([CanBeNull] IEnumerable<SubscribedControlWrap> subscribedControlWraps)
        {
            if (subscribedControlWraps == null)
                return;

            foreach (var control in subscribedControlWraps.Select(cw => cw.SubscribedControl))
            {
                if (control is BaseEdit)
                    ((BaseEdit)control).EditValueChanging -= BaseEdit_EditValueChanging;

                if (control is BaseCheckedListBoxControl)
                    ((BaseCheckedListBoxControl)control).ItemCheck -= MakeChanged;
                else if (control is IChangeable)
                    ((IChangeable)control).Changed -= IChangeable_Changed;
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
                return false;

            return buttonTextByType.Keys.All(buttonType => Text != buttonTextByType[buttonType]);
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

                Enabled = type != ActiveButtonType.ApplyButton;
            }
        }

        [CanBeNull]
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

                subscribedControls = value
                    .Select(cw => cw.SubscribedControl)
                    .Where(subscribedControl => subscribedControl != null)
                    .Distinct()
                    .Select(subscribedControl => new SubscribedControlWrap(subscribedControl))
                    .ToArray();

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
                return subscribedControl != null ? subscribedControl.Name : string.Empty;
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