using System;
using System.IO;
using System.Reflection;

namespace Resto.Framework.Common
{
    public static class AssemblyHelper
    {
        #region Shared Members

        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(AssemblyHelper));

        #endregion Shared Members

        #region Methods

        /// <summary>
        /// Получить версию сборки
        /// </summary>
        /// <param name="assembly">Сборка</param>
        /// <returns>Версия</returns>
        public static string GetAssemblyVersion(Assembly assembly)
        {
            if (assembly == null)
                return String.Empty;

            object[] attr = assembly.GetCustomAttributes(typeof(AssemblyFileVersionAttribute), false);
            if (attr.Length > 0)
            {
                return ((AssemblyFileVersionAttribute)attr[0]).Version;
            }
            else
            {
                return String.Empty;
            }
        }

        /// <summary>
        /// Создать в текущем AppDomain экземпляр типа из заданой сборки 
        /// (должна раполагаться в одном каталоге с приложением)
        /// </summary>
        /// <typeparam name="T">Тип объекта</typeparam>
        /// <param name="assemblyName">Имя сборки</param>
        /// <param name="typeName">Имя типа</param>
        /// <returns>Типизированный экземпляр объекта</returns>
        public static T GetInstanceFrom<T>(string assemblyName, string typeName)
        {
            AppDomain domain;
            return GetInstanceFrom<T>(assemblyName, typeName, false, out domain);   
        }

        /// <summary>
        /// Создать экземпляр типа из заданой сборки (должна раполагаться в одном каталоге с приложением)
        /// </summary>
        /// <typeparam name="T">Тип объекта</typeparam>
        /// <param name="assemblyName">Имя сборки</param>
        /// <param name="typeName">Имя типа</param>
        /// <param name="separateDomain">true - сборка будет загружена в отдельный домен / false - в текущий</param>
        /// <param name="domain">AppDomain, куда загружена сборка</param>
        /// <returns>Типизированный экземпляр объекта</returns>
        public static T GetInstanceFrom<T>(string assemblyName, string typeName, bool separateDomain, out AppDomain domain)
        {
            // получаем полное имя файла сборки
            assemblyName = AppDomain.CurrentDomain.BaseDirectory + assemblyName;
            // если сборки нет - генерируем исключение
            if (!File.Exists(assemblyName))
            {
                throw new RestoException(
                    String.Format("Assembly not found: '{0}'",
                    assemblyName));
            }

            logWrapper.Log.DebugFormat(
                "Try to load assembly {0} and create instance of {1}",
                assemblyName,
                typeName);

            if (separateDomain)
            {
                // создаем домен приложения и загружаем в него сборку
                AppDomainSetup setup = new AppDomainSetup();
                setup.ApplicationBase = AppDomain.CurrentDomain.BaseDirectory;

                domain = AppDomain.CreateDomain(assemblyName, null, setup);
            }
            else
            {
                domain = AppDomain.CurrentDomain;
            }

            // получаем инстанс объкт
            object instance = domain.CreateInstanceFromAndUnwrap(
                assemblyName,
                typeName);

            if (instance == null)
            {
                throw new RestoException(
                    String.Format("Can not create instance of type '{0}' from assembly '{1}'",
                    typeName,
                    assemblyName));
            }

            return (T)instance;
        }

        #endregion Methods
    }
}