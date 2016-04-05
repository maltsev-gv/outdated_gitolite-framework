using System.Globalization;
using Moq;
using Resto.Framework.Localization;

namespace Resto.Framework.Testing.Aspects
{
    public sealed class MockLocalizerAttribute : CustomActionsMockAttribute
    {
        protected internal override void BeforeTest(MockFactory mockery)
        {
            Localizer.Culture = new CultureInfo("ru-RU");
        }

        protected internal override void AfterTest()
        { }
    }
}
