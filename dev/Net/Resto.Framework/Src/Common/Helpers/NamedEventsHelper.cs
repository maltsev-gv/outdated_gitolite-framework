using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;

namespace Resto.Framework.Common
{
    public static class NamedEventHelper
    {
        #region Methods

        private static void SetFullAccessRights(EventWaitHandle eventWaitHandle)
        {
            EventWaitHandleSecurity eventSecurity = new EventWaitHandleSecurity();

            SecurityIdentifier sidOwner = new SecurityIdentifier(
                WellKnownSidType.CreatorOwnerSid,
                null);

            SecurityIdentifier sidAuthUser = new SecurityIdentifier(
                WellKnownSidType.AuthenticatedUserSid,
                null);

            EventWaitHandleAccessRule rule = new EventWaitHandleAccessRule(
                sidOwner,
                EventWaitHandleRights.FullControl,
                AccessControlType.Allow);

            eventSecurity.AddAccessRule(rule);

            rule = new EventWaitHandleAccessRule(
                sidAuthUser,
                EventWaitHandleRights.FullControl,
                AccessControlType.Allow);

            eventSecurity.AddAccessRule(rule);

            eventWaitHandle.SetAccessControl(eventSecurity);
        }

        public static EventWaitHandle OpenExisting(string name, bool reset)
        {
            try
            {
                EventWaitHandle result = EventWaitHandle.OpenExisting(
                    Win32Helper.NormalizeKernelObjectName(name), 
                    EventWaitHandleRights.FullControl);
                if (reset)
                {
                    result.Reset();
                }
                return result;
            }
            catch
            {
                return null;
            }
        }

        public static EventWaitHandle CreateNew(string name)
        {
            try
            {
                EventWaitHandle result = new EventWaitHandle(
                    false, 
                    EventResetMode.AutoReset, 
                    Win32Helper.NormalizeKernelObjectName(name));
                SetFullAccessRights(result);
                return result;
            }
            catch
            {
                return null;                
            }
        }

        public static EventWaitHandle OpenExistingOrCreateNew(string name, bool resetIfExist)
        {
            return OpenExisting(name, resetIfExist) ?? CreateNew(name);
        }

        #endregion
    }
}