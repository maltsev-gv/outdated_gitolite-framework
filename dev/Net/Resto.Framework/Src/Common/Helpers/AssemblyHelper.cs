using System;
using System.IO;
using System.Linq;
using System.Reflection;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static class AssemblyHelper
    {
        #region Shared Members

        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(AssemblyHelper));

        #endregion Shared Members

        #region Methods


        /// <summary>
        /// Получить пользовательский атрибут для сборки
        /// </summary>
        /// <typeparam name="T">Тип атрибута</typeparam>
        /// <param name="assembly">Сборка</param>
        /// <returns>Атрибут</returns>
        [CanBeNull]
        public static T GetAssemblyCustomAttribute<T>(Assembly assembly) where T : Attribute
        {
            if (assembly == null)
            {
                throw new ArgumentNullException("assembly");
            }
            return assembly.GetCustomAttributes(typeof(T), false).Cast<T>().FirstOrDefault();
        }

        /// <summary>
        /// Получить версию сборки
        /// </summary>
        /// <param name="assembly">Сборка</param>
        /// <returns>Версия</returns>
        public static string GetAssemblyVersion(Assembly assembly)
        {
            if (assembly == null)
                return string.Empty;

            AssemblyFileVersionAttribute attr = GetAssemblyCustomAttribute<AssemblyFileVersionAttribute>(assembly);

            return attr == null ? string.Empty : attr.Version;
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
        /// Создать экземпляр типа из заданой сборки
        /// </summary>
        /// <typeparam name="T">Тип объекта</typeparam>
        /// <param name="assemblyNameOrPath">Имя сборки (в этом случае будет браться из одного каталога с исполняемым модулем) 
        /// или полный путь к ней</param>
        /// <param name="typeName">Имя типа</param>
        /// <param name="separateDomain">true - сборка будет загружена в отдельный домен / false - в текущий</param>
        /// <param name="domain">AppDomain, куда загружена сборка</param>
        /// <param name="args">Аргументы, которые будут переданы в конструктор <see cref="typeName"/>.</param>
        /// <returns>Типизированный экземпляр объекта</returns>
        public static T GetInstanceFrom<T>(string assemblyNameOrPath, string typeName, bool separateDomain,
            out AppDomain domain, params object[] args)
        {
            // получаем путь к сборке
            var assemblyPath = assemblyNameOrPath;
            if (!File.Exists(assemblyNameOrPath))
            {
                assemblyPath = AppDomain.CurrentDomain.BaseDirectory + assemblyNameOrPath;
            }
            // если сборки нет - генерируем исключение
            if (!File.Exists(assemblyPath))
            {
                throw new RestoException(String.Format("Assembly not found: '{0}'", assemblyPath));
            }

            logWrapper.Log.DebugFormat("Try to load assembly {0} and create instance of {1}",
                assemblyPath, typeName);

            domain = separateDomain
                // создаем домен приложения и загружаем в него сборку                
                ? AppDomain.CreateDomain(assemblyPath, null, new AppDomainSetup { ApplicationBase = AppDomain.CurrentDomain.BaseDirectory })
                : AppDomain.CurrentDomain;

            // получаем экземпляр объекта
            const BindingFlags constructorDefault = BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance;
            var instance = domain.CreateInstanceFromAndUnwrap(assemblyPath, typeName, false, constructorDefault, null, args, null, null, null);

            if (instance == null)
            {
                throw new RestoException(String.Format("Can not create instance of type '{0}' from assembly '{1}'",
                    typeName, assemblyPath));
            }

            return (T)instance;
        }

        #endregion Methods
    }
}