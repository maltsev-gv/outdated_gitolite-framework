using Resto.BackApi.Core.Plugin;

namespace Resto.Framework.Plugin
{
    /// <summary>
    /// Плагин с активацией.
    /// </summary>
    public interface IActivatablePlugin : IPlugin
    {
        /// <summary>
        /// Метод, вызываемый во время загрузки плагина.
        /// </summary>
        void Activate();
    }
}