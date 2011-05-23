using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using log4net;
using Microsoft.Win32;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Хэлпер, для работы с профилями пользователей
    /// </summary>
    [ComVisible(false)]
    public static partial class UserProfilesHelper
    {
        #region

        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(UserProfilesHelper));
        private static ILog LOG
        {
            get { return logWrapper.Log; }
        }


        #endregion

        #region Consts

        // путь к профилям пользователей, зарегистрированных на компьютере (от HKLM)
        private const string ALL_PROFILES_PATH = @"Software\Microsoft\Windows NT\CurrentVersion\ProfileList";

        // название ключа с путем в папка профиля пользователя
        private const string PROFILE_IMAGE_KEY = "ProfileImagePath";

        #endregion

        #region Methods

        /// <summary>
        /// Получить SIDы и пути к локальным профилям пользователей, зарегистрированных на компьютере
        /// </summary>
        /// <returns>Коллекция SID, Путь к профилю пользователя</returns>
        public static Dictionary<string, string> GetAllSidsWithLocalProfile()
        {
            LOG.Debug("Start getting all sids with local profiles..");
            Dictionary<string, string> result = new Dictionary<string, string>();
            using (RegistryKey profilesKey = Registry.LocalMachine.OpenSubKey(ALL_PROFILES_PATH, false))
            {
                if (profilesKey != null)
                {
                    string[] profileNames = profilesKey.GetSubKeyNames();
                    foreach (string profileName in profileNames)
                    {
                        using (RegistryKey profileKey = profilesKey.OpenSubKey(profileName, false))
                        {
                            if (profileKey != null)
                            {
                                string val = (string)profileKey.GetValue(PROFILE_IMAGE_KEY, String.Empty);
                                if (!String.IsNullOrEmpty(val) && (Directory.Exists(val)))
                                {
                                    LOG.DebugFormat("Adding {0} : {1}", profileName, val);
                                    result.Add(profileName, val);
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
       
        /// <summary>
        /// Найти первую подпапку с заданным именем
        /// </summary>
        /// <param name="rootFolder">Родительская папка</param>
        /// <param name="subFolderName">Название искомой подпапки</param>
        /// <returns>Полный путь к подпапке/String.Empty если не найдена</returns>
        private static string FindSubFolder(DirectoryInfo rootFolder, string subFolderName)
        {
            string result = String.Empty;
            // условие выхода из рекурсии - совпадение названия
            if (string.Compare(rootFolder.Name, subFolderName, StringComparison.OrdinalIgnoreCase) == 0)
            {
                return rootFolder.FullName;
            }
            try
            {
                // ищем среди подпапок
                foreach (var info in rootFolder.GetDirectories())
                {
                    result = FindSubFolder(info, subFolderName);
                    // если нашли - сразу выходим
                    if (!String.IsNullOrEmpty(result))
                    {
                        return result;
                    }
                }
            }
            // на некоторые папки может не быть доступа - пропускаем
            catch (UnauthorizedAccessException uae)
            {
                LOG.DebugFormat("Access denied to directory '{0}': {1}", rootFolder.FullName, uae.Message);
            }
            // некоторые папки могут быть уже удалены - пропускаем
            catch (DirectoryNotFoundException)
            {
                LOG.DebugFormat("Directory '{0}' not found", rootFolder.FullName);
            }
            return result;
        }

        /// <summary>
        /// Получить путь к папке с данными приложения для профиля пользователя
        /// </summary>
        /// <param name="sidProfilePath">Путь к профилю</param>
        /// <param name="appHomeFolderName">Название корневой папки данных приложения</param>
        /// <returns>Путь к папке с данными приложения</returns>
        public static string GetAppHomeFolderPathForSidProfile(
            string sidProfilePath, string appHomeFolderName)
        {
            return string.IsNullOrEmpty(sidProfilePath)
                ? String.Empty
                : FindSubFolder(new DirectoryInfo(sidProfilePath), appHomeFolderName);
        }

        /// <summary>
        /// Получить все SIDы зарегистированных пользователей и имеющих в профиле папку с данными приложения
        /// </summary>
        /// <param name="sidsWithProfile">Коллекция SID, Путь к профилю пользователя</param>
        /// <param name="appHomeFolderName">Название корневой папки данных приложения</param>
        /// <returns>Коллекция SID, Путь к папке с данными приложения</returns>
        public static Dictionary<string, string> GetAllSidsWithAppHomeFolder(
            Dictionary<string, string> sidsWithProfile, string appHomeFolderName)
        {
            LOG.Debug("Start getting all sids with app home folder..");
            Dictionary<string, string> result = new Dictionary<string, string>();
            foreach (var sidProfile in sidsWithProfile)
            {
                LOG.DebugFormat("Try get app folder for {0}:{1}", sidProfile.Key ?? "[NULL]", sidProfile.Value ?? "[NULL]");
                string appHomeFolder = GetAppHomeFolderPathForSidProfile(sidProfile.Value, appHomeFolderName);
                if (!String.IsNullOrEmpty(appHomeFolder))
                {
                    LOG.DebugFormat("Adding {0} : {1}", sidProfile.Key, appHomeFolder);
                    result.Add(sidProfile.Key, appHomeFolder);
                }
            }
            return result;
        }

        /// <summary>
        /// Получить всех зарегистрированных пользователей
        /// </summary>
        /// <returns>Коллекция SID, Имя пользователя</returns>
        public static Dictionary<string, string> GetAllRegisteredUsers()
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            SelectQuery query = new SelectQuery("select SID, Name from Win32_UserAccount");
            using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
            {
                foreach (ManagementObject envVar in searcher.Get())
                {
                    result.Add(envVar["SID"].ToString(), envVar["Name"].ToString());
                }
            }
            return result;
        }

        /// <summary>
        /// Получить имя пользователя по его SID (Security Identifier)
        /// </summary>
        /// <param name="sid"></param>
        /// <returns></returns>
        public static string GetUserNameBySid(string sid)
        {
            if (WellKnownSids.ContainsKey(sid))
                return WellKnownSids[sid];
            string queryStr = String.Format("select Name from Win32_UserAccount where SID='{0}'", sid);
            var query = new SelectQuery(queryStr);
            using (var searcher = new ManagementObjectSearcher(query))
            {
                foreach (ManagementObject envVar in searcher.Get())
                {
                    return envVar["Name"].ToString();
                }
            }
            return sid;
        }

        public static string GetAppHomeFolderForSid(string sid, string homeFolderName)
        {
            const string DEFAULT_USER_PROFILE = "DefaultUserProfile";
            const string PROFILES_DIRECTORY = "ProfilesDirectory";

           // ищем профиль среди всех зарегистрированных
            LOG.Debug("Search profile from in registered users..");
            var allSids = GetAllSidsWithLocalProfile();
            var sidsWithAppHomeFolder = GetAllSidsWithAppHomeFolder(allSids, homeFolderName);
            string result = sidsWithAppHomeFolder
                .Where(kvp => kvp.Key.ToUpper() == sid.ToUpper())
                .Select(kvp => kvp.Value)
                .FirstOrDefault();
            // ищем профиль у Default User
            if (!string.IsNullOrEmpty(result)) return result;
            LOG.Debug("Not found. Search in default user profile");
            using (RegistryKey profilesKey = Registry.LocalMachine.OpenSubKey(ALL_PROFILES_PATH, false))
            {
                if (profilesKey != null)
                {
                    string profilesDirectory = (string) profilesKey.GetValue(PROFILES_DIRECTORY, string.Empty);
                    string defaultUserProfile = (string) profilesKey.GetValue(DEFAULT_USER_PROFILE, string.Empty);
                    result = Path.Combine(profilesDirectory, defaultUserProfile);
                    result = GetAppHomeFolderPathForSidProfile(result, homeFolderName);
                }
            }
            return result;
        }

        #endregion

    }
}