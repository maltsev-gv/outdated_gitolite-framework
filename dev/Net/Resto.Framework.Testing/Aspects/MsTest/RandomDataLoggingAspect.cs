using System;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Resto.Framework.Testing.Aspects.MsTest
{
    public class RandomDataLoggingAspect : TestAspect<RandomDataLoggingAttribute>
    {
        private static readonly FieldInfo MessageFieldInfo;
        private static readonly FieldInfo UtfMessageFieldInfo;

        // Если этот статический конструктор упадет, значит поменялись имена полей
        static RandomDataLoggingAspect()
        {
            const string exceptionMessageFieldName = "_message";
            const string exceptionUtfMessageFieldName = "m_message";

            MessageFieldInfo = GetFieldInfo(typeof (Exception), exceptionMessageFieldName);
            UtfMessageFieldInfo = GetFieldInfo(typeof (UnitTestAssertException), exceptionUtfMessageFieldName);
        }
        
        public override IMessage SyncProcessMessage(IMessage message)
        {
            if (message == null)
                throw new ArgumentNullException("message");
            
            var returnMethod = NextSink.SyncProcessMessage(message);
            var returnMessage = returnMethod as ReturnMessage;
            if (returnMessage != null)
            {
                var exception = returnMessage.Exception;
                var randomizerLog = Randomizer.GetLog();
                if (!string.IsNullOrEmpty(randomizerLog))
                {
                    SetExceptionMessageWithReflection(exception, randomizerLog);
                }
            }
            Randomizer.ClearLog();
            return returnMethod;
        }

        public override IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
        {
            throw new NotSupportedException();
        }

        // Если этот метод перестанет работать, значит имена полей, отвечающего за сообщение в исключении, изменились
        private static void SetExceptionMessageWithReflection(Exception exception, string randomizerLog)
        {
            var exceptionMessage = string.Format("{0}\r\n{1}", exception.Message, randomizerLog);
            MessageFieldInfo.SetValue(exception, exceptionMessage);
            if (exception is UnitTestAssertException)
            {
                UtfMessageFieldInfo.SetValue(exception, null);
            }
        }

        private static FieldInfo GetFieldInfo(Type type, string fieldName)
        {
            return type.GetFields(BindingFlags.NonPublic | BindingFlags.Instance).Single(i => i.Name == fieldName);
        }
    }
}
