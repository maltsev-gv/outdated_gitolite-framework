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
            if (isInprocServer)
                filter = String.Format("CLSID\\{0}\\InprocServer32", clsid);
            else
                filter = String.Format("CLSID\\{0}\\LocalServer32", clsid);

            // проверяем наличие на диске
            string dllPath;
            using (key = Registry.ClassesRoot.OpenSubKey(filter, false))
            {
                if (key == null)
                    return false;
                dllPath = key.GetValue(String.Empty).ToString().Split('/')[0];
            }
            return File.Exists(dllPath);
        }

    }
}