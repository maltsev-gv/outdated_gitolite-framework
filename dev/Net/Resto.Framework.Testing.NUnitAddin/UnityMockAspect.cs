using Moq;
using Resto.Framework.Testing.Aspects;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal sealed class UnityMockAspect : TestDecoratorAspectBase<UnityMockAttribute>
    {
        public override void Decorate(NUnitTestDecorator test, UnityMockAttribute[] attributes)
        {
            var ctx = new UnityMockAspectContext(test, attributes);
            test.AddBeforeSetUpAfterTearDown(ctx.BeforeSetup, ctx.AfterTeardown);
        }

        private class UnityMockAspectContext
        {
            private readonly UnityMockAttribute[] Attributes;
            private readonly NUnitTestDecorator Test;
            private MockFactory Mockery;

            public UnityMockAspectContext(NUnitTestDecorator test, UnityMockAttribute[] attributes)
            {
                Test = test;
                Attributes = attributes;
            }

            public void BeforeSetup()
            {
                Mockery = ((TestFixtureBase)Test.Fixture).Mockery;
                foreach (var attribute in Attributes)
                {
                    var mock = Mockery.Create(attribute.Type);
                    mock.DefaultValue = attribute.DefaultValue;

                    var container = attribute.GetContainer();
                    container.RegisterInstance(attribute.Type, mock.Object);
                }
            }

            public void AfterTeardown()
            {
                foreach (var attribute in Attributes)
                {
                    var container = attribute.GetContainer();
                    var mockObject = container.Resolve(attribute.Type);
                    container.Teardown(mockObject);
                }
            }
        }
    }
}
