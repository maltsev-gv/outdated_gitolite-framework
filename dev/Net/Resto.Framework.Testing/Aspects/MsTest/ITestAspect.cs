using System.Runtime.Remoting.Messaging;

namespace Resto.Framework.Testing.Aspects.MsTest
{
    public interface ITestAspect
    {
        void AddMessageSink(IMessageSink messageSink);
        void AddTestInstance(TestBase test);
    }
}
