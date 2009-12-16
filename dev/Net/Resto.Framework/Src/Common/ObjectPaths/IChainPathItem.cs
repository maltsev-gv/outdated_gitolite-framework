using JetBrains.Annotations;

namespace Resto.Framework.Common.ObjectPaths
{
    public static partial class ObjectPath
    {
        private interface IChainPathItem
        {
            void AddChild([NotNull] LinkPath path);

            [NotNull]LinkPath Root { get; }
        }
    }
}
