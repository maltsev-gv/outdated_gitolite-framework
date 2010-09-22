using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

using Resto.Framework.Common;

namespace Resto.Framework.Localization
{
    /// <summary>
    /// Загрузчик файлов, содержащих языковые и отраслевые локализации (уточнения) ресурсов.
    /// </summary>
    public static class ResourceLoader
    {
        #region Private Members

        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(ResourceLoader));
        private static readonly Regex bracesCounterEx = new Regex(@"\{(\d+).*?\}", RegexOptions.Compiled);
        private const string ResourceFolder = "Resources";

        private static int GetMaxFormatParameterNumber(string str)
        {
            int max = -1;
            foreach (Match match in bracesCounterEx.Matches(str))
            {
                int i;
                if (int.TryParse(match.Groups[1].Captures[0].Value, out i))
                {
                    if (max < i)
                        max = i;
                }
            }
            return max;
        }

        [NotNull]
        private static string GetResxFileName([NotNull] string fileName, string language, string localeVariant)
        {
            Contract.Requires(!String.IsNullOrEmpty(fileName));
            Contract.Requires(fileName.EndsWith(".resx", StringComparison.InvariantCultureIgnoreCase));
            Contract.Ensures(!String.IsNullOrEmpty(Contract.Result<string>()));

            const string fileExtension = ".resx";
            string localisedFileName = string.Format("{0}_{1}{2}{3}",
                fileName.Remove(fileName.Length - 5 /* удаляем расширение .resx */),
                language,
                String.IsNullOrEmpty(localeVariant) ? "" : "__" + localeVariant,
                fileExtension);

            string directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

            var resFileName = Path.Combine(directory, Path.Combine(ResourceFolder, localisedFileName));
            return resFileName;
        }

        private static void LoadResourcesFromFile(string filePath, ResourceManager resourceManager,
            Dictionary<string, Image> dataImageCache, Dictionary<string, string> dataStringCache, Dictionary<string, object> dataCache)
        {
            ResXResourceReader reader = null;
            try
            {
                reader = new ResXResourceReader(filePath);
                foreach (DictionaryEntry customResource in reader)
                {
                    var resourceKey = (string)customResource.Key;
                    var resourceValue = customResource.Value;
                    if (resourceValue is string)
                    {
                        var customResourceString = (string)resourceValue;
                        var stringFromInternalResources = resourceManager.GetString(resourceKey);
                        // Защита от падений при несовпадении параметров строки-шаблона
                        if (stringFromInternalResources != null
                            && GetMaxFormatParameterNumber(stringFromInternalResources)
                            != GetMaxFormatParameterNumber(customResourceString))
                        {
                            dataStringCache[resourceKey] = stringFromInternalResources;
                        }
                        else
                        {
                            dataStringCache[resourceKey] = customResourceString;
                        }
                    }
                    else if (resourceValue is Image)
                    {
                        dataImageCache[resourceKey] = (Image)resourceValue;
                    }
                    else
                    {
                        dataCache[resourceKey] = resourceValue;
                    }
                }
            }
            catch (Exception ex)
            {
                logWrapper.Log.Warn(
                    String.Format("Can't load localization from file: \"{0}\"", filePath),
                    ex);
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
            }
        }

        #endregion Private Members

        #region Public Members

        /// <summary>
        /// Загружает для указанного ресурсного файла переопределеные языковую (если имеется)
        /// и отраслевую (если того требует режим и если файл существует) локализации и добавляет их содержимое в кэш.
        /// </summary>
        /// <param name="fileName">Имя ресурсного файла, включая расширение (.resx).</param>
        /// <param name="resourceManager">Менеджер ресурсов, созданный для указанного файла ресурсов.</param>
        /// <param name="dataImageCache">Кэш ресурсов с изображдениями.</param>
        /// <param name="dataStringCache">Кэш ресурсов со строками.</param>
        /// <param name="dataCache">Кэш ресурсов с данными произвольного формата.</param>
        public static void LoadResources([NotNull] string fileName, [NotNull] ResourceManager resourceManager,
            [NotNull] Dictionary<string, Image> dataImageCache,
            [NotNull] Dictionary<string, string> dataStringCache,
            [NotNull] Dictionary<string, object> dataCache)
        {
            Contract.Requires(!String.IsNullOrEmpty(fileName));
            Contract.Requires(resourceManager != null);
            Contract.Requires(dataImageCache != null);
            Contract.Requires(dataStringCache != null);
            Contract.Requires(dataCache != null);

            string language = Localizer.TwoLetterLanguage;

            // Первый проход - пытаемся загрузить с диска файл с локализованными ресурсами
            var filePath = GetResxFileName(fileName, language, null);
            if (File.Exists(filePath))
            {
                LoadResourcesFromFile(filePath, resourceManager, dataImageCache, dataStringCache, dataCache);
            }

            // Второй проход - пытаемся загрузить с диска файл с отраслевыми уточнениями
            string localeVariant = Localizer.LocaleVariant;
            if (!String.IsNullOrEmpty(localeVariant))
            {
                filePath = GetResxFileName(fileName, language, localeVariant);
                if (File.Exists(filePath))
                {
                    LoadResourcesFromFile(filePath, resourceManager, dataImageCache, dataStringCache, dataCache);
                }
            }
        }

        #endregion Public Members

    }
}