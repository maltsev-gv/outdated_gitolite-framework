using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using Microsoft.Practices.Unity;
using Microsoft.Practices.Unity.Configuration;

namespace Resto.Framework.Common
{
    public static class UnityHelper
    {
        private static IUnityContainer factoryContainer;
        public static IUnityContainer GetFactoryContainer()
        {
            if (factoryContainer == null)
            {
                var section = (UnityConfigurationSection) ConfigurationManager.GetSection("unity");
                if (section == null) { throw new InvalidOperationException("No unity section defined"); }

                var factoryContainerSection = section.Containers["factoryContainer"];
                if (factoryContainerSection == null) { throw new InvalidOperationException("factoryContainer not configured"); }

                factoryContainer = new UnityContainer();
                factoryContainerSection.Configure(factoryContainer);
            }
            return factoryContainer;
        }
    }
}
