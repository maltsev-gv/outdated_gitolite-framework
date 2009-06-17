using System;
using log4net;
using Moq;
using Resto.Framework.Common;

namespace Resto.Framework.Testing.MoqExtensions
{
    public static class LogFactoryExtension
    {
        public static void MoqExpectGetLogger(this ILogFactory logFactory, Type type)
        {
            var logMock = new Mock<ILog>();
            logMock.Expect(l => l.Debug(It.IsAny<string>()));
            logMock.Expect(l => l.Error(It.IsAny<string>()));
            logMock.Expect(l => l.Warn(It.IsAny<string>()));
            logMock.Expect(l => l.DebugFormat(It.IsAny<string>()));
            logMock.Expect(l => l.ErrorFormat(It.IsAny<string>()));
            logMock.Expect(l => l.WarnFormat(It.IsAny<string>()));
            logFactory.MoqExpect(f => f.GetLogger(type)).Returns(logMock.Object);
        }
    }
}
