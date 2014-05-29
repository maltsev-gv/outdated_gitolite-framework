using System;
using JetBrains.Annotations;
using log4net;

namespace Resto.Framework.Common
{
    public static class ILoggingFactoryExtensions
    {
        [NotNull]
        public static ILog GetLogger<T>([NotNull] this ILoggingFactory factory)
        {
            if (factory == null)
                throw new ArgumentNullException("factory");

            return factory.GetLogger(typeof(T));
        }
    }
}
