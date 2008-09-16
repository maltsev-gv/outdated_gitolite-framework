using System;
namespace Resto.Framework.UI.Common
{
    [AttributeUsage(AttributeTargets.Property)]
    public class RestoClipboardColumnAttribute:Attribute
    {
        public String DictionaryName { get; set; }

        public RestoClipboardColumnAttribute(string dictionaryName)
        {
            DictionaryName = dictionaryName;
        }
    }
}