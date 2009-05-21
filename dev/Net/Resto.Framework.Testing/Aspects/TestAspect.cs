using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Security.Permissions;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Resto.Framework.Testing.Aspects
{
    public abstract class TestAspect<TAttribute> : ITestAspect, IMessageSink
        where TAttribute : Attribute
    {
        public const string SetContextMethodName = "set_TestContext";

        #region Get class attributes
        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        protected TAttr[] GetClassAttributes<TAttr>()
        {
            var type = Test.GetType();
            return type.GetCustomAttributes(typeof(TAttr), true).Cast<TAttr>().ToArray();
        }

        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        protected TAttribute[] GetClassAttributes()
        {
            return GetClassAttributes<TAttribute>();
        }
        #endregion

        #region Get method attributes
        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        protected TAttr[] GetMethodAttributes<TAttr>(IMethodMessage message)
        {
            var typeName = message.TypeName;
            var methodName = message.MethodName;
            var callingType = Type.GetType(typeName);
            var methodInfo = callingType.GetMethod(methodName, 
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public); 
            return methodInfo.GetCustomAttributes(typeof(TAttr), true).Cast<TAttr>().ToArray();
        }

        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        protected TAttribute[] GetMethodAttributes(IMethodMessage message)
        {
            return GetMethodAttributes<TAttribute>(message);
        }

        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        protected TAttr GetMethodAttribute<TAttr>(IMethodMessage message) where TAttr : Attribute
        {
            var attributes = GetMethodAttributes<TAttr>(message);
            if (attributes.Length > 0)
            {
                return attributes[0];
            }
            return null;
        }

        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        protected TAttribute GetMethodAttribute(IMethodMessage message)
        {
            return GetMethodAttribute<TAttribute>(message);
        }
        #endregion

        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        protected bool IsTestInitialize(IMethodMessage message)
        {
            return GetMethodAttribute<TestInitializeAttribute>(message) != null;
        }

        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        protected bool IsTestCleanup(IMethodMessage message)
        {
            return GetMethodAttribute<TestCleanupAttribute>(message) != null;
        }

        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        protected bool IsTestMethod(IMethodMessage message)
        {
            return GetMethodAttribute<TestMethodAttribute>(message) != null;
        }

        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        protected bool IsSetContext(IMethodMessage message)
        {
            return message.MethodName == SetContextMethodName;
        }

        protected IMessage FakeTargetResponse(IMessage message)
        {
            var methodCallMessage = new MethodCall(message);
            return new MethodResponse(new Header[0], methodCallMessage);
        }

        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        public abstract IMessage SyncProcessMessage(IMessage message);
        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        public abstract IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink);

        public IMessageSink NextSink
        {
            [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
            get; private set;
        }

        public TestBase Test
        {
            [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
            get; private set;
        }

        public virtual void AddMessageSink(IMessageSink messageSink)
        {
            NextSink = messageSink;
        }

        public virtual void AddTestInstance(TestBase test)
        {
            Test = test;
        }
    }
}
