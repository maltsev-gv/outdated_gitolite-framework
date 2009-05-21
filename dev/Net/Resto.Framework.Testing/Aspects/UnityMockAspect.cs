using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Resto.Framework.Common;

namespace Resto.Framework.Testing.Aspects
{
    internal class UnityMockAspect : TestAspect<UnityMockAttribute>
    {
        private MockFactory Mockery { get; set; }
        
        public override IMessage SyncProcessMessage(IMessage message)
        {
            var methodMessage = message as IMethodMessage;
            if (methodMessage == null)
                throw new ArgumentNullException("message");

            if (IsSetContext(methodMessage))
                return HandleSetContext(methodMessage);
            
            if (IsTestInitialize(methodMessage))
                return HandleTestInitialize(methodMessage);
            
            if (IsTestCleanup(methodMessage))
                return HandleTestCleanup(methodMessage);
            
            if (IsTestMethod(methodMessage))
                return HandleTestMethod(methodMessage);

            return NextSink.SyncProcessMessage(message);
        }

        private IMessage HandleSetContext(IMethodMessage message)
        {
            var returnMessage = NextSink.SyncProcessMessage(message);
            Mockery = (MockFactory) ((TestContext)message.Args[0]).Properties[TestBase.MockeryTestContextKey];
            return returnMessage;
        }

        private IMessage HandleTestInitialize(IMessage message)
        {
            var attributes = GetClassAttributes();
            if (attributes.Length == 0)
                return NextSink.SyncProcessMessage(message);

            Register(attributes);

            return NextSink.SyncProcessMessage(message);
        }

        private IMessage HandleTestCleanup(IMessage message)
        {
            var attributes = GetClassAttributes();
            if (attributes.Length == 0)
                return NextSink.SyncProcessMessage(message);
            
            var returnMessage = NextSink.SyncProcessMessage(message);

            Teardown(attributes);
            return returnMessage;
        }

        private IMessage HandleTestMethod(IMethodMessage message)
        {
            var attributes = GetMethodAttributes(message);
            if (attributes.Length == 0)
                return NextSink.SyncProcessMessage(message);
                
            Register(attributes);

            var returnMessage = NextSink.SyncProcessMessage(message);

            Teardown(attributes);
            return returnMessage;
        }

        private void Register(UnityMockAttribute[] attributes)
        {
            foreach (var attribute in attributes)
            {
                var mock = Mockery.Create(attribute.Type);
                mock.DefaultValue = attribute.DefaultValue;

                var container = attribute.GetContainer();
                container.RegisterInstance(attribute.Type, mock.Object);
            }
        }

        private void Teardown(UnityMockAttribute[] attributes)
        {
            foreach (var attribute in attributes)
            {
                var container = attribute.GetContainer();
                var mockObject = container.Resolve(attribute.Type);
                container.Teardown(mockObject);
            }
        }

        public override IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
        {
            throw new NotSupportedException();
        }
    }
}
