using System;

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
        #region Data Members

        private bool disposed = false;

        #endregion

        #region Constructors

        /// <summary>
        /// Конструктор среды выполнения с настройками по умолчанию.
        /// <seealso cref="Dbi.Init"/>
        /// </summary>
        public DbiEnvironment()
        {
            Dbi.CheckError(Dbi.Init(null));
        }

        /// <summary>
        /// Конструктор среды выполнения.
        /// <seealso cref="Dbi.Init"/>
        /// </summary>
        /// <param name="pEnv">Настройки среды выполнения.</param>
        public DbiEnvironment(Dbi.Env pEnv)
        {
            Dbi.CheckError(Dbi.Init(pEnv));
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
                    disposed = true;
                }
            }
        }

        #endregion
    }
}