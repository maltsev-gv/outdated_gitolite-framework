using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Activation;
using System.Runtime.Remoting.Contexts;
using System.Security.Permissions;
using System.Text;
using Resto.Framework.Testing.Aspects;

namespace Resto.Framework.Testing
{
    internal class TestContextAttribute : ContextAttribute
    {
        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        public TestContextAttribute()
            : base("TestContext")
        {
        }

        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
        public override void GetPropertiesForNewContext(IConstructionCallMessage msg)
        {
            if (msg == null)
                throw new ArgumentNullException("msg");

            // Подкидываем враппер для активатора, чтобы иметь возможность перехватить момент создания инстанса
            msg.Activator = new ActivatorWrapper(msg.Activator);
            
            // Добавляем аспекты
            msg.ContextProperties.Add(new TestProperty<RandomDataLoggingAspect>());
            msg.ContextProperties.Add(new TestProperty<UnityMockAspect>());
        }
    }
}
