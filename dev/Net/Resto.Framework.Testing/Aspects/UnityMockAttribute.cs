using System;

using JetBrains.Annotations;

using Microsoft.Practices.Unity;

using Moq;

using Resto.Framework.Common;

namespace Resto.Framework.Testing.Aspects
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public abstract class UnityMockAttribute : TestActionAttribute
    {
        private readonly Type type;
        private object mockObject;

        protected UnityMockAttribute([NotNull] Type type)
        {
            if (type == null)
                throw new ArgumentNullException("type");

            this.type = type;
        }

        internal abstract IUnityContainer GetContainer();

        protected internal sealed override void BeforeTest(MockFactory mockery)
        {
            var mock = mockery.Create(type);
            mock.DefaultValue = DefaultValue.Empty;

            mockObject = mock.Object;

            GetContainer().RegisterInstance(type, mockObject);
        }

        protected internal sealed override void AfterTest()
        {
            GetContainer().Teardown(mockObject);
            mockObject = null;
        }
    }

    public sealed class UnityDefaultContainerMockAttribute : UnityMockAttribute
    {
        public UnityDefaultContainerMockAttribute([NotNull] Type type)
            : base(type)
        {}

        internal override IUnityContainer GetContainer()
        {
            return UnityHelper.GetDefaultContainer();
        }
    }

    public sealed class UnityFactoryContainerMockAttribute : UnityMockAttribute
    {
        public UnityFactoryContainerMockAttribute([NotNull] Type type)
            : base(type)
        {}

        internal override IUnityContainer GetContainer()
        {
            return UnityHelper.GetFactoryContainer();
        }
    }
}