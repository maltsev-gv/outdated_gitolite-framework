using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Resto.Framework.Common;
using log4net;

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
        private static PluginManager instance;
        private readonly List<IPlugin> plugins = new List<IPlugin>();
        private readonly List<IPluginAdapter> adapters = new List<IPluginAdapter>();
        private static readonly ILog LOG = LogFactory.Instance.GetLogger(typeof(PluginManager));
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
        public static void LoadLibs<T>(ICollection<T> objList, string path)
        {
            LoadLibs(objList, path, false);
        }

        /// <summary>
        /// Загрузить библиотеки (с плагинами или адаптерами)
        /// </summary>
        /// <typeparam name="T">Тип загружаемых объектов</typeparam>
        /// <param name="objList">(in/out) Список загружаемых объектов</param>
        /// <param name="multyPluginLibs">Может ли в библиотеки быть несколько плагинов</param>
        /// <param name="path">Директория с библиотеками</param>
        public static void LoadLibs<T>(ICollection<T> objList, string path, bool multyPluginLibs)
        {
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
                                if (type.BaseType == typeof(T))
                                {
                                    objList.Add((T)Activator.CreateInstance(type));
                                    if (!multyPluginLibs)
                                        break;
                                }
                                else if (type.GetInterface(interfaceFullName) != null)
                                {
                                    objList.Add((T)Activator.CreateInstance(type));
                                    if (!multyPluginLibs)
                                        break;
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
        public IList<IPlugin> LoadPlugins(string path)
        {
            LoadLibs(plugins, path);
            return plugins;
        }

        /// <summary>
        /// Загрузить адаптеры к плагинам
        /// </summary>
        /// <param name="path">Директория с адаптерами к плагинам</param>
        /// <returns>Список загруженных адаптеров</returns>
        public IList<IPluginAdapter> LoadPluginAdapters(string path)
        {
            LoadLibs(adapters, path);
            return adapters;
        }

        /// <summary>
        /// Активировать загруженные плагины, подобрав пары совместимых плагинов и адаптеров
        /// </summary>
        public void Activate()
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

        public static PluginManager INSTANCE
        {
            get
            {
                if (instance == null)
                {
                    instance = new PluginManager();
                }
                return instance;
            }
        }

        public bool IsPluginLoaded(string name)
        {
            foreach (var plugin in plugins)
            {
                if (plugin.GetType().FullName == name)
                    return true;
            }
            return false;
        }
        #endregion
    }
}
