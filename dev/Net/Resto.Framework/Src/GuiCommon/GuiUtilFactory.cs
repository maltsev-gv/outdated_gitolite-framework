using Microsoft.Practices.Unity;

namespace Resto.Framework.Common
{
    public static class GuiUtilFactory
    {
        #region Properties

        public static IGuiUtil Instance
        {
            get { return UnityHelper.GetFactoryContainer().Resolve<IGuiUtil>(); }
        }

        #endregion
    }
}