using System;
using Resto.Framework.UI.Common;
using JetBrains.Annotations;
using System.Diagnostics.Contracts;

namespace Resto.Framework.Plugin
{
    [ContractClass(typeof(ContractINavBarPlugin))]
    public interface INavBarPlugin : IPlugin
    {
        [NotNull]
        MenuGroup MenuGroup { get; }
    }

    [ContractClassFor(typeof(INavBarPlugin))]
    internal abstract class ContractINavBarPlugin : IPlugin
    {
        public void SetAdapter(IPluginAdapter adapter)
        {
            Contract.Requires(adapter != null);

            throw new NotImplementedException();
        }
    }
}