using System;
using JetBrains.Annotations;
using log4net;
using log4net.Core;
using Moq;
using Resto.Framework.Common;

namespace Resto.Framework.Testing.MoqExtensions
{
    public static class LogFactoryExtension
    {
        public static void MoqExpectGetLogger([NotNull] this ILogFactory logFactory, [NotNull] Type type)
        {
            var logMock = CreateLogMock();
            logFactory.MoqExpect(f => f.GetLogger(type)).Returns(logMock.Object);
        }

        public static void MoqExpectGetLogger([NotNull] this ILogFactory logFactory)
        {
            var logMock = CreateLogMock();
            logFactory.MoqExpect(f => f.GetLogger(It.IsAny<Type>())).Returns(logMock.Object);
        }

        public static void MoqExpectGetLogger<T>([NotNull] this ILogFactory logFactory)
        {
            var logMock = CreateLogMock();
            logFactory.MoqExpect(f => f.GetLogger<T>()).Returns(logMock.Object);
        }

        private static Mock<ILog> CreateLogMock()
        {
            var logMock = new Mock<ILog>();
            logMock.Expect(l => l.Debug(It.IsAny<string>()));
            logMock.Expect(l => l.Error(It.IsAny<string>()));
            logMock.Expect(l => l.Error(It.IsAny<string>(), It.IsAny<Exception>()));
            logMock.Expect(l => l.Warn(It.IsAny<string>()));
            logMock.Expect(l => l.DebugFormat(It.IsAny<string>()));
            logMock.Expect(l => l.ErrorFormat(It.IsAny<string>()));
            logMock.Expect(l => l.WarnFormat(It.IsAny<string>()));
            logMock.Expect(l => l.Logger.Log(It.IsAny<Type>(), It.IsAny<Level>(), It.IsAny<object>(), It.IsAny<Exception>()));
            return logMock;
        }
    }
}
