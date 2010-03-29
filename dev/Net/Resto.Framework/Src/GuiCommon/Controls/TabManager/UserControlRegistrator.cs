using System.Windows.Forms;
using System.Diagnostics.Contracts;
using JetBrains.Annotations;
using Resto.Framework.Plugin;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Класс, производящий регистрацию создаваемых контролов в системе
    /// </summary>
    public class UserControlRegistrator
    {
        private static readonly UserControlRegistrator instance = new UserControlRegistrator();

        public static UserControlRegistrator Instance
        {
            get { return instance; }
        }

        private UserControlRegistrator()
        {
            
        }

        /// <summary>
        /// Метод выполняет регистрацию контрола в системе
        /// </summary>
        /// <param name="userControl">
        /// Регистрируемый контрол 
        /// </param>
        /// <remarks>
        /// Если регистрируемый контрол поддерживает интерфейс <see cref="IControlSupportPlugins"/>
        /// То регистратор производит инъектирование плагинов
        /// </remarks>
        public void RegisterControl([NotNull]object userControl)
        {
            Contract.Requires(userControl != null);

            if (userControl is IControlSupportPlugins)
            {
                PluginManager.Instance.InjectSupportedPlugins((IControlSupportPlugins) userControl);
            }
        }
    }
} 