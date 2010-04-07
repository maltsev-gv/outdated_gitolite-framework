using System;

namespace Resto.Framework.Plugin
{
    /// <summary>
    /// Интерфейс адаптера к плагину, реализуещему интерфейс <see cref="IPlugin"/>. Используется
    /// для адаптации плагина к конкретной системе.
    /// </summary>
    [Obsolete]
    public interface IPluginAdapter
    {
        /// <summary>
        /// Проверка, поддерживает ли адаптер плагин
        /// </summary>
        /// <param name="plugin">Проверяемый плагин</param>
        bool IsSupportedPlugin(IPlugin plugin);
        
        /// <summary>
        /// Активация плагина
        /// </summary>
        /// <param name="plugin">Активируемый плагин</param>
        void Activate(IPlugin plugin);
        
        /// <summary>
        /// Дезактивация плагина
        /// </summary>
        void Deactivate();
    }
}
