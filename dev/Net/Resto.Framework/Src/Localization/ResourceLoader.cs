using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Globalization;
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
        private const string resourceFolder = "Resources";
        private const string resourceFileExtension = ".resx";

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
        private static string GetResxFileName([NotNull] string fileName, [NotNull] string language, [NotNull] string localeVariant)
        {
            Contract.Requires(!String.IsNullOrEmpty(fileName));
            Contract.Requires(fileName.EndsWith(resourceFileExtension, StringComparison.InvariantCultureIgnoreCase));
            Contract.Requires(!String.IsNullOrEmpty(language));
            Contract.Ensures(!String.IsNullOrEmpty(Contract.Result<string>()));

            if (!fileName.EndsWith(resourceFileExtension, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new ArgumentException(
                    String.Format(
                        "{0} supports only files with {1} extension, but file with extension \"{2}\" was passed instead.",
                        typeof(ResourceLoader).FullName,
                        resourceFileExtension,
                        Path.GetExtension(fileName)),
                    "fileName");
            }

            string localisedFileName = string.Format("{0}_{1}{2}{3}",
                Path.GetFileNameWithoutExtension(fileName),
                language,
                String.IsNullOrEmpty(localeVariant) ? "" : "__" + localeVariant,
                resourceFileExtension);

            string directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

            var resFileName = Path.Combine(directory, Path.Combine(resourceFolder, localisedFileName));
            return resFileName;
        }

        [NotNull]
        private static string GetResxFileNameNetStyle([NotNull] string fileName, [NotNull] string cultureName)
        {
            Contract.Requires(!String.IsNullOrEmpty(fileName));
            Contract.Requires(!String.IsNullOrEmpty(cultureName));
            Contract.Ensures(!String.IsNullOrEmpty(Contract.Result<string>()));

            string extension = Path.GetExtension(fileName);
            if (extension == null || !extension.Equals(resourceFileExtension, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new ArgumentException(
                    String.Format(
                        "{0} supports only files with {1} extension, but file with extension \"{2}\" was passed instead.",
                        typeof(ResourceLoader).FullName,
                        resourceFileExtension,
                        extension),
                    "fileName");
            }

            string localizedFileName = string.Format("{0}.{1}{2}", Path.GetFileNameWithoutExtension(fileName), cultureName, resourceFileExtension);

            return Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), Path.Combine(resourceFolder, localizedFileName));
        }

        [NotNull]
        private static string GetResxFileNameNetStyle([NotNull] string fileName, [NotNull] string cultureName, [NotNull] string localeVariant)
        {
            Contract.Requires(!String.IsNullOrEmpty(fileName));
            Contract.Requires(!String.IsNullOrEmpty(cultureName));
            Contract.Ensures(!String.IsNullOrEmpty(Contract.Result<string>()));

            string extension = Path.GetExtension(fileName);
            if (extension == null || !extension.Equals(resourceFileExtension, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new ArgumentException(
                    String.Format(
                        "{0} supports only files with {1} extension, but file with extension \"{2}\" was passed instead.",
                        typeof(ResourceLoader).FullName,
                        resourceFileExtension,
                        extension),
                    "fileName");
            }

            string localizedFileName = string.Format("{0}.x-{1}-{2}{3}", Path.GetFileNameWithoutExtension(fileName),
                                                     cultureName, localeVariant, resourceFileExtension);

            return Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), Path.Combine(resourceFolder, localizedFileName));
        }

        private static void LoadResourcesFromFile(string filePath, ResourceManager resourceManager,
            Dictionary<string, string> dataStringCache)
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
                        var defaultResourceString = resourceManager.GetString(resourceKey, CultureInfo.InvariantCulture);
                        // Защита от падений при несовпадении параметров строки-шаблона
                        if (defaultResourceString != null
                            && GetMaxFormatParameterNumber(defaultResourceString)
                            != GetMaxFormatParameterNumber(customResourceString))
                        {
                            dataStringCache[resourceKey] = defaultResourceString;
                        }
                        else
                        {
                            dataStringCache[resourceKey] = customResourceString;
                        }
                    }
                    else
                    {
                        string error = resourceValue == null
                            // Судя по экспериментам, null не может прийти в качестве значения.
                            // В работе ResXResourceReader обнаружен баг - при парсинге файла, содержащего данные в формате
                            // <data name="ResourceKey" xml:space="preserve" /> ридер "проскакивает" и захватывает значение следующего элемента.
                            // Так что неизвестно, что будет если в следующем сервис-паке это поведение поправят
                            ? "ResourceLoader doesn't support null as resourse value"
                            : String.Format("ResourceLoader doesn't support resource values of type {0}", resourceValue.GetType());

                        throw new RestoException(error);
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
        /// <param name="dataStringCache">Кэш ресурсов со строками.</param>
        public static void LoadResources([NotNull] string fileName, [NotNull] ResourceManager resourceManager,
            [NotNull] Dictionary<string, string> dataStringCache)
        {
            Contract.Requires(!String.IsNullOrEmpty(fileName));
            Contract.Requires(resourceManager != null);
            Contract.Requires(dataStringCache != null);

            LocalizerSettings settings = Localizer.Settings;

            // Первый проход - пытаемся загрузить с диска файл с локализованными ресурсами
            var filePath = GetResxFileNameNetStyle(fileName, settings.CultureName);
            if (File.Exists(filePath))
            {
                LoadResourcesFromFile(filePath, resourceManager, dataStringCache);
            }

            // Второй проход - пытаемся загрузить с диска файл с отраслевыми уточнениями
            if (settings.LocaleVariant != LocalizerSettings.LocaleVariantEmpty)
            {
                filePath = GetResxFileNameNetStyle(fileName, settings.CultureName, settings.LocaleVariant);
                if (File.Exists(filePath))
                {
                    LoadResourcesFromFile(filePath, resourceManager, dataStringCache);
                }
            }
        }

        #endregion Public Members

    }
}