using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Resto.Framework.Common;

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

       #endregion
    }
}