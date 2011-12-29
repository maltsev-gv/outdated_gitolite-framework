using System;
using System.IO;
using Microsoft.Win32;

namespace Resto.Framework.UI.Common
{
    public static class RegistryHelper
    {
        /// <summary>
        /// Проверка наличия в системе COM-объекта c заданным ProgID
        /// </summary>
        /// <param name="progID">ProgID объекта</param>
        /// <param name="isInprocServer">Является ли объект Inproc-сервером</param>
        /// <returns>результат проверки</returns>
        public static bool CheckLibByProgID(string progID, bool isInprocServer)
        {
            // проверяем правильность регистрации в реестре
            string filter = String.Format("{0}\\Clsid", progID);
            RegistryKey key;
            string clsid;
            using (key = Registry.ClassesRoot.OpenSubKey(filter, false))
            {
                if (key == null)
                    return false;
                clsid = key.GetValue(String.Empty).ToString();
            }
            filter = isInprocServer 
                ? String.Format("CLSID\\{0}\\InprocServer32", clsid) 
                : String.Format("CLSID\\{0}\\LocalServer32", clsid);

            // проверяем наличие на диске
            string dllPath;
            using (key = Registry.ClassesRoot.OpenSubKey(filter, false))
            {
                if (key == null)
                    return false;
                dllPath = key.GetValue(String.Empty).ToString().Split('/')[0].Trim(new[]{' ', '\"'});
            }
            return File.Exists(dllPath);
        }

        /// <summary>
        /// Проверка наличия в системе компонента c заданным CLSID
        /// </summary>
        /// <param name="sCLSID">CLSID компонента</param>
        /// <param name="isInprocServer">Является ли объект Inproc-сервером</param>
        /// <returns>результат проверки</returns>
        public static bool CheckLibByCLSID(string sCLSID, bool isInprocServer)
        {
            // проверяем правильность регистрации в реестре
            string filter = isInprocServer
                ? String.Format("CLSID\\{0}\\InprocServer32", sCLSID)
                : String.Format("CLSID\\{0}\\LocalServer32", sCLSID);
            
            string dllPath;
            using (RegistryKey key = Registry.ClassesRoot.OpenSubKey(filter, false))
            {
                if (key == null)
                    return false;
                dllPath = key.GetValue(String.Empty).ToString().Split('/')[0].Trim(new[] { ' ', '\"' });
            }
            // проверяем наличие на диске
            return File.Exists(dllPath);
        }
    }
}