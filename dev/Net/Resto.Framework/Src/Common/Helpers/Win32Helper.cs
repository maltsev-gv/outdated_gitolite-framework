using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using Microsoft.Win32.SafeHandles;

namespace Resto.Framework.Common
{
    public static class Win32Helper
    {
        private const string KERNEL_OBJECT_NAME_PREFIX = "Global\\";

        public static string NormalizeKernelObjectName(string name)
        {
            if (!name.StartsWith(KERNEL_OBJECT_NAME_PREFIX))
            {
                return KERNEL_OBJECT_NAME_PREFIX + name;
            }
            return name;
        }

        [DllImport("kernel32.dll")]
        [SuppressUnmanagedCodeSecurity]
        private static extern SafeWaitHandle OpenMutex(uint dwDesiredAccess, bool bInheritHandle, string lpName);

        public static bool MutexExists(string mutexName)
        {
            using (SafeHandle mutexHandle = OpenMutex(
                (uint)MutexRights.Synchronize,
                false,
                NormalizeKernelObjectName(mutexName)))
            {
                return !mutexHandle.IsInvalid;
            }
        }

    }
}