using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Security.Permissions;
using System.Text;

namespace Resto.Framework.Testing.Aspects
{
    public abstract class TestAspect<TAttribute> : ITestAspect, IMessageSink
        where TAttribute : Attribute
    {
        public const string TypeName = "__TypeName";
        public const string MethodName = "__MethodName";
        
        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        protected TAttribute GetAttribute(IMessage message)
        {
            var typeName = (string)message.Properties[TypeName];
            var methodName = (string)message.Properties[MethodName];
            var callingType = Type.GetType(typeName);
            var methodInfo = callingType.GetMethod(methodName);
            var attributes = methodInfo.GetCustomAttributes(typeof(TAttribute), true);
            TAttribute attribute = null;
            if (attributes.Length > 0)
            {
                attribute = attributes[0] as TAttribute;
            }
            return attribute;
        }

        /// <remarks />
        protected IMessage FakeTargetResponse(IMessage message)
        {
            IMethodCallMessage methodCallMessage = new MethodCall(message);
            return new MethodResponse(new Header[0], methodCallMessage);
        }

        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        public abstract IMessage SyncProcessMessage(IMessage msg);
        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        public abstract IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink);

        public IMessageSink NextSink
        {
            [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
            get; private set;
        }

        public virtual void AddMessageSink(IMessageSink messageSink)
        {
            NextSink = messageSink;
        }
    }
}
