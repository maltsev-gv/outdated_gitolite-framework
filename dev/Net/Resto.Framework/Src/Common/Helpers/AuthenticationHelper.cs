using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;

namespace Resto.Framework.Common
{
    public class AuthenticationHelper
    {
        public static WindowsIdentity LogonUser(string userName, string domain, SecureString password)
        {
            if (string.IsNullOrEmpty(userName))
            {
                throw new ArgumentNullException("userName");
            }

            var unsecurePassword = IntPtr.Zero;
            try
            {
                if (password != null)
                {
                    unsecurePassword = Marshal.SecureStringToGlobalAllocUnicode(password);
                }

                IntPtr token;
                if (WinApi.LogonUser(userName, domain, unsecurePassword, WinApi.LogonType.Logon32LogonInteractive, WinApi.LogonProvider.Logon32ProviderDefault, out token))
                {
                    return new WindowsIdentity(token);
                }
            }
            finally
            {
                if (unsecurePassword != IntPtr.Zero)
                {
                    Marshal.ZeroFreeGlobalAllocUnicode(unsecurePassword);
                }
            }

            return null;
        }

        public static void CloseToken(WindowsIdentity identity)
        {
            if (identity == null || identity.Token == IntPtr.Zero) return;
            WinApi.CloseHandle(identity.Token);
            identity.Dispose();
        }

        public static bool IsUserCredentialsValid(WindowsIdentity identity)
        {
            return identity != null && identity.IsAuthenticated;
        }

        public static bool IsCurrentUser(WindowsIdentity identity)
        {
            var currentIdentity = WindowsIdentity.GetCurrent();
            if (currentIdentity == null || identity == null)
            {
                return false;
            }
            return currentIdentity.User.Equals(identity.User);
        }

        public static bool IsUserInAdminRole(WindowsIdentity identity)
        {
            var wp = new WindowsPrincipal(identity);
            return wp.IsInRole(WindowsBuiltInRole.Administrator);
        }

        public static bool IsCurrentUserInAdminRole()
        {
            return IsUserInAdminRole(WindowsIdentity.GetCurrent());
        }
    }
}
