using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.Unity;
using Moq;
using Resto.Framework.Common;

namespace Resto.Framework.Testing.Aspects
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class UnityMockAttribute : Attribute
    {
        public Type Type { get; private set; }
        public DefaultValue DefaultValue { get; set; }

        public UnityMockAttribute(Type type)
        {
            Type = type;
            DefaultValue = DefaultValue.Empty;

        }

        internal virtual IUnityContainer GetContainer()
        {
            return UnityHelper.GetDefaultContainer();
        }
    }

    public class UnityFactoryMockAttribute : UnityMockAttribute
    {
        public UnityFactoryMockAttribute(Type type) : base(type) { }

        internal override IUnityContainer GetContainer()
        {
            return UnityHelper.GetFactoryContainer();
        }
    }
}
