using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.IO;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;
using log4net;

using Resto.Framework.Common;
using Resto.Framework.Properties;

namespace Resto.Framework.Plugin
{
    /// <summary>
    /// Класс для управления плагинами и адаптерами к ним. Поддерживает загрузку, активацию и дезактивацию.
    /// </summary>
    public class PluginManager
    {
        #region Consts

        private const string ASSEMBLY_SEARCH_MASK = "*.dll";

        #endregion

        #region Fields
        private readonly List<IPlugin> plugins = new List<IPlugin>();
        private readonly List<IPluginAdapter> adapters = new List<IPluginAdapter>();
        private static readonly ILog LOG = LogFactory.Instance.GetLogger(typeof(PluginManager));
        #endregion

        #region Singleton

        private PluginManager()
        {
        }

        public static PluginManager CreateForPath(string path)
        {
            PluginManager manager = new PluginManager();
            manager.LoadAndActivatePlugins(path);
            instance = manager;
            return manager;
        }

        private static PluginManager instance;
        public static PluginManager Instance
        {
            get
            {
                Contract.Ensures(Contract.Result<PluginManager>() != null);

                if (instance == null)
                {
                    throw new RestoException("PluginManager was not instantiated yet.");
                }
                return instance;
            }
        }
        #endregion

        #region Properties

        /// <summary>
        /// Список загруженных плагинов
        /// </summary>
        public IList<IPlugin> Plugins { get { return plugins; } }

        /// <summary>
        /// Список загруженных адаптеров
        /// </summary>
        public IList<IPluginAdapter> Adapters { get { return adapters; } }

        #endregion

        #region Methods

        /// <summary>
        /// Загрузить библиотеки (с плагинами или адаптерами)
        /// </summary>
        /// <typeparam name="T">Тип загружаемых объектов</typeparam>
        /// <param name="objList">(in/out) Список загружаемых объектов</param>
        /// <param name="path">Директория с библиотеками</param>
        public static void LoadLibs<T>(ICollection<T> objList, string path)
        {
            Contract.Requires(objList != null);
            Contract.Requires(path != null);

            try
            {
                foreach (var pluginFile in Directory.GetFiles(path, ASSEMBLY_SEARCH_MASK))
                {
                    try
                    {
                        Assembly assembly = Assembly.LoadFrom(pluginFile);
                        if (assembly != null)
                        {
                            LOG.InfoFormat("Assembly full name: {0}", assembly.FullName);
                            string interfaceFullName = typeof(T).FullName;
                            foreach (Type type in assembly.GetExportedTypes())
                            {
                                try
                                {
                                    if (type.BaseType == typeof(T) || type.GetInterface(interfaceFullName) != null)
                                    {
                                        objList.Add((T)Activator.CreateInstance(type));
                                    }
                                }
                                catch (Exception e)
                                {
                                    LOG.Error(e.Message);
                                }
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        LOG.Error(e.Message);
                    }
                }
            }
            catch (Exception e)
            {
                LOG.Warn(e.Message); // ошибки чтения директории
            }
        }

        /// <summary>
        /// Загрузить плагины
        /// </summary>
        /// <param name="path">Директория с плагинами</param>
        /// <returns>Список загруженных плагинов</returns>
        private IList<IPlugin> LoadPlugins(string path)
        {
            LoadLibs(plugins, path);
            return plugins;
        }

        /// <summary>
        /// Загрузить адаптеры к плагинам
        /// </summary>
        /// <param name="path">Директория с адаптерами к плагинам</param>
        /// <returns>Список загруженных адаптеров</returns>
        private IList<IPluginAdapter> LoadPluginAdapters(string path)
        {
            LoadLibs(adapters, path);
            return adapters;
        }

        /// <summary>
        /// Активировать загруженные плагины, подобрав пары совместимых плагинов и адаптеров
        /// </summary>
        private void Activate()
        {
            foreach (IPluginAdapter adapter in adapters)
            {
                foreach (IPlugin plugin in plugins)
                {
                    if (adapter.IsSupportedPlugin(plugin))
                    {
                        plugin.SetAdapter(adapter);
                        adapter.Activate(plugin);
                        break;
                    }
                }
            }
            foreach (IPlugin plugin in plugins)
            {
                IActivatablePlugin activatablePlugin = plugin as IActivatablePlugin;
                if (activatablePlugin != null)
                {
                    try
                    {
                        activatablePlugin.Activate();
                    }
                    catch (Exception exception)
                    {
                        LOG.Error(string.Format("Error activate plugin {0}", activatablePlugin.GetType().FullName), exception);
                    }
                }
            }
        }

        /// <summary>
        /// Загружает плагины и их адаптеры по указанному пути, а затем активирует их.
        /// </summary>
        private void LoadAndActivatePlugins(string pluginsPath)
        {
            LoadPlugins(pluginsPath);
            LoadPluginAdapters(Path.Combine(pluginsPath, Settings.Default.PluginAdaptersRelativeDirectory));
            Activate();
        }

        /// <summary>
        /// Дезактивировать загруженные плагины
        /// </summary>
        public void Deactivate()
        {
            foreach (IPluginAdapter adapter in adapters)
            {
                adapter.Deactivate();
            }
        }

        /// <summary>
        /// Проверят загрузку плагина.
        /// </summary>
        /// <param name="name">Полное имя типа плагина.</param>
        /// <returns><c>true</c> - загружен, <c>false</c> - не загружен.</returns>
        public bool IsPluginLoaded(string name)
        {
            return plugins.Any(plugin => plugin.GetType().FullName == name);
        }

        #endregion

        #region Plugin Injection
        /// <summary>
        /// Инжектировать в объект поддерживаемые плагины.
        /// </summary>
        /// <param name="pluginContainer">Расширяемый объект.</param>
        public void InjectSupportedPlugins([NotNull]IExtendableControl pluginContainer)
        {
            Contract.Requires(pluginContainer != null);

            pluginContainer.UsePlugins(GetSupportedPlugins(pluginContainer));
        }

        /// <summary>
        /// Получить набор плагинов, поддерживаемых контейнером.
        /// </summary>
        /// <param name="pluginContainer">Контейнер плагинов.</param>
        /// <returns>Набор поддерживаемых плагинов.</returns>
        [NotNull]
        private IEnumerable<IPlugin> GetSupportedPlugins([NotNull]IExtendableControl pluginContainer)
        {
            return plugins.Where(pluginContainer.IsPluginSupported);
        }
        #endregion
    }
}
