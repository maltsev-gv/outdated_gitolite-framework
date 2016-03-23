using System;
using DevExpress.XtraScheduler;
using Resto.Framework.GuiCommon.Controls;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Класс шедулера на основе дэвэкспрессовского.
    /// Пока единственное его отличие - поддержка механизма сохранения/загрузки лэйаута
    /// </summary>
    public class RestoSchedulerControl : SchedulerControl
    {
        #region Fields

        private BaseLayoutSaveHelper layoutHelper;

        #endregion

        #region Save/Load layout methods

        public void LoadLayout(string uniqueLayoutName = null)
        {
            using (this.WithoutLayout())
            {
                if (CheckLayoutHelper(uniqueLayoutName))
                {
                    layoutHelper.LoadLayout();
                }
            }
        }

        public void SaveLayout(string uniqueLayoutName = null)
        {
            using (this.WithoutLayout())
            {
                if (CheckLayoutHelper(uniqueLayoutName))
                {
                    layoutHelper.SaveLayout();
                }
            }
        }

        private bool CheckLayoutHelper(string uniqueLayoutName)
        {
            if (layoutHelper != null)
            {
                return true;
            }

            try
            {
                layoutHelper = LayoutSaveHelperBuilder.CreateLayoutSaveHelper(this, null, 
                    false, uniqueLayoutName ?? (GetDefaultLayoutName()));
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }

        private string GetDefaultLayoutName()
        {
            return Parent != null ? Parent.Name : string.Empty;
        }

        /// <summary>
        /// Признак того, что для данного шедулера есть сохранённый лейаут
        /// </summary>
        public bool SavedLayoutExists
        {
            get { return layoutHelper != null && layoutHelper.SavedLayoutExists(); }
        }

        #endregion
    }
}
