using JetBrains.Annotations;

namespace Resto.Framework.Data
{
    public interface IEntitiesProviderFactory
    {
        [NotNull]
        IEntitiesProvider Create();
    }
}