
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;

// ReSharper disable CheckNamespace
namespace Resto.Framework.UI.Common
// ReSharper restore CheckNamespace
{
    /// <summary>
    /// Специальное представление стиля текста в <see cref="RestoTextEdit"/>
    /// </summary>
    /// <remarks>
    /// Добавлено для стиля Italic в Watermark
    /// </remarks>
    public class RestoTextEditViewInfo : TextEditViewInfo
    {
        #region Constructors

        public RestoTextEditViewInfo(RepositoryItem item)
            : base(item)
        {
        }

        #endregion

        #region Properties

        public new RepositoryItemRestoTextEdit Item
        {
            get { return base.Item as RepositoryItemRestoTextEdit; }
        }

        #endregion

        #region Methods

        public override void UpdatePaintAppearance()
        {
            base.UpdatePaintAppearance();

            if (IsShowNullValuePrompt())
            {
                PaintAppearance.ForeColor = NullValuePromptForeColor;
                PaintAppearance.Font = new System.Drawing.Font(PaintAppearance.Font, System.Drawing.FontStyle.Italic);
            }
        }

        #endregion
    }
}
