using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Resto.Framework.Properties;
using log4net;

namespace Resto.Framework.Common.DataAccess.BDE
{
    /// <summary>
    /// Среда выполнения BDE.
    /// <para>
    /// Этот объект должен быть создан для выполнения всех остальных операций BDE.
    /// </para>
    /// </summary>
    /// <exception cref="DbiException">
    /// Если произошла ошибка при вызове функций BDE.
    /// </exception>
    /// <exception cref="DllNotFoundException">
    /// Если библиотека BDE не установлена или в систме не указан
    /// путь до <c>isapi32.dll</c>.
    /// </exception>
    public class DbiEnvironment : IDisposable
    {
        private static class SafeNativeMethods
        {
            [DllImport("kernel32.dll", EntryPoint="SetDllDirectory", CharSet=CharSet.Auto, SetLastError=true)]
            public static extern bool SetDllDirectory(string path);

            [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
            public static extern IntPtr LoadLibrary(string libFilename);

            [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
            public static extern IntPtr LoadLibraryEx(string libFilename, IntPtr handle, int flag);

            [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
            public static extern bool FreeLibrary(HandleRef hModule);

            [DllImport("kernel32.dll")]
            public static extern int FormatMessage(int dwFlags, int lpSource, int dwMessageId, int dwLanguageId, ref String lpBuffer, int nSize, int Arguments);
        }

        #region Data Members

        private static readonly ILog log = LogFactory.Instance.GetLogger(typeof(DbiEnvironment));

        private bool disposed = true;
        private IntPtr handle = IntPtr.Zero;        
        private readonly string dllPath;

        private readonly object lockObject = new object();

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="Resto.Framework.Common.DataAccess.BDE.DbiEnvironment"/> with the directory where BDE dlls are located.
        /// <seealso cref="Dbi.Init"/>
        /// </summary>
        public DbiEnvironment(string dllPath)
        {
            this.dllPath = dllPath;
        }

        /// <summary>
        /// Конструктор среды выполнения с настройками по умолчанию.
        /// <seealso cref="Dbi.Init"/>
        /// </summary>
        public DbiEnvironment()
        {
            Dbi.CheckError(Dbi.Init(null));
            disposed = false;
        }

        /// <summary>
        /// Конструктор среды выполнения.
        /// <seealso cref="Dbi.Init"/>
        /// </summary>
        /// <param name="pEnv">Настройки среды выполнения.</param>
        public DbiEnvironment(Dbi.Env pEnv)
        {
            Dbi.CheckError(Dbi.Init(pEnv));
            disposed = false;
        }

        #endregion

        #region Destructor

        ~DbiEnvironment()
        {
            Dispose(false);
        }

        #endregion

        #region Methods

        [HandleProcessCorruptedStateExceptions]
        public void Init()
        {
            lock (lockObject)
            {
                try
                {
                    disposed = false;

                    var fileName = "idapi32.dll";

                    if (!String.IsNullOrEmpty(dllPath))
                    {
                        fileName = Path.Combine(dllPath, fileName);
                    }

                    SafeNativeMethods.SetDllDirectory(dllPath);

                    handle = SafeNativeMethods.LoadLibrary(fileName);

                    string result = GetErrorMessage(Marshal.GetLastWin32Error());

                    if (handle == IntPtr.Zero)
                    {
                        throw new Win32Exception(string.Format("{0}\n{1}", "Библиотеки BDE не найдены!", result));
                    }

                    Dbi.CheckError("Ошибка инициализациия драйвера. Ошибка: ", Dbi.Init(null));
                }
                catch (Exception ex)
                {
                    int code = Marshal.GetLastWin32Error();
                    string result = GetErrorMessage(code);
                    throw new RestoException(string.Format("{0}. ({1}), {2}.", ex.Message, code, result));
                }
            }
        }

        /// <summary>
        /// Добавить пароль в текущую сессию.
        /// <seealso cref="Dbi.AddPassword"/>
        /// </summary>
        /// <param name="pszPassword">Пароль.</param>
        public void AddPassword(string pszPassword)
        {
            Dbi.CheckError(Dbi.AddPassword(pszPassword));
        }

        private static string GetErrorMessage(int errorCode)
        {
            int FORMAT_MESSAGE_ALLOCATE_BUFFER = 0x00000100;
            int FORMAT_MESSAGE_IGNORE_INSERTS = 0x00000200;
            int FORMAT_MESSAGE_FROM_SYSTEM = 0x00001000;

            int messageSize = 255;
            string lpMsgBuf = "";
            int dwFlags = FORMAT_MESSAGE_ALLOCATE_BUFFER
               | FORMAT_MESSAGE_FROM_SYSTEM | FORMAT_MESSAGE_IGNORE_INSERTS;

            int retVal = SafeNativeMethods.FormatMessage(dwFlags, 0, errorCode, 0, ref lpMsgBuf, messageSize, 0);
            if (0 == retVal)
            {
                return null;
            }
            else
            {
                return lpMsgBuf;
            }
        }
        #endregion

        #region IDisposable Members

        [HandleProcessCorruptedStateExceptions]
        protected virtual void Dispose(bool disposing)
        {
            if (disposed)
            {
                return; // Ресурсы уже освобождены
            }                            

            if (disposing)
            {
                // Освобождаем только управляемые ресурсы
            }

            // Освобождаем неуправляемые ресурсы
            lock (lockObject)
            {
                try
                {
                    Dbi.Exit();
                }
                catch (Exception ex)
                {
                    log.Error("Dbi.Exit failed.", ex);
                }

                if (handle != IntPtr.Zero)
                {
                    //
                    // Dirty Hack - calling FreeLibrary in loop to ensure library actually unloaded
                    //
                    var handleRef = new HandleRef(null, handle);

                    bool ret;
                    const int attemptsMaxCount = 5;
                    int attemptsCount = 0;

                    do
                    {
                        log.Info("Try to FreeLibrary");

                        ret = SafeNativeMethods.FreeLibrary(handleRef);

                        attemptsCount++;
                    }
                    while (!ret && attemptsCount < attemptsMaxCount);

                    if (!ret)
                    {
                        int code = Marshal.GetLastWin32Error();
                        string result = GetErrorMessage(code);
                        log.Info(string.Format("({0}), {1}.", code, result));
                    }
                }
                disposed = true;
            }
            log.Info("DbiEnvironment was disposed.");
        } 

        /// <summary>
        /// Очистка unmanaged ресурсов.
        /// <seealso cref="Dbi.Exit"/>
        /// </summary>
        public void Dispose()
        {
            Dispose(true/*called by user directly*/);
            GC.SuppressFinalize(this);
        }

        #endregion
    }
}