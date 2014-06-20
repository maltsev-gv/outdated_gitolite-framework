using JetBrains.Annotations;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal interface ITestDecoratorAspect
    {
        void Decorate([NotNull] NUnitTestDecorator test);
    }
}
