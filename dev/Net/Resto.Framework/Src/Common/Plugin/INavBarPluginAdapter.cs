using System;
using Resto.Framework.UI.Common;

namespace Resto.Framework.Plugin
{
    public interface INavBarPluginAdapter : IPluginAdapter
    {
        MenuGroup MenuGroup { get; }
    }
}
