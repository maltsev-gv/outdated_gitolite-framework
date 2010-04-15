using System.Runtime.Remoting.Messaging;

namespace Resto.Framework.Testing.Aspects
{
    public interface ITestAspect
    {
        void AddMessageSink(IMessageSink messageSink);
        void AddTestInstance(TestBase test);
    }
}
