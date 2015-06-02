using System.Collections.Generic;
using JetBrains.Annotations;
using Resto.BackApi.Core.Plugin;

namespace Resto.Framework.Plugin
{
    /// <summary>
    /// Интерфейс, описывающий контролы, которые позволяют расширять себя плагинами
    /// </summary>
    public interface IExtendableControl
    {
        /// <summary>
        /// Метод производящий инъектирование плагинов в контрол
        /// </summary>
        /// <param name="plugins">
        /// Плагины для расширения
        /// </param>
        void UsePlugins([NotNull]IEnumerable<IPlugin> plugins);

        /// <summary>
        /// Метод, отвечающий на вопрос "поддерживает ли контрол заданный плагин"
        /// </summary>
        /// <param name="plugin">Плагин для расширения контрола</param>
        bool IsPluginSupported([NotNull] IPlugin plugin);
    }
}