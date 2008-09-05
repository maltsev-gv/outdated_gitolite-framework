using System;

namespace Resto.Framework.Plugin
{
    /// <summary>
    /// Интерфейс плагина. В конкретной системе используется при помощи адаптера, реализующего
    /// интерфейс <see cref="IPluginAdapter"/>.
    /// </summary>
    public interface IPlugin
    {
        //bool IsSupportedAdapter(IPluginAdapter adapter);

        /// <summary>
        /// Установка адаптера для плагина
        /// </summary>
        /// <param name="adapter">Адаптер</param>
        void SetAdapter(IPluginAdapter adapter);
    }
}
