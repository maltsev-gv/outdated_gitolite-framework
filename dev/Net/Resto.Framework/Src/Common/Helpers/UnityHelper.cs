using System;
using System.Configuration;
using System.IO;
using Microsoft.Practices.Unity;
using Microsoft.Practices.Unity.Configuration;

namespace Resto.Framework.Common
{
    public static class UnityHelper
    {
        private static IUnityContainer factoryContainer;

        private static readonly object SyncRoot = new object();
        private static string configurationFilePath;

        public static IUnityContainer GetFactoryContainer()
        {
            if (factoryContainer != null)
                return factoryContainer;
            lock (SyncRoot)
            {
                if (factoryContainer == null)
                {
                    var section = GetUnityConfigurationSection();
                    if (section == null)
                        throw new InvalidOperationException("No unity section defined");

                    var factoryContainerSection = section.Containers["factoryContainer"];
                    if (factoryContainerSection == null)
                        throw new InvalidOperationException("factoryContainer not configured");

                    var newFactoryContainer = new UnityContainer();
                    factoryContainerSection.Configure(newFactoryContainer);

                    factoryContainer = newFactoryContainer;
                }
                return factoryContainer;
            }
        }

        private static IUnityContainer defaultContainer;
        public static IUnityContainer GetDefaultContainer()
        {
            if (defaultContainer != null)
                return defaultContainer;

            lock (SyncRoot)
            {
                if (defaultContainer == null)
                {
                    var section = GetUnityConfigurationSection();
                    if (section == null)
                        throw new InvalidOperationException("No unity section defined");

                    var defaultContainerSection = section.Containers["defaultContainer"];
                    if (defaultContainerSection == null)
                        throw new InvalidOperationException("defaultContainer not configured");

                    var newDefaultContainer = new UnityContainer();
                    defaultContainerSection.Configure(newDefaultContainer);

                    defaultContainer = newDefaultContainer;
                }
            }
            return defaultContainer;
        }

        public static void SetConfigurationFile(string path)
        {
            lock (SyncRoot)
            {
                configurationFilePath = path;
            }
        }

        private static UnityConfigurationSection GetUnityConfigurationSection()
        {
            if (!string.IsNullOrEmpty(configurationFilePath))
            {
                if (!File.Exists(configurationFilePath))
                    throw new FileNotFoundException("Configuration file not found", configurationFilePath);

                var configurationFileMap = new ExeConfigurationFileMap { ExeConfigFilename = configurationFilePath };
                Configuration conf = ConfigurationManager.OpenMappedExeConfiguration(configurationFileMap, ConfigurationUserLevel.None);

                return (UnityConfigurationSection)conf.Sections["unity"];
            }

            return (UnityConfigurationSection)ConfigurationManager.GetSection("unity");
        }
    }
}
