using System;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static class ServiceProviderExtensions
    {
        /// <summary>
        /// Gets the service object of the specified type.
        /// </summary>
        /// <typeparam name="T">The type of service object to get.</typeparam>
        /// <param name="serviceProvider">Object that provides custom support to other objects.</param>
        /// <returns>A service object of type serviceType. -or- null if there is no service object of type serviceType.</returns>
        [CanBeNull]
        public static T GetService<T>([NotNull] this IServiceProvider serviceProvider)
        {
            if (serviceProvider == null)
                throw new ArgumentNullException("serviceProvider");

            return (T)serviceProvider.GetService(typeof(T));
        }
    }
}
