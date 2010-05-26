using System.Threading;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Класс для определения уникальности экземпляра приложения.
    /// Может определять уникальность как для текущей терминальной сессии, так и для всех запущенных.
    /// </summary>
    public static class SingleInstance
    {
        // Экземпяр мьютекса. Уничтожается системой после закрытия процесса
        private static Mutex mutex;

        /// <summary>
        /// Является ли запускаемая копия приложения первой?
        /// </summary>
        /// <param name="uniqueInstanceName">Уникальное имя (идентификатор) приложения</param>
        /// <param name="findInAllSessions">true - искать во всех терминальных сессиях / false - искать только в текущей терминальной сессии</param>
        /// <returns>true/false</returns>
        public static bool IsFirstInstance(string uniqueInstanceName, bool findInAllSessions)
        {
            // если мьютекс определен - это не первый вызов метода и проверки были пройдены ранее
            if (mutex != null) return true;

            // в зависимости от параметров поиска формируем имя мьютекса для глобальной или локальной области видимости
            // (во всех терминальных сессиях или только в текущей)
            var mutexName = findInAllSessions
                                ? Win32KernelObjectsHelper.EnsureIsGlobalNamespace(uniqueInstanceName)
                                : uniqueInstanceName;
            bool isNew;
            // пытаемся создать мьютекс с полными правами доступа для всех авторизованных пользователей
            mutex = new Mutex(true, mutexName, out isNew, Win32KernelObjectsHelper.CreateFullAccessMutexSecurity());
            if (!isNew)
            {
                // если он не новый - значит уже есть запущенная копия. Закрываем свой хэндл
                mutex.Close();
                mutex = null;
            }
            return isNew;
        }

        /// <summary>
        /// Является ли запускаемая копия приложения первой? Поиск осуществляется во всех терминальных сессиях
        /// </summary>
        /// <param name="uniqueInstanceName">Уникальное имя (идентификатор) приложения</param>
        /// <returns>true/false</returns>
        public static bool IsFirstInstance(string uniqueInstanceName)
        {
            return IsFirstInstance(uniqueInstanceName, true);
        }
    }
}