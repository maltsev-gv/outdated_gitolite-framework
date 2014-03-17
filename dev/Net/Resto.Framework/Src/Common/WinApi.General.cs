using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Interop;

namespace Resto.Framework.Common
{
    public static partial class WinApi
    {
        public const int WM_TIMER = 0x0113;
        public const int WM_KEYFIRST = 0x0100;
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_KEYUP = 0x0101;
        public const int WM_CHAR = 0x0102;
        public const int WM_SYSKEYDOWN = 0x0104;
        public const int WM_SYSKEYUP = 0x0105;
        public const int WM_KEYLAST = 0x0109;
        public const int WM_MOUSEFIRST = 0x0200;
        public const int WM_MOUSELAST = 0x020E;
        public const int WM_SETCURSOR = 0x0020;

        public enum MapType : uint
        {
            VkToVsc = 0x00,
            VscToVk = 0x01,
            VkToChar = 0x02,
            VscToVkEx = 0x03,
            VkToVscEx = 0x04
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1034:NestedTypesShouldNotBeVisible")]
        public static class KEYS
        {
            public const int VK_RETURN = 0x0D;
            public const int VK_SHIFT = 0x10;
            public const int VK_CONTROL = 0x11;
            public const int VK_OEM_1 = 0xBA;
            public const int VK_OEM_2 = 0xBF;
            public const int VK_OEM_3 = 0xC0;
            public const int VK_OEM_COMMA = 0xBC;
            public const int VK_OEM_PERIOD = 0xBE;  // '.' на клавиатуре
            public const int VK_DECIMAL = 0x6E;     // '.' на цифровой клавиатуре
            public const int VK_F12 = 0x7B;
            public const int VK_OEM_PLUS = 0xBB; //+
        }

        public enum LogonType
        {
            /// <summary>
            /// This logon type is intended for users who will be interactively using the computer, such as a user being logged on  
            /// by a terminal server, remote shell, or similar process.
            /// This logon type has the additional expense of caching logon information for disconnected operations;
            /// therefore, it is inappropriate for some client/server applications,
            /// such as a mail server.
            /// </summary>
            Logon32LogonInteractive = 2,

            /// <summary>
            /// This logon type is intended for high performance servers to authenticate plaintext passwords.
            /// The LogonUser function does not cache credentials for this logon type.
            /// </summary>
            Logon32LogonNetwork = 3,

            /// <summary>
            /// This logon type is intended for batch servers, where processes may be executing on behalf of a user without
            /// their direct intervention. This type is also for higher performance servers that process many plaintext
            /// authentication attempts at a time, such as mail or Web servers.
            /// The LogonUser function does not cache credentials for this logon type.
            /// </summary>
            Logon32LogonBatch = 4,

            /// <summary>
            /// Indicates a service-type logon. The account provided must have the service privilege enabled.
            /// </summary>
            Logon32LogonService = 5,

            /// <summary>
            /// This logon type is for GINA DLLs that log on users who will be interactively using the computer.
            /// This logon type can generate a unique audit record that shows when the workstation was unlocked.
            /// </summary>
            Logon32LogonUnlock = 7,

            /// <summary>
            /// This logon type preserves the name and password in the authentication package, which allows the server to make
            /// connections to other network servers while impersonating the client. A server can accept plaintext credentials
            /// from a client, call LogonUser, verify that the user can access the system across the network, and still
            /// communicate with other servers.
            /// NOTE: Windows NT:  This value is not supported.
            /// </summary>
            Logon32LogonNetworkCleartext = 8,

            /// <summary>
            /// This logon type allows the caller to clone its current token and specify new credentials for outbound connections.
            /// The new logon session has the same local identifier but uses different credentials for other network connections.
            /// NOTE: This logon type is supported only by the LOGON32_PROVIDER_WINNT50 logon provider.
            /// NOTE: Windows NT:  This value is not supported.
            /// </summary>
            Logon32LogonNewCredentials = 9,
        }

        public enum LogonProvider
        {
            /// <summary>
            /// Use the standard logon provider for the system.
            /// The default security provider is negotiate, unless you pass NULL for the domain name and the user name
            /// is not in UPN format. In this case, the default provider is NTLM.
            /// NOTE: Windows 2000/NT:   The default security provider is NTLM.
            /// </summary>
            Logon32ProviderDefault = 0,
        }

        [DllImport("advapi32.dll", SetLastError = true, EntryPoint = "LogonUserW", CharSet = CharSet.Unicode)]
        public static extern bool LogonUser(
            string userName,
            string domain,
            [MarshalAs(UnmanagedType.SysInt)]
            IntPtr password,
            LogonType logonType,
            LogonProvider logonProvider,
            out IntPtr token);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CloseHandle(IntPtr hObject);

        [DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        public static extern bool SetDllDirectory(string pathName);

        [ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success), DllImport("kernel32.dll", SetLastError = true)]
        internal static extern void ZeroMemory(IntPtr handle, uint length);

        [DllImport("user32.dll", EntryPoint = "SetTimer")]
        public static extern IntPtr SetTimer(IntPtr hwnd, IntPtr idEvent, UInt32 elapse, IntPtr proc);

        [DllImport("user32.dll", EntryPoint = "KillTimer")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool KillTimer(IntPtr hwnd, IntPtr idEvent);

        [DllImport("user32.dll", EntryPoint = "PostMessageW")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool PostMessage(IntPtr hwnd, Int32 msg, IntPtr wParam, IntPtr lParam);

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1045:DoNotPassTypesByReference", MessageId = "0#")]
        [DllImport("user32.dll", EntryPoint = "TranslateMessage")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool TranslateMessage(ref MSG msg);

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1045:DoNotPassTypesByReference", MessageId = "0#")]
        [DllImport("user32.dll", EntryPoint = "DispatchMessageW")]
        public static extern IntPtr DispatchMessage(ref MSG msg);

        [DllImport("user32.dll", EntryPoint = "GetKeyboardState")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetKeyboardState(byte[] state);

        [DllImport("user32.dll", EntryPoint = "SetKeyboardState")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetKeyboardState(byte[] state);

        /// <summary>
        /// Translates (maps) a virtual-key code into a scan code or character value, or translates a scan code into a virtual-key code.
        /// </summary>
        /// <param name="uCode">The virtual key code or scan code for a key. How this value is interpreted depends on the value of the <paramref name="uMapType"/> parameter.</param>
        /// <param name="uMapType">The translation to be performed. The value of this parameter depends on the value of the <paramref name="uCode"/> parameter.</param>
        /// <remarks>To specify a handle to the keyboard layout to use for translating the specified code, use the <see cref="MapVirtualKeyEx"/>.</remarks>
        /// <returns>
        /// The return value is either a scan code, a virtual-key code, or a character value, depending on the value of <paramref name="uCode"/> and <paramref name="uMapType"/>. 
        /// If there is no translation, the return value is zero.
        /// </returns>
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern uint MapVirtualKey(uint uCode, MapType uMapType);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern uint MapVirtualKeyEx(uint uCode, MapType uMapType, IntPtr layoutId);

        [DllImport("user32.dll")]
        public static extern short VkKeyScan(char ch);

        /// <summary>
        /// Translates the specified virtual-key code and keyboard state to the corresponding Unicode character or characters.
        /// </summary>
        /// <param name="virtualKey">The virtual-key code to be translated.</param>
        /// <param name="scanCode">The hardware scan code of the key to be translated. The high-order bit of this value is set if the key is up.</param>
        /// <param name="keyStates">A pointer to a 256-byte array that contains the current keyboard state.
        /// Each element (byte) in the array contains the state of one key. If the high-order bit of a byte is set, the key is down.</param>
        /// <param name="buffer">The buffer that receives the translated Unicode character or characters.
        /// However, this buffer may be returned without being null-terminated even though the variable name suggests that it is null-terminated.</param>
        /// <param name="bufferSize">The size, in characters, of the buffer pointed to by the <paramref name="buffer"/>.</param>
        /// <param name="flags">The behavior of the function. If bit 0 is set, a menu is active. Bits 1 through 31 are reserved.</param>
        /// <param name="keyboardLayoutId">The input locale identifier used to translate the specified code.</param>
        [DllImport("user32.dll")]
        public static extern int ToUnicodeEx(uint virtualKey, uint scanCode, byte[] keyStates,
            [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder buffer, int bufferSize, uint flags, IntPtr keyboardLayoutId);
    }
}
