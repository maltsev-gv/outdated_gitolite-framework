using System;
using System.Runtime.InteropServices;

namespace Resto.Framework.Common
{

    public class DisablePathRedirection : IDisposable
    {
        public DisablePathRedirection(bool autoEnable)
        {
            this.autoEnable = autoEnable;
            disableRedirection = Environment.Is64BitOperatingSystem && !Environment.Is64BitProcess;
            if (disableRedirection)
                DisableWow64FsRedirection(out oldValRedirect);
        }

        public void Dispose()
        {
            if (autoEnable && disableRedirection)
                RevertPathRedirection();
        }

        public void RevertPathRedirection()
        {
            if (disableRedirection)
                RevertWow64FsRedirection(oldValRedirect);
        }

        [DllImport("Kernel32.Dll", EntryPoint = "Wow64DisableWow64FsRedirection")]
        private static extern bool DisableWow64FsRedirection(out IntPtr oldValue);

        [DllImport("Kernel32.Dll", EntryPoint = "Wow64RevertWow64FsRedirection")]
        private static extern bool RevertWow64FsRedirection(IntPtr oldValue);

        private readonly bool autoEnable;
        private IntPtr oldValRedirect;
        private readonly bool disableRedirection;
    };

}
