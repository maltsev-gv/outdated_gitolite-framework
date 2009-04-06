using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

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
            public static extern bool FreeLibrary(HandleRef hModule);
        }

        #region Data Members

        private bool disposed = true;
        private IntPtr handle = IntPtr.Zero;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="Resto.Framework.Common.DataAccess.BDE.DbiEnvironment"/> with the directory where BDE dlls are located.
        /// <seealso cref="Dbi.Init"/>
        /// </summary>
        public DbiEnvironment(string dllPath)
        {
            string fileName = "idapi32.dll";

            if (!String.IsNullOrEmpty(dllPath))
            {
                fileName = Path.Combine(dllPath, fileName);
            }

            this.handle = SafeNativeMethods.LoadLibrary(fileName);

            if (this.handle == IntPtr.Zero)
            {
                throw new Win32Exception("Библиотеки BDE не найдены. Попробуйте переустановить приложение.");
            }

            Dbi.CheckError("Ошибка инициализации драйвера Paradox.\nВозможно запущенны другие приложения использующие этот драйвер (например UCS StoreHouse, ImportRK).\nЗакройте эти приложения и повторите попытку.\n\nКод ошибки: ", Dbi.Init(null));

            this.disposed = false;
        }

        /// <summary>
        /// Конструктор среды выполнения с настройками по умолчанию.
        /// <seealso cref="Dbi.Init"/>
        /// </summary>
        public DbiEnvironment()
        {
            Dbi.CheckError(Dbi.Init(null));
            this.disposed = false;
        }

        /// <summary>
        /// Конструктор среды выполнения.
        /// <seealso cref="Dbi.Init"/>
        /// </summary>
        /// <param name="pEnv">Настройки среды выполнения.</param>
        public DbiEnvironment(Dbi.Env pEnv)
        {
            Dbi.CheckError(Dbi.Init(pEnv));
            this.disposed = false;
        }

        #endregion

        #region Destructor

        ~DbiEnvironment()
        {
            Dispose();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Добавить пароль в текущую сессию.
        /// <seealso cref="Dbi.AddPassword"/>
        /// </summary>
        /// <param name="pszPassword">Пароль.</param>
        public void AddPassword(string pszPassword)
        {
            Dbi.CheckError(Dbi.AddPassword(pszPassword));
        }

        #endregion

        #region IDisposable Members

        /// <summary>
        /// Очистка unmanaged ресурсов.
        /// <seealso cref="Dbi.Exit"/>
        /// </summary>
        public void Dispose()
        {
            lock (this)
            {
                if (!disposed)
                {
                    Dbi.Exit();

                    //
                    // Dirty Hack - calling FreeLibrary in loop to ensure library actually unloaded
                    //

                    HandleRef handle = new HandleRef(null, this.handle);

                    bool ret;

                    do
                    {
                        ret = SafeNativeMethods.FreeLibrary(handle);
                    }
                    while (ret);

                    disposed = true;
                }
            }
        }

        #endregion
    }
}