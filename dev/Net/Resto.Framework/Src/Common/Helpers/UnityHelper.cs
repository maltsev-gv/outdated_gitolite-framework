using System;
using System.Configuration;
using Microsoft.Practices.Unity;
using Microsoft.Practices.Unity.Configuration;

namespace Resto.Framework.Common
{
    public static class UnityHelper
    {
        private static IUnityContainer factoryContainer;
        
        private static readonly object SyncRoot = new object();

        public static IUnityContainer GetFactoryContainer()
        {
            lock (SyncRoot)
            {
                if (factoryContainer == null)
                {
                    var section = (UnityConfigurationSection)ConfigurationManager.GetSection("unity");
                    if (section == null)
                    {
                        throw new InvalidOperationException("No unity section defined");
                    }

                    var factoryContainerSection = section.Containers["factoryContainer"];
                    if (factoryContainerSection == null)
                    {
                        throw new InvalidOperationException("factoryContainer not configured");
                    }

                    factoryContainer = new UnityContainer();
                    factoryContainerSection.Configure(factoryContainer);
                }
                return factoryContainer;
            }
        }

        private static IUnityContainer defaultContainer;
        public static IUnityContainer GetDefaultContainer()
        {
            lock (SyncRoot)
            {
                if (defaultContainer == null)
                {
                    var section = (UnityConfigurationSection)ConfigurationManager.GetSection("unity");
                    if (section == null)
                    {
                        throw new InvalidOperationException("No unity section defined");
                    }

                    var defaultContainerSection = section.Containers["defaultContainer"];
                    if (defaultContainerSection == null)
                    {
                        throw new InvalidOperationException("defaultContainer not configured");
                    }

                    defaultContainer = new UnityContainer();
                    defaultContainerSection.Configure(defaultContainer);
                }
            }
            return defaultContainer;
        }

    }
}
