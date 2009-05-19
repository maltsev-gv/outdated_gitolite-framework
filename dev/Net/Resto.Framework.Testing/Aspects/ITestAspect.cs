using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;

namespace Resto.Framework.Testing.Aspects
{
    public interface ITestAspect
    {
        void AddMessageSink(IMessageSink messageSink);
        void AddTestInstance(TestBase test);
    }
}
