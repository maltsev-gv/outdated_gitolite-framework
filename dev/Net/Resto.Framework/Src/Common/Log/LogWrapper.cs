using System;
using log4net;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Класс-враппер для интерфейса логгера. Предназначен для Lazy-загрузки логгеров, т.е.
    /// реально интерфейс запрашивается только при первом обращении к методу интерфейса ILog.
    /// </summary>
    public sealed class LogWrapper
    {
        private readonly Type loggedType;
        private ILog innerLog;

        public ILog Log
        {
            get
            {
                if (innerLog == null)
                {
                    innerLog = LogFactory.Instance.GetLogger(loggedType);
                }
                return innerLog;
            }
        }

        public Type Type
        {
            get { return loggedType; }
        }


        public LogWrapper(Type type)
        {
            if (type == null)    
                throw new RestoException("Logged type must be defined.");
            
            loggedType = type;
        }
   }
}