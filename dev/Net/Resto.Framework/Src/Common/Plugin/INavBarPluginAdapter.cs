using Resto.BackApi.Core;
using Resto.BackApi.Core.Plugin;

namespace Resto.Framework.Plugin
{
    public interface INavBarPluginAdapter : IPluginAdapter
    {
        MenuGroup MenuGroup { get; }
    }
}
