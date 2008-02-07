using System;
using log4net;
using log4net.Core;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Класс-враппер для интерфейса логгера. Предназначен для Lazy-загрузки логгеров, т.е.
    /// реально интерфейс запрашивается только при первом обращении к методу интерфейса ILog.
    /// </summary>
    public sealed class LogWrapper : ILog
    {
        private readonly Type loggedType;
        private ILog innerLog;

        private ILog InnerLog
        {
            get
            {
                if (innerLog == null)
                {
                    innerLog = LogFactory.GetLogger(loggedType);
                }
                return innerLog;
            }
        }

        public LogWrapper(Type type)
        {
            if (type == null)    
                throw new RestoException("Logged type must be defined.");
            
            loggedType = type;
        }

        #region ILog Members

        public void Debug(object message)
        {
            InnerLog.Debug(message);
        }

        public void Debug(object message, Exception exception)
        {
            InnerLog.Debug(message, exception);
        }

        public void DebugFormat(string format, params object[] args)
        {
            InnerLog.DebugFormat(format, args);
        }

        public void DebugFormat(IFormatProvider provider, string format, params object[] args)
        {
            InnerLog.DebugFormat(provider, format, args);
        }

        public void Info(object message)
        {
            InnerLog.Info(message);
        }

        public void Info(object message, Exception exception)
        {
            InnerLog.Info(message, exception);
        }

        public void InfoFormat(string format, params object[] args)
        {
            InnerLog.InfoFormat(format, args);
        }

        public void InfoFormat(IFormatProvider provider, string format, params object[] args)
        {
            InnerLog.InfoFormat(provider, format, args);
        }

        public void Warn(object message)
        {
            InnerLog.Warn(message);
        }

        public void Warn(object message, Exception exception)
        {
            InnerLog.Warn(message, exception);
        }

        public void WarnFormat(string format, params object[] args)
        {
            InnerLog.WarnFormat(format, args);
        }

        public void WarnFormat(IFormatProvider provider, string format, params object[] args)
        {
            InnerLog.WarnFormat(provider, format, args);
        }

        public void Error(object message)
        {
            InnerLog.Error(message);
        }

        public void Error(object message, Exception exception)
        {
            InnerLog.Error(message, exception);
        }

        public void ErrorFormat(string format, params object[] args)
        {
            InnerLog.ErrorFormat(format, args);
        }

        public void ErrorFormat(IFormatProvider provider, string format, params object[] args)
        {
            InnerLog.ErrorFormat(provider, format, args);
        }

        public void Fatal(object message)
        {
            InnerLog.Fatal(message);
        }

        public void Fatal(object message, Exception exception)
        {
            InnerLog.Fatal(message, exception);
        }

        public void FatalFormat(string format, params object[] args)
        {
            InnerLog.FatalFormat(format, args);
        }

        public void FatalFormat(IFormatProvider provider, string format, params object[] args)
        {
            InnerLog.FatalFormat(provider, format, args);
        }

        public bool IsDebugEnabled
        {
            get { return InnerLog.IsDebugEnabled; }
        }

        public bool IsInfoEnabled
        {
            get { return InnerLog.IsInfoEnabled; }
        }

        public bool IsWarnEnabled
        {
            get { return InnerLog.IsWarnEnabled; }
        }

        public bool IsErrorEnabled
        {
            get { return InnerLog.IsErrorEnabled; }
        }

        public bool IsFatalEnabled
        {
            get { return InnerLog.IsFatalEnabled; }
        }

        #endregion

        #region ILoggerWrapper Members

        public ILogger Logger
        {
            get { return InnerLog.Logger; }
        }

        #endregion
    }
}