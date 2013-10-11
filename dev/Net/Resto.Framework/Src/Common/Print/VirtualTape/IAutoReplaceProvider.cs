using System.Collections.Generic;

namespace Resto.Framework.Common.Print.VirtualTape
{
    public interface IAutoReplaceProvider
    {
        IDictionary<string, string> GetAutoReplaceDictionary();
    }
}
