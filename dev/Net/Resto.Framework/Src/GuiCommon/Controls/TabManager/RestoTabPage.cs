using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using DevExpress.XtraTab;
using DevExpress.XtraEditors;
using Resto.Framework.Common;
using DevExpress.Utils;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Класс вкладки окон приложения.
    /// Вкладка содержит "основной элемент управления".
    /// Вкладка предоставляет свой идентификатор через свойство <see cref="Control.Tag"/>.
    /// </summary>
    public sealed class RestoTabPage : XtraTabPage
    {
        #region Private fields

        private static readonly Font captionFont = new Font("Tahoma", 16);

        /// <summary>
        /// Группирующий элемент управления верхнего уровня, содержит непосредственно 
        /// Основной элемент управления вкладки.
        /// </summary>
        private readonly GroupControl group;

        /// <summary>
        /// Основной элемент управления вкладки.
        /// </summary>
        private readonly Control userControl; 

        #endregion

        #region Constructor(s)

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="RestoTabPage"/>.
        /// </summary>
        /// <param name="parent">Контейнер для данной вкладки.</param>
        /// <param name="id">Идентификатор вкладки.</param>
        /// <param name="name">Заголовок вкладки.</param>
        /// <param name="userControl">Основной элемент управления вкладки.</param>
        internal RestoTabPage(XtraTabControl parent, string id, string name, Control userControl)
        {
            if (userControl == null)
            {
                throw new RestoException("User control must be defined");
            }

            this.userControl = userControl;
            Tag = id;

            parent.TabPages.Insert(0, this);

            bool showGroup = true;

            var extendedUserControl = userControl as IExtendedRestoTabPageControl;
            if (extendedUserControl != null)
            {
                showGroup = !extendedUserControl.TabWithoutGroup;
            }

            userControl.Dock = DockStyle.Fill;

            if (showGroup)
            {
                group = new GroupControl
                {
                    Dock = DockStyle.Fill
                };
                group.AppearanceCaption.Font = captionFont;
                group.AppearanceCaption.TextOptions.Trimming = Trimming.EllipsisWord;
                group.ShowCaption = true;
                Controls.Add(group);
                group.Controls.Add(userControl);
            }
            else
            {
                Controls.Add(userControl);                
            }

            Text = name;
            ShowCloseButton = DefaultBoolean.True;
        } 

        #endregion
        
        #region Properties

        [Localizable(true)]
        public override string Text
        {
            get { return base.Text; }
            set
            {
                base.Text = value;
                if (group != null)
                {
                    group.Text = value;
                }
            }
        }

        /// <summary>
        /// Основной элемент управления данной вкладки.
        /// </summary>
        public Control UserControl
        {
            get { return userControl; }
        } 

        #endregion
    }
}