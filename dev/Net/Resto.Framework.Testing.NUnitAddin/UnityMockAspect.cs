using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Microsoft.Practices.Unity;
using Moq;
using NUnit.Core;
using Resto.Framework.Common;
using Resto.Framework.Testing.Aspects;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal sealed class UnityMockAspect : TestDecoratorAspectBase<UnityMockAttribute>
    {
        public override void Decorate(NUnitTestDecorator test, UnityMockAttribute[] methodAttributes, UnityMockAttribute[] classAttributes)
        {
            var ctx = new UnityMockAspectContext(test, methodAttributes, classAttributes);
            test.AddBeforeSetUpAfterTearDown(ctx.BeforeSetup, ctx.AfterTeardown);
        }

        private class UnityMockAspectContext
        {
            private MockInfo[] mockInfos;
            private readonly UnityMockAttribute[] MethodAttributes;
            private readonly UnityMockAttribute[] ClassAttributes;
            private readonly NUnitTestDecorator Test;

            public UnityMockAspectContext(NUnitTestDecorator test, UnityMockAttribute[] methodAttributes, UnityMockAttribute[] classAttributes)
            {
                Test = test;
                MethodAttributes = methodAttributes;
                ClassAttributes = classAttributes;
            }

            private MockInfo[] GetMockInfos()
            {
                ValidateAttributes(MethodAttributes, "method", Test.Method.Name);
                ValidateAttributes(ClassAttributes, "class", Test.FixtureType.Name);

                return MethodAttributes
                    .Union(ClassAttributes.Where(uma => !MethodAttributes.Select(a => a.Type).Contains(uma.Type)), ReferenceEqualityComparer<UnityMockAttribute>.Instance)
                    .Select(uma => new MockInfo
                    {
                        Container = uma.GetContainer(),
                        DefaultValue = uma.DefaultValue,
                        Type = uma.Type
                    })
                    .ToArray();
            }

            private static void ValidateAttributes(IEnumerable<UnityMockAttribute> attributes, string usageName, string name)
            {
                Type duplicateType;
                if ((duplicateType = attributes.Select(a => a.Type).FirstDuplicateOrDefault()) != null)
                    throw new InvalidOperationException(string.Format("UnityMockAttribute for type {0} already exist on the {1} {2}",
                        duplicateType, usageName, name));
            }

            public void BeforeSetup()
            {
                if (!(Test.Fixture is TestFixtureBase))
                    throw new InvalidOperationException("UnityMockAttribute can be used only with tests which TestFixture is inherited from TestFixtureBase");

                mockInfos = GetMockInfos();
                var mockery = ((TestFixtureBase)Test.Fixture).Mockery;
                foreach (var mockInfo in mockInfos)
                {
                    var mock = mockery.Create(mockInfo.Type);
                    mock.DefaultValue = mockInfo.DefaultValue;

                    var container = mockInfo.Container;
                    container.RegisterInstance(mockInfo.Type, mock.Object);
                    mockInfo.MockObject = mock.Object;
                }
            }

            public void AfterTeardown(TestResult testResult)
            {
                foreach (var mockInfo in mockInfos)
                {
                    mockInfo.Container.Teardown(mockInfo.MockObject);
                }
            }
        }

        private class MockInfo
        {
            public object MockObject;
            public Type Type;
            public DefaultValue DefaultValue;
            public IUnityContainer Container;
        }
    }
}
