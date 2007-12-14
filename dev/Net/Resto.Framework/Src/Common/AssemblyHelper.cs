using System;
using System.Reflection;

namespace Resto.Framework.Common
{
    public static class AssemblyHelper
    {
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
                return ((AssemblyFileVersionAttribute)attr[0]).Version;
            else
                return String.Empty;
        }

    }
}