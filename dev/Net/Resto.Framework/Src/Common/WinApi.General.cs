using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Interop;
using Microsoft.Win32.SafeHandles;

namespace Resto.Framework.Common
{
    public static partial class WinApi
    {
        #region Const

        public const int WM_NULL = 0x00;
        public const int WM_TIMER = 0x0113;
        public const int WM_KEYFIRST = 0x0100;
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_KEYUP = 0x0101;
        public const int WM_CHAR = 0x0102;
        public const int WM_KEYLAST = 0x0109;
        public const int WM_INPUT = 0x00FF;
        public const int WM_DEVICE_CHANGE = 0x0219;

        public const uint FileFlagOverlapped = 0x40000000;
        public const int ErrorIoPending = 997;
        public const uint WaitObject0 = 0x00000000;
        public const uint WaitTimeout = 0x00000102;
        private const uint FormatMessageAllocateBuffer = 0x00000100;
        private const uint FormatMessageIgnoreInserts = 0x00000200;
        private const uint FormatMessageFromSystem = 0x00001000;
        private const uint FormatMessageArgumentArray = 0x00002000;
        private const uint FormatMessageFromHModule = 0x00000800;
        private const uint FormatMessageFromString = 0x00000400;

        #endregion

        #region Struct

        /// <summary>
        /// Defines information for the raw input devices.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public struct RawInputDevice
        {
            /// <summary>
            /// Top level collection Usage page for the raw input device.
            /// </summary>
            public ushort UsagePage;

            /// <summary>
            /// Top level collection Usage for the raw input device.
            /// </summary>
            public HidUsage Usage;

            /// <summary>
            /// Mode flag that specifies how to interpret the information provided by <see cref="UsagePage"/>UsagePage and <see cref="Usage"/>
            /// </summary>
            public RawInputDeviceFlags Flags;

            /// <summary>
            /// A handle to the target window.
            /// </summary>
            public IntPtr Target;
        }

        /// <summary>
        /// Contains information about a raw input device.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public struct RawInputDeviceList
        {
            /// <summary>
            /// A handle to the raw input device.
            /// </summary>
            public IntPtr Device;

            /// <summary>
            /// The type of device.
            /// </summary>
            public RawInputDeviceType Type;
        }

        /// <summary>
        /// The raw input data.
        /// </summary>
        [StructLayout(LayoutKind.Explicit)]
        public struct RawData
        {
            /// <summary>
            /// If the data comes from a mouse, this is the raw input data.
            /// </summary>
            [FieldOffset(0)] public RawMouse Mouse;

            /// <summary>
            /// If the data comes from a keyboard, this is the raw input data.
            /// </summary>
            [FieldOffset(0)] public RawKeyboard Keyboard;

            /// <summary>
            /// If the data comes from an HID, this is the raw input data.
            /// </summary>
            [FieldOffset(0)] public RawHid Hid;
        }

        /// <summary>
        /// Contains the raw input from a device.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public struct RawInput
        {
            /// <summary>
            /// Header information that is part of the raw input data.
            /// </summary>
            public RawInputHeader Header;

            /// <summary>
            /// The raw input data.
            /// </summary>
            public RawData Data;
        }

        /// <summary>
        /// Contains the header information that is part of the raw input data.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public struct RawInputHeader
        {
            /// <summary>
            /// The type of raw input.
            /// </summary>
            public RawInputDeviceType Type;

            /// <summary>
            /// The size, in bytes, of the entire input packet of data.
            /// </summary>
            public uint Size;

            /// <summary>
            /// A handle to the device generating the raw input data.
            /// </summary>
            public IntPtr Device;

            /// <summary>
            /// The value passed in the wParam parameter of the WM_INPUT message.
            /// </summary>
            public IntPtr wParam;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RawHid
        {
            public uint SizeHid;
            public uint Count;
            public byte RawData;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct RawMouse
        {
            [FieldOffset(0)] public ushort Flags;
            [FieldOffset(4)] public uint Buttons;
            [FieldOffset(4)] public ushort ButtonFlags;
            [FieldOffset(6)] public ushort ButtonData;
            [FieldOffset(8)] public uint RawButtons;
            [FieldOffset(12)] public int LastX;
            [FieldOffset(16)] public int LastY;
            [FieldOffset(20)] public uint ExtraInformation;
        }

        /// <summary>
        /// Contains information about the state of the keyboard.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public struct RawKeyboard
        {
            /// <summary>
            /// The scan code from the key depression.
            /// </summary>
            public ushort MakeCode;

            /// <summary>
            /// Flags for scan code information.
            /// </summary>
            public RawInputScanCodeFlags Flags;

            /// <summary>
            /// Reserved; must be zero.
            /// </summary>
            public ushort Reserved;

            /// <summary>
            /// Windows message compatible virtual-key code.
            /// </summary>
            public ushort VKey;

            /// <summary>
            /// The corresponding window message
            /// </summary>
            public uint Message;

            /// <summary>
            /// The device-specific additional information for the event.
            /// </summary>
            public uint ExtraInformation;
        }

        #endregion

        #region Enum

        /// <summary>
        /// Mode flag that specifies how to interpret the information provided by usUsagePage and usUsage
        /// </summary>
        [Flags]
        public enum RawInputDeviceFlags : uint
        {
            /// <summary>
            /// Enables the caller to receive the input even when the caller is not in the foreground. 
            /// </summary>
            RidevInputsink = 0x00000100,
        }

        /// <summary>
        /// Flags for scan code information
        /// </summary>
        [Flags]
        public enum RawInputScanCodeFlags : ushort
        {
            /// <summary>
            /// The key is up.
            /// </summary>
            RiKeyBreak = 1,

            /// <summary>
            /// This is the left version of the key.
            /// </summary>
            RiKeyE0 = 2,
        }

        /// <summary>
        /// Specifies what data will be returned 
        /// </summary>
        public enum RawInputDeviceInfo : uint
        {
            /// <summary>
            /// String that contains the device name will be returned
            /// </summary>
            RidiDeviceName = 0x20000007,
        }

        /// <summary>
        /// The command flag
        /// </summary>
        public enum RawInputCommand : uint
        {
            /// <summary>
            /// Get the raw data from the RAWINPUT structure.
            /// </summary>
            RidInput = 0x10000003,
        }

        /// <summary>
        /// The type of device.
        /// </summary>
        [Flags]
        public enum RawInputDeviceType
        {
            /// <summary>
            /// The device is a keyboard.
            /// </summary>
            RimTypekeyboard = 1,

            /// <summary>
            /// The device is an HID that is not a keyboard and not a mouse.
            /// </summary>
            RimTypeHid = 2,
        }

        public enum MapType : uint
        {
            VkToVsc = 0x00,
            VscToVk = 0x01,
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1034:NestedTypesShouldNotBeVisible")]
        public enum Keys
        {

            VkShift = 0x10,
            VkControl = 0x11,
            VkReturn = 0x0D,
            VkOemPlus = 0xBB,
            VkOemComma = 0xBC,
            VkOemPeriod = 0xBE,
            VkOem2 = 0xBF,
        }

        public enum ScanCodes : ushort
        {
            LeftShift = 0x2A,
            RightShift = 0x36,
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

        /// <summary>
        /// Top level collection Usage page for the raw input device.
        /// </summary>
        public enum HidUsagePage : ushort
        {
            GenericDesktopPage = 0x01,
        }

        /// <summary>
        /// Top level collection Usage for the raw input device.
        /// </summary>
        public enum HidUsage : ushort
        {
            Keyboard = 0x06
        }

        #endregion

        #region Private Methods

        [DllImport("Kernel32.dll", SetLastError = true)]
        private static extern uint FormatMessage(uint flags, IntPtr source, uint messageId, uint languageId,
            ref IntPtr buffer, uint size, IntPtr arguments);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr LocalFree(IntPtr handle);

        #endregion

        #region Methods

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern SafeFileHandle CreateFile(
            string fileName,
            FileAccess desiredAccess,
            FileShare shareMode,
            IntPtr securityAttributes,
            FileMode creationDisposition,
            uint flags,
            IntPtr templateFile);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool WriteFile(
            IntPtr fileHandle,
            byte[] buffer,
            uint numberOfBytesToWrite,
            out uint numberOfBytesWritten,
            [In] ref NativeOverlapped lpOverlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr CreateEvent(IntPtr eventAttributes, bool manualReset, bool initialState, string name);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CancelIo(IntPtr fileHandle);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern UInt32 WaitForSingleObject(IntPtr eventHandle, UInt32 timeout);

        public static string GetLastErrorMessage()
        {
            var lastError = Marshal.GetLastWin32Error();
            var buffer = IntPtr.Zero;

            var length = FormatMessage(
                FormatMessageAllocateBuffer | FormatMessageFromSystem | FormatMessageIgnoreInserts,
                IntPtr.Zero,
                (uint)lastError,
                0, // Default language
                ref buffer,
                0,
                IntPtr.Zero);

            if (length == 0)
                return string.Empty;

            var result = Marshal.PtrToStringAnsi(buffer);
            LocalFree(buffer);
            return result;
        }

        [DllImport("advapi32.dll", SetLastError = true, EntryPoint = "LogonUserW", CharSet = CharSet.Unicode)]
        public static extern bool LogonUser(
            string userName,
            string domain,
            [MarshalAs(UnmanagedType.SysInt)] IntPtr password,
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

        [ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success),
         DllImport("kernel32.dll", SetLastError = true)]
        internal static extern void ZeroMemory(IntPtr handle, uint length);

        [DllImport("user32.dll", EntryPoint = "SetTimer")]
        public static extern IntPtr SetTimer(IntPtr hwnd, IntPtr idEvent, UInt32 elapse, IntPtr proc);

        [DllImport("user32.dll", EntryPoint = "KillTimer")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool KillTimer(IntPtr hwnd, IntPtr idEvent);

        [DllImport("user32.dll", EntryPoint = "PostMessageW")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool PostMessage(IntPtr hwnd, Int32 msg, IntPtr wParam, IntPtr lParam);

        [SuppressMessage("Microsoft.Design", "CA1045:DoNotPassTypesByReference", MessageId = "0#")]
        [DllImport("user32.dll", EntryPoint = "TranslateMessage")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool TranslateMessage(ref MSG msg);

        [SuppressMessage("Microsoft.Design", "CA1045:DoNotPassTypesByReference", MessageId = "0#")]
        [DllImport("user32.dll", EntryPoint = "DispatchMessageW")]
        public static extern IntPtr DispatchMessage(ref MSG msg);

        [DllImport("user32.dll", EntryPoint = "GetKeyboardState")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetKeyboardState(byte[] state);

        [DllImport("user32.dll", EntryPoint = "SetKeyboardState")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetKeyboardState(byte[] state);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern uint MapVirtualKey(uint uCode, MapType uMapType);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern uint MapVirtualKeyEx(uint uCode, MapType uMapType, IntPtr layoutId);

        [DllImport("user32.dll")]
        public static extern short VkKeyScan(char ch);

        [DllImport("user32.dll")]
        public static extern int ToUnicodeEx(uint virtualKey, uint scanCode, byte[] keyStates,
                                             [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder buffer, int bufferSize,
                                             uint flags, IntPtr keyboardLayoutId);

        [DllImport("User32.dll", SetLastError = true)]
        public static extern bool RegisterRawInputDevices(RawInputDevice[] rawInputDevices, uint numDevices, uint size);

        [DllImport("User32.dll", SetLastError = true)]
        public static extern uint GetRawInputDeviceList([Out] RawInputDeviceList[] rawInputDeviceList,
                                                        ref uint numberDevices, uint size);

        [DllImport("User32.dll", SetLastError = true)]
        public static extern uint GetRawInputDeviceInfo(IntPtr device, RawInputDeviceInfo command,
                                                        [In, Out] StringBuilder data, ref uint size);

        [DllImport("User32.dll", SetLastError = true)]
        public static extern int GetRawInputData(IntPtr rawInput, RawInputCommand command, [Out] out RawInput buffer,
                                                 [In, Out] ref int size, int sizeHeader);

        #endregion
    }
}