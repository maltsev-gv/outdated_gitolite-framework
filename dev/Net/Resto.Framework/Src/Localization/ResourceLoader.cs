using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Text.RegularExpressions;
using System.Windows.Forms;

using Resto.Framework.Common;

namespace Resto.Framework.Localization
{
    public sealed class ResourceLoader
    {
        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(ResourceLoader));

        private static readonly Regex bracesCounterEx = new Regex(@"\{(\d+).*?\}", RegexOptions.Compiled);

        public string ResourceFolder { get; private set; }

        public ResourceLoader(string folder)
        {
            ResourceFolder = folder;
        }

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

        private string GetResxFileName(string fileName)
        {
            const string FileExtension = ".resx";
            var localisedFileName = string.Format("{0}_{1}{2}", fileName.Replace(FileExtension, ""), Application.CurrentCulture.TwoLetterISOLanguageName, FileExtension);

            var path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

            var resFileName = Path.Combine(path, Path.Combine(ResourceFolder, localisedFileName));
            if (File.Exists(resFileName))
                return resFileName;

            resFileName = Path.Combine(path, Path.Combine(ResourceFolder, fileName));
            return File.Exists(resFileName) ? resFileName : string.Empty;
        }


        public void LoadResources(string fileName, ResourceManager resourceManager, Dictionary<string, Image> dataImageCache,
            Dictionary<string, string> dataStringCache, Dictionary<string, object> dataCache)
        {
            var filePath = GetResxFileName(fileName); 
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath)) return;
            ResXResourceReader reader = null;
            try
            {
                reader = new ResXResourceReader(filePath);
                foreach (DictionaryEntry customResource in reader)
                {
                    var resourceKey = (string) customResource.Key;
                    var resourceValue = customResource.Value;
                    if (resourceValue is string)
                    {
                        var customResourceString = (string) resourceValue;
                        var stringFromInternalResources = resourceManager.GetString(resourceKey);
                        if (stringFromInternalResources != null)
                        {
                            if (GetMaxFormatParameterNumber(stringFromInternalResources) !=
                                GetMaxFormatParameterNumber(customResourceString))
                                dataStringCache[resourceKey] = stringFromInternalResources;
                            else
                                dataStringCache[resourceKey] = customResourceString;
                        }
                    }
                    else if (resourceValue is Image)
                    {
                        dataImageCache[resourceKey] = (Image) resourceValue;
                    }
                    else
                    {
                        dataCache[resourceKey] = resourceValue;                        
                    }                    
                }
            }
            catch (Exception ex)
            {
                logWrapper.Log.Warn("Can't load localization", ex);
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
            }
        }
    }
}