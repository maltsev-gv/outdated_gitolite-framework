using System;
using System.Linq;
using System.Runtime.InteropServices;
using log4net;
using Microsoft.PointOfService;
using Microsoft.PointOfService.BaseServiceObjects;
using GemCard;
using Resto.Framework.Common;

namespace Resto.Framework.POS
{
    [ServiceObject(DeviceType.RFIDScanner, "PCSCSmartCardReader", "PCSCSmartCardReader", 0, 0)]
    public class PCSCSmartCardReader : RFIDScannerBase
    {
        /// <summary>
        /// Лог wrapper
        /// </summary>
        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(PCSCSmartCardReader));

        /// <summary>
        /// Лог
        /// </summary>
        private static ILog LOG { get { return logWrapper.Log; } }

        /// <summary>
        /// Идентификатор устройства в системе.
        /// </summary>
        private readonly string deviceName;

        /// <summary>
        /// Команда APDU для вычисления длины UID (уникального идентификатора)
        /// </summary>
        private static readonly APDUCommand CommandAPDUGetUIDLength =
            new APDUCommand(0xFF, 0xCA, 0x00, 0x00, null, 1);

        /// <summary>
        /// Объект для работы с устройством, поддерживающим интерфейс PS/SC (из Smart Card Framework for .NET).
        /// </summary>
        private readonly CardNative card = new CardNative();

        //private readonly List<RFIDTag> tags = new List<RFIDTag>();
        /// <summary>
        /// Последний считанный RFID-тег (содержит UID и пользовательские данные)
        /// </summary>
        private RFIDTag currentTag = new RFIDTag();

        /// <summary>
        /// Команда APDU для получения UID (уникального идентификатора)
        /// </summary>
        /// <param name="length">Длина UID</param>
        private static APDUCommand CommandAPDUGetUID(byte length)
        {
            return new APDUCommand(0xFF, 0xCA, 0x00, 0x00, null, length);
        }

        /// <summary>
        /// Создать сервис-объект POS для RFID-сканера
        /// </summary>
        public PCSCSmartCardReader(string deviceName)
        {
            this.deviceName = deviceName;
            DevicePath = Properties.DeviceDescription = deviceName;
        }

        /// <summary>
        /// Открыть устройство (вызвать перед началом работы)
        /// </summary>
        public override void Open()
        {
            base.Open();
            card.OnCardInserted += CardInserted;
            card.OnCardRemoved += CardRemoved;
        }

        /// <summary>
        /// Закрыть устройство (вызвать по окончанию работы)
        /// </summary>
        public override void Close()
        {
            //DataEventEnabled = false;
            base.Close();
        }

        /// <summary>
        /// Включить получение событий
        /// </summary>
        public override bool DataEventEnabled
        {
            get
            {
                return base.DataEventEnabled;
            }
            set
            {
                if (value)
                    card.StartCardEvents(deviceName);
                else
                    card.StopCardEvents();
                base.DataEventEnabled = value;
            }
        }

        /// <summary>
        /// Событие получения новых данных (вставка карты)
        /// </summary>
        public override event DataEventHandler DataEvent;

        public event EventHandler<EventArgs<string>> ErrorStringEvent;

        /// <summary>
        /// Вызывается card при вставке карты
        /// </summary>
        private void CardInserted()
        {
            try
            {
                APDUResponse resp;

                card.Connect(deviceName, SHARE.Shared, PROTOCOL.T0orT1);
                try
                {
                    resp = card.Transmit(CommandAPDUGetUIDLength);
                    if (resp.GetLengthOK())
                    {
                        resp = card.Transmit(CommandAPDUGetUID(resp.GetRecievedLength()));
                        if (resp.GetDataOK())
                        {
                            //tags.Add(new RFIDTag(resp.Data, null, DateTime.Now));
                            //QueueEvent(new DataEventArgs(0));
                            currentTag = new RFIDTag(resp.Data, new byte[0], DateTime.Now);
                            DataEventHandler handler = DataEvent;
                            if (handler != null)
                            {
                                handler.Invoke(this, new DataEventArgs(0));
                            }
                        }
                    }
                }
                finally
                {
                    card.Disconnect(DISCONNECT.Leave);
                }
            }
            catch (Exception e)
            {
                //ErrorEvent.Invoke(this, new DeviceErrorEventArgs(ErrorCode.Failure, GetLastError(), ErrorLocus.Input, ErrorResponse.Clear));
                EventHandler<EventArgs<string>> handler = ErrorStringEvent;
                if (handler != null)
                {
                    handler.Invoke(this, new EventArgs<string>(string.Format("Ошибка устройства. {0}", e.Message)));
                }
            }
        }

        /// <summary>
        /// Вызывается card при извлечении карты
        /// </summary>
        private void CardRemoved()
        {
            currentTag = new RFIDTag();
        }

        /// <summary>
        /// Идентификатор вставленной карты в виде hex-строки (пустая строка при отсутствии карты)
        /// </summary>
        public string CurrentTagIdString
        {
            get
            {
                return currentTag.TagId.ToHexString();
            }
        }

        /// <summary>
        /// Идентификатор вставленной карты (null при отсутствии карты)
        /// </summary>
        public override byte[] CurrentTagId
        {
            get
            {
                return currentTag.TagId;
            }
        }

        /// <summary>
        /// Пользовательские данные (null при отсутствии карты) (не реализовано)
        /// </summary>
        public override byte[] CurrentTagUserData
        {
            get
            {
                return currentTag.TagData;
            }
        }

        public static bool IsAvailable(string device)
        {
            try
            {
                var c = new CardNative();
                return c.ListReaders().Contains(device);
            }
            catch (Exception e)
            {
                LOG.Warn("PC/SC Smart card reader is not available.", e);
                return false;
            }
        }

        #region Нереализованные методы RFIDScannerBase

        /*protected override RFIDTag[] ReadRFIDTags(RFIDReadOptions option, int start, int length, byte[] password)
        {
            switch (option)
            {
                case RFIDReadOptions.TagId:
                    var result = tags.ToArray();
                    tags.Clear();
                    return result;

                default:
                    throw new NotImplementedException();
            }
        }*/

        public override void WriteTagDataImpl(byte[] tagId, byte[] userData, int start, int timeout, byte[] password, DateTime startTime)
        {
            throw new NotImplementedException();
        }

        public override void DisableTag(byte[] tagId, int timeout, byte[] password)
        {
            throw new NotImplementedException();
        }

        public override void LockTag(byte[] tagId, int timeout, byte[] password)
        {
            throw new NotImplementedException();
        }

        public override void WriteTagId(byte[] sourceTagId, byte[] destinationTagId, int timeout, byte[] password)
        {
            throw new NotImplementedException();
        }

        public override DirectIOData DirectIO(int command, int data, object obj)
        {
            VerifyState(false, false);
            return new DirectIOData(data, obj);
        }

        #endregion

        [DllImport("kernel32.dll")]
        public static extern int GetLastError();
    }
}