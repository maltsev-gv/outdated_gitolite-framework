using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Resto.Framework.Properties;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Вспомогательный класс, следящий за изменениями состояния Removable-устройств
    /// </summary>
    public sealed class RemovableDeviceHelper : NativeWindow, IDisposable
    {
        #region Fields / Properties
        
        // Список зарегистрированных получателей сообщений об изменении состояния устройств
        private readonly List<IRemovableDeviceListener> listeners = new List<IRemovableDeviceListener>();
        // внутренний логгер
        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(RemovableDeviceHelper));
        #endregion

        #region Конструкторы, деструкторы, реализация IDisposable
        
        // признак того, что очистка была вызвана ранее
        private bool disposed;

        /// <summary>
        /// Конструктор инстанса
        /// </summary>
        public RemovableDeviceHelper()
        {
            // создаем хэндл для NativeWindow
            CreateHandle(new CreateParams());
        }

        /// <summary>
        /// Деструктор
        /// </summary>
        ~RemovableDeviceHelper()
        {
            // вызываем Dispose c признаком уничтожения сборщиком мусора
            Dispose(false);
        }

        /// <summary>
        /// Освобождение ресурсов
        /// </summary>
        public void Dispose()
        {
            if (!disposed)
            {
                Dispose(true);
                GC.SuppressFinalize(this);
                disposed = true;
            }
        }

        /// <summary>
        /// Освобождение ресурсов
        /// </summary>
        /// <param name="disposing">true - метод вызван из кода / false - метод вызыван сборщиком мусора</param>
        private void Dispose(bool disposing)
        {
            lock (this)
            {
                if (disposing)
                {
                    if (!disposed)
                    {
                        listeners.Clear();
                        ReleaseHandle();
                    }
                }
            }
        }

        #endregion

        #region Работа с зарегистрированными слушателями

        /// <summary>
        /// Зарегистрировать объект для слежения об изменении состояния Removable-устройств
        /// </summary>
        /// <param name="listener">Интерфейс IRemovableDeviceListener объекта</param>
        public void AddListener(IRemovableDeviceListener listener)
        {
            if (listener == null)
            {
                throw new RestoException("Listener must be defined.");
            }
            if (listeners.Contains(listener))
            {
                return;
            }
            listeners.Add(listener);
        }

        /// <summary>
        /// Отменить регистрацию объекта
        /// </summary>
        /// <param name="listener">Интерфейс IRemovableDeviceListener объекта</param>
        public void RemoveListener(IRemovableDeviceListener listener)
        {
            if (listeners.Contains(listener))
            {
                listeners.Remove(listener);
            }
        }

        /// <summary>
        /// Уведомить всех зарегистрированных слушателей об изменении состояния устройства.
        /// В случае извлечения, событие может приходить о не-Removable устройствах. В этом случае
        /// вызывающий код должен использовать ранее сохраненную информация (например, о букве диска) 
        /// </summary>
        /// <param name="eventType">Тип события</param>
        /// <param name="rootPath">Путь к устройству (буква диска)</param>
        private void NotifyListeners(DeviceEventType eventType, string rootPath)
        {
            // если тип события не указан - ничего не делаем
            if (eventType == DeviceEventType.Unknown)
            {
                return;
            }
            // поочередно оповещаем всех слушателей
            foreach (IRemovableDeviceListener listener in listeners)
            {
                try
                {
                    listener.OnDeviceChanged(eventType, rootPath);
                }
                catch (Exception e)
                {
                    // исключения протоколируем
                    logWrapper.Log.Error(e);
                }
            }
        }

        #endregion

        #region Константы и прототипы используемых функций из Win32 API
        public static class Win32Native
        {
            #region WM_ consts
            public const int WM_DEVICECHANGE = 0x0219;
            public const int BROADCAST_QUERY_DENY = 0x424D5144;
            #endregion

            #region DBT_ consts
            // A request to change the current configuration (dock or undock) has been canceled.
            public const int DBT_CONFIGCHANGECANCELED = 0x0019;
            // The current configuration has changed, due to a dock or undock
            public const int DBT_CONFIGCHANGED = 0x0018;
            // A custom event has occurred
            public const int DBT_CUSTOMEVENT = 0x8006;
            // Permission is requested to remove a device or piece of media. Any application can deny this request and cancel the removal
            public const int DBT_DEVICEQUERYREMOVE = 0x8001;
            // A request to remove a device or piece of media has been canceled.
            public const int DBT_DEVICEQUERYREMOVEFAILED = 0x8002;
            // A device or piece of media is about to be removed. Cannot be denied
            public const int DBT_DEVICEREMOVEPENDING = 0x8003;
            // A device-specific event has occurred
            public const int DBT_DEVICETYPESPECIFIC = 0x8005;
            // A device has been added to or removed from the system
            public const int DBT_DEVNODES_CHANGED = 0x0007;
            // Permission is requested to change the current configuration (dock or undock)
            public const int DBT_QUERYCHANGECONFIG = 0x0017;
            // The meaning of this message is user-defined
            public const int DBT_USERDEFINED = 0xFFFF;
            // A device or piece of media has been inserted and is now available
            public const int DBT_DEVICEARRIVAL = 0x8000;
            // A device or piece of media has been removed
            public const int DBT_DEVICEREMOVECOMPLETE = 0x8004;

            // oem-defined device type
            public const int DBT_DEVTYP_OEM = 0x00000000;
            // devnode number
            public const int DBT_DEVTYP_DEVNODE = 0x00000001;
            // logical volume
            public const int DBT_DEVTYP_VOLUME = 0x00000002;
            // serial, parallel
            public const int DBT_DEVTYP_PORT = 0x00000003;
            // network resource
            public const int DBT_DEVTYP_NET = 0x00000004;

            // media comings and goings
            public const int DBTF_MEDIA = 0x0001;
            // network volume
            public const int DBTF_NET = 0x0002;

            #endregion

            #region Structures
            [StructLayout(LayoutKind.Sequential)]
            public struct DEV_BROADCAST_HEADER
            {
                internal int dbcv_size;
                internal int dbcv_devicetype;
                internal int dbcv_reserved;
            }

            [StructLayout(LayoutKind.Sequential)]
            public struct DEV_BROADCAST_VOLUME
            {
                internal int dbcv_size;
                internal int dbcv_devicetype;
                internal int dbcv_reserved;
                internal int dbcv_unitmask;
                internal int dbcv_flags;
            }
            #endregion

            #region Methods
            
            /// <summary>
            /// Получить буквы дисков, ассоциированных с устройством 
            /// из битовой маски DEV_BROADCAST_VOLUME.dbcv_unitmask
            /// </summary>
            /// <param name="unitMask">маска</param>
            /// <returns>массив строк с буквами дисков</returns>
            public static string[] GetDrivePaths(int unitMask)
            {
                StringBuilder sbPaths = new StringBuilder(100);
                int nVol = 0;
                if (unitMask > 0)
                {
                    while (unitMask != 0)
                    {
                        if ((unitMask & 1) != 0)
                        {
                            sbPaths.Append((char) (65 + nVol));
                            sbPaths.Append(":\\|");
                        }
                        unitMask >>= 1;
                        nVol++;
                    }
                    sbPaths.Length -= 1;
                }
                return sbPaths.ToString().Split('|');
            }

            /// <summary>
            /// Определить, является ли устройство Removable (Flash, HID и т.п.)
            /// </summary>
            /// <param name="headerPtr">неотмаршалированный указатель на структуру DEV_BROADCAST_HEADER</param>
            /// <param name="rootPath">буква диска</param>
            /// <returns>true/false</returns>
            internal static bool IsRemovableDevice(IntPtr headerPtr, out string rootPath)
            {
                rootPath = null;
                // получаем из указателя обобщенную структуру DEV_BROADCAST_HEADER
                DEV_BROADCAST_HEADER commonHeader =
                    (DEV_BROADCAST_HEADER)Marshal.PtrToStructure(
                        headerPtr, typeof(DEV_BROADCAST_HEADER));
                // устройство доджно быть логическим томом (Volume)
                if (commonHeader.dbcv_devicetype != DBT_DEVTYP_VOLUME)
                    return false;
                // получаем из указателя структуру DEV_BROADCAST_VOLUME
                // (выполняется двойной маршалинг одного и того же укзателя, в принципе, 
                // можно получить только интересующие поля, но так более масштабируемо)
                DEV_BROADCAST_VOLUME volumeHeader =
                    (DEV_BROADCAST_VOLUME) Marshal.PtrToStructure(
                        headerPtr, typeof(DEV_BROADCAST_VOLUME));
                // устройство должно быть локальным
                if ((volumeHeader.dbcv_flags & DBTF_MEDIA) != 0)
                    return false;
                // получаем букву диска
                rootPath = GetDrivePaths(volumeHeader.dbcv_unitmask)[0];
                // получаем дополнительную информацию об устройстве
                DriveInfo di = new DriveInfo(rootPath);
                // Устройство должно быть Removable или уже быть извлечено.
                // На этом шаге отсеиваются различные виртуальные CD-ROМы и т.п.
                return (di.DriveType == DriveType.Removable) || (di.DriveType == DriveType.NoRootDirectory);
            }
            #endregion

        }

        public static class SetupAPI
        {
            [DllImport("hid.dll", SetLastError=true)]
            public static extern void HidD_GetHidGuid(ref Guid lpHidGuid);
                 
            [DllImport("setupapi.dll", SetLastError=true)]
            public static extern  unsafe int SetupDiGetClassDevs(
                ref Guid lpGuid, int* Enumerator, int* hwndParent, ClassDevsFlags Flags);

            [DllImport("setupapi.dll", SetLastError=true)]
            public static extern  unsafe int SetupDiGetClassDevs(
                int* guid, int* Enumerator, int* hwndParent, ClassDevsFlags Flags);

            [StructLayout(LayoutKind.Sequential)]
            public struct SP_DEVINFO_DATA
            {
                public int  cbSize;
                public Guid ClassGuid;
                public int  DevInst;
                public int  Reserved;
            }

            [DllImport("setupapi.dll", SetLastError=true)]
            public static extern int SetupDiEnumDeviceInfo(
                int DeviceInfoSet, int Index, ref SP_DEVINFO_DATA DeviceInfoData);

            [Flags]
            public enum ClassDevsFlags
            {
                DIGCF_DEFAULT                   = 0x00000001,
                DIGCF_PRESENT                   = 0x00000002,
                DIGCF_ALLCLASSES                = 0x00000004,
                DIGCF_PROFILE                   = 0x00000008,
                DIGCF_DEVICEINTERFACE   = 0x00000010,
            }
                // Device interface data
            [StructLayout(LayoutKind.Sequential)]
            public struct SP_DEVICE_INTERFACE_DATA 
            {
                public int cbSize;
                public Guid InterfaceClassGuid;
                public int Flags;
                public int Reserved;
            }

            // Device interface detail data
            [StructLayout(LayoutKind.Sequential, CharSet= CharSet.Ansi)]
            public struct SP_DEVICE_INTERFACE_DETAIL_DATA
            {
                public int  cbSize;
                [MarshalAs(UnmanagedType.ByValTStr, SizeConst= 256)]
                public string DevicePath;
            }

            [DllImport("setupapi.dll", SetLastError=true)]
            public static extern  int SetupDiEnumDeviceInterfaces(
                int DeviceInfoSet, int DeviceInfoData, ref Guid lpHidGuid, int MemberIndex,
                ref SP_DEVICE_INTERFACE_DATA lpDeviceInterfaceData);

            [DllImport("setupapi.dll", SetLastError=true)]
            public static extern  int SetupDiGetDeviceInterfaceDetail(
                int DeviceInfoSet, ref SP_DEVICE_INTERFACE_DATA lpDeviceInterfaceData,
                IntPtr aPtr, int detailSize, ref int requiredSize, ref SP_DEVINFO_DATA deviceInfoData);

            [DllImport("setupapi.dll", SetLastError=true)]
            public static extern int SetupDiGetDeviceInterfaceDetail(
                int DeviceInfoSet, ref SP_DEVICE_INTERFACE_DATA lpDeviceInterfaceData,
                ref SP_DEVICE_INTERFACE_DETAIL_DATA myPSP_DEVICE_INTERFACE_DETAIL_DATA,
                int detailSize, ref int requiredSize, ref SP_DEVINFO_DATA deviceInfoData);

            public enum RegPropertyType
            {
                SPDRP_DEVICEDESC = (0x00000000),  // DeviceDesc (R/W)
                SPDRP_HARDWAREID = (0x00000001),  // HardwareID (R/W)
                SPDRP_COMPATIBLEIDS = (0x00000002),  // CompatibleIDs (R/W)
                SPDRP_UNUSED0 = (0x00000003),  // unused
                SPDRP_SERVICE = (0x00000004),  // Service (R/W)
                SPDRP_UNUSED1 = (0x00000005),  // unused
                SPDRP_UNUSED2 = (0x00000006),  // unused
                SPDRP_CLASS = (0x00000007),  // Class (R--tied to ClassGUID)
                SPDRP_CLASSGUID = (0x00000008),  // ClassGUID (R/W)
                SPDRP_DRIVER = (0x00000009),  // Driver (R/W)
                SPDRP_CONFIGFLAGS = (0x0000000A),  // ConfigFlags (R/W)
                SPDRP_MFG = (0x0000000B),  // Mfg (R/W)
                SPDRP_FRIENDLYNAME = (0x0000000C),  // FriendlyName (R/W)
                SPDRP_LOCATION_INFORMATION = (0x0000000D),  // LocationInformation (R/W)
                SPDRP_PHYSICAL_DEVICE_OBJECT_NAME = (0x0000000E),  // PhysicalDeviceObjectName (R)
                SPDRP_CAPABILITIES = (0x0000000F),  // Capabilities (R)
                SPDRP_UI_NUMBER = (0x00000010),  // UiNumber (R)
                SPDRP_UPPERFILTERS = (0x00000011),  // UpperFilters (R/W)
                SPDRP_LOWERFILTERS = (0x00000012),  // LowerFilters (R/W)
                SPDRP_BUSTYPEGUID = (0x00000013),  // BusTypeGUID (R)
                SPDRP_LEGACYBUSTYPE = (0x00000014),  // LegacyBusType (R)
                SPDRP_BUSNUMBER = (0x00000015),  // BusNumber (R)
                SPDRP_ENUMERATOR_NAME = (0x00000016),  // Enumerator Name (R)
                SPDRP_SECURITY = (0x00000017),  // Security (R/W, binary form)
                SPDRP_SECURITY_SDS = (0x00000018),  // Security (W, SDS form)
                SPDRP_DEVTYPE = (0x00000019),  // Device Type (R/W)
                SPDRP_EXCLUSIVE = (0x0000001A),  // Device is exclusive-access (R/W)
                SPDRP_CHARACTERISTICS = (0x0000001B),  // Device Characteristics (R/W)
                SPDRP_ADDRESS = (0x0000001C),  // Device Address (R)
                SPDRP_UI_NUMBER_DESC_FORMAT = (0X0000001D),  // UiNumberDescFormat (R/W)
                SPDRP_DEVICE_POWER_DATA = (0x0000001E),  // Device Power Data (R)
                SPDRP_REMOVAL_POLICY = (0x0000001F),  // Removal Policy (R)
                SPDRP_REMOVAL_POLICY_HW_DEFAULT = (0x00000020),  // Hardware Removal Policy (R)
                SPDRP_REMOVAL_POLICY_OVERRIDE = (0x00000021),  // Removal Policy Override (RW)
                SPDRP_INSTALL_STATE = (0x00000022),  // Device Install State (R)
                SPDRP_LOCATION_PATHS = (0x00000023)  // Device Location Paths (R)
            }

            [DllImport("setupapi.dll", SetLastError=true)]
            public  static extern unsafe int SetupDiGetDeviceRegistryProperty(
                int DeviceInfoSet, ref SP_DEVINFO_DATA DeviceInfoData, RegPropertyType Property, 
                int* PropertyRegDataType, int* PropertyBuffer, int PropertyBufferSize, 
                ref int RequiredSize);

            // Device interface detail data
            [StructLayout(LayoutKind.Sequential, CharSet= CharSet.Ansi)]
            public struct DATA_BUFFER
            {
                [MarshalAs(UnmanagedType.ByValTStr, SizeConst= 1024)]
                public string Buffer;
            }

            [DllImport("setupapi.dll", SetLastError=true)]
            public  static extern unsafe int SetupDiGetDeviceRegistryProperty(
                int DeviceInfoSet, ref SP_DEVINFO_DATA DeviceInfoData, RegPropertyType Property, 
                int* PropertyRegDataType, ref DATA_BUFFER PropertyBuffer, int PropertyBufferSize, 
                ref int RequiredSize);

            public const int DN_HAS_PROBLEM            = 0x0400;
            public const int CM_PROB_DISABLED          = 0x0016;
            public const int CM_PROB_HARDWARE_DISABLED = 0x001D;
            public const int DN_DISABLEABLE            = 0x2000;
            public const int DN_REMOVABLE              = 0x4000;

            [DllImport("setupapi.dll", SetLastError=true)]
            public static extern int CM_Get_DevNode_Status(
                ref int pulStatus, ref int pulProblemNumber, int DevInst, int ulFlags);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Перекрытая оконная процедура - в нее будут приходить сообщения 
        /// об изменении состояния устройств
        /// </summary>
        /// <param name="m">Оконное сообщение</param>
        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                // обрабатываем только сообщения об изменении состояния устройств
                case Win32Native.WM_DEVICECHANGE:
                    string rootPath = null;
                    // инициализируем тип события неопределенным значением
                    DeviceEventType eventType = DeviceEventType.Unknown;
                    switch (m.WParam.ToInt32())
                    {
                        // устройство добавлено и готово к работе
                        case Win32Native.DBT_DEVICEARRIVAL:
                            eventType = Win32Native.IsRemovableDevice(m.LParam, out rootPath) ? 
                                DeviceEventType.Added : DeviceEventType.Unknown;
                            break;
                        // устройство удалено из системы
                        case Win32Native.DBT_DEVICEREMOVECOMPLETE:
                            eventType = Win32Native.IsRemovableDevice(m.LParam, out rootPath) ?
                                DeviceEventType.Removed : DeviceEventType.Unknown;
                            break;
                    }
                    // нотифицируем всех слушателей о возникновении события
                    NotifyListeners(eventType, rootPath);
                    break;
            }
            base.WndProc(ref m);
        }

        #region Пока не используется
        /*
        public unsafe static string GetRegistryProperty(
            int PnPHandle, ref SetupAPI.SP_DEVINFO_DATA DeviceInfoData, SetupAPI.RegPropertyType Property)
        {
            int RequiredSize = 0;
            SetupAPI.DATA_BUFFER Buffer = new SetupAPI.DATA_BUFFER();
            SetupAPI.SetupDiGetDeviceRegistryProperty(
                PnPHandle, ref DeviceInfoData, Property, null, ref Buffer, 1024, ref RequiredSize);
            return Buffer.Buffer;
        }

        public static bool IsEnable(SetupAPI.SP_DEVINFO_DATA DevData)
        {
            int Status = 0;
            int Problem = 0;
            SetupAPI.CM_Get_DevNode_Status(ref Status, ref Problem, DevData.DevInst, 0);
            return !(((Status & SetupAPI.DN_HAS_PROBLEM) != 0) && 
                (Problem == SetupAPI.CM_PROB_DISABLED));
        }

        public static bool IsDisableable(SetupAPI.SP_DEVINFO_DATA DevData)
        {
            int Status = 0;
            int Problem = 0;
            SetupAPI.CM_Get_DevNode_Status(ref Status, ref Problem, DevData.DevInst, 0);
            return ((Status & SetupAPI.DN_DISABLEABLE) != 0) &&
                (Problem != SetupAPI.CM_PROB_HARDWARE_DISABLED);
        }

        public static bool IsRemovable(SetupAPI.SP_DEVINFO_DATA devData)
        {
            int status = 0;
            int problem = 0;
            SetupAPI.CM_Get_DevNode_Status(ref status, ref problem, devData.DevInst, 0);
            return ((status & SetupAPI.DN_REMOVABLE) != 0);
        }

        private static  Guid GUID_DEVINTERFACE_USB_DEVICE = new Guid("{A5DCBF10-6530-11D2-901F-00C04FB951ED}");

        private static bool IsWin32Platform()
        {
            return IntPtr.Size == 4;    
        }

        private static void GetDeviceDesc(StringBuilder desc, int pnpHandle, SetupAPI.SP_DEVINFO_DATA data)
        {
            foreach(SetupAPI.RegPropertyType prop in  Enum.GetValues(typeof(SetupAPI.RegPropertyType)))
            {
                desc.AppendLine(prop + ": " + GetRegistryProperty(pnpHandle, ref data, prop));
            }
        }

        public static unsafe string Test()
        {
            //Guid UsbGuid = new Guid("{36FC9E60-C465-11CF-8056-444553540000}");

            int PnPHandle = SetupAPI.SetupDiGetClassDevs(
                ref GUID_DEVINTERFACE_USB_DEVICE, null, null,
                SetupAPI.ClassDevsFlags.DIGCF_PRESENT | SetupAPI.ClassDevsFlags.DIGCF_DEVICEINTERFACE);

            int result = -1;
            int DeviceIndex = 0;
            StringBuilder sb = new StringBuilder();
            while (result != 0)
            {
                SetupAPI.SP_DEVINFO_DATA DeviceInfoData = new SetupAPI.SP_DEVINFO_DATA();
                DeviceInfoData.cbSize = Marshal.SizeOf(DeviceInfoData);

                SetupAPI.SP_DEVICE_INTERFACE_DATA interfaceData = new SetupAPI.SP_DEVICE_INTERFACE_DATA();
                interfaceData.cbSize = Marshal.SizeOf(interfaceData);

                SetupAPI.SP_DEVICE_INTERFACE_DETAIL_DATA detailData = new SetupAPI.SP_DEVICE_INTERFACE_DETAIL_DATA();
                detailData.cbSize = IsWin32Platform() ? 5 : 8;

                result = SetupAPI.SetupDiEnumDeviceInterfaces(PnPHandle, 0, ref GUID_DEVINTERFACE_USB_DEVICE, DeviceIndex,
                    ref interfaceData);

                if (result == 1)
                {
                    int bufferSize = 256;
                    int requiredSize = 0;
                    SetupAPI.SetupDiGetDeviceInterfaceDetail(
                        PnPHandle, ref interfaceData, ref detailData, bufferSize,
                        ref requiredSize, ref DeviceInfoData);

                    if (IsRemovable(DeviceInfoData))
                    {
                        GetDeviceDesc(sb, PnPHandle, DeviceInfoData);
                    }
                }
                DeviceIndex++;
            }
            Marshal.FreeHGlobal((IntPtr)PnPHandle);
            return sb.ToString();
        }
        */
        #endregion

        public sealed class DriveInfoEx
        {
            public string Name { get; private set; }
            public DirectoryInfo RootDirectory { get; private set; }
            public bool IsRestoDevice { get; private set; }
            public bool PluginRemoteResource { get; private set; }

            internal DriveInfoEx(DriveInfo info, bool isRestoDevice)
            {
                Name = info.Name;
                RootDirectory = info.RootDirectory;
                IsRestoDevice = isRestoDevice;
                PluginRemoteResource = false;
            }

            public DriveInfoEx(string name)
            {
                Name = name;
                PluginRemoteResource = true;
            }

            public override string ToString()
            {
                return Name;
            }
        }

        public static List<DriveInfoEx> GetRemovableDrives()
        {
            List<DriveInfoEx> result = new List<DriveInfoEx>();
            DriveInfo[] allDrives = DriveInfo.GetDrives();
            foreach (DriveInfo drive in allDrives)
            {
                if (drive.DriveType == DriveType.Removable)
                {
                    result.Add(new DriveInfoEx(drive, IsRestoDevice(drive.RootDirectory.Name)));
                }
            }
            return result;
        }

        public static List<DriveInfoEx> GetRestoDrives()
        {
            List<DriveInfoEx> result = new List<DriveInfoEx>();
            foreach (DriveInfoEx driveInfo in GetRemovableDrives())
            {
                if (IsRestoDevice(driveInfo.RootDirectory.Name))
                {
                    result.Add(driveInfo);
                }
            }
            return result;
        }

        public const string RESTO_FOLDER_NAME = "iiko";
        public static readonly string RESTO_CARRIER_NAME = Resources.RemovableDeviceHelperIikoCarrier;

        public static string GetRestoFolder(string rootPath)
        {
            return Path.Combine(rootPath, RESTO_FOLDER_NAME);
        }

        public static bool IsRestoDevice(string rootPath)
        {
            return Directory.Exists(GetRestoFolder(rootPath));
        }

        public static void CreateRestoDevice(string rootPath)
        {
            if (!IsRestoDevice(rootPath))
            {
                Directory.CreateDirectory(GetRestoFolder(rootPath));
            }
        }

        #endregion
    }
}