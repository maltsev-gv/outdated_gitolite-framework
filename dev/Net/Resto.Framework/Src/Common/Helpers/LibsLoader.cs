using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using log4net;

namespace Resto.Framework.Common.Helpers
{
    public static class LibsLoader
    {
        #region Consts

        private const string AssemblySearchMark = "*.dll";

        #endregion

        #region Fields

        private static readonly ILog Log = LogFactory.Instance.GetLogger(typeof(LibsLoader));

        #endregion

        /// <summary>
        /// Загрузить библиотеки (с плагинами или адаптерами)
        /// </summary>
        /// <typeparam name="T">Тип загружаемых объектов</typeparam>
        /// <param name="objList">(in/out) Список загружаемых объектов</param>
        /// <param name="path">Директория с библиотеками</param>
        public static void LoadLibs<T>(ICollection<T> objList, string path)
        {
            Contract.Requires(objList != null);
            Contract.Requires(path != null);

            try
            {
                foreach (var pluginFile in Directory.GetFiles(path, AssemblySearchMark))
                {
                    try
                    {
                        var assembly = Assembly.LoadFrom(pluginFile);
                        if (assembly != null)
                        {
                            Log.InfoFormat("Assembly full name: {0}", assembly.FullName);
                            var interfaceFullName = typeof(T).FullName;
                            foreach (var type in assembly.GetExportedTypes())
                            {
                                try
                                {
                                    if (type.BaseType == typeof(T) || type.GetInterface(interfaceFullName) != null)
                                    {
                                        objList.Add((T)Activator.CreateInstance(type));
                                    }
                                }
                                catch (Exception e)
                                {
                                    Log.Error(e.Message);
                                }
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        Log.Error(e.Message);
                    }
                }
            }
            catch (Exception e)
            {
                Log.Warn(e.Message); // ошибки чтения директории
            }
        }
    }
}
