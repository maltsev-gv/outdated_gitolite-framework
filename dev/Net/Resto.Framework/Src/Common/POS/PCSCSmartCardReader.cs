using System;
using System.Linq;
using System.Runtime.InteropServices;
using GemCard;
using log4net;
using Microsoft.PointOfService;
using Microsoft.PointOfService.BaseServiceObjects;
using Resto.Framework.Common;
using Resto.Framework.Properties;

namespace Resto.Framework.POS
{
    [ServiceObject(DeviceType.RFIDScanner, "PCSCSmartCardReader", "PCSCSmartCardReader", 0, 0)]
    public class PCSCSmartCardReader : RFIDScannerBase
    {
        /// <summary>
        /// Команда APDU для вычисления длины UID (уникального идентификатора)
        /// </summary>
        private static readonly APDUCommand CommandAPDUGetUIDLength =
            new APDUCommand(0xFF, 0xCA, 0x00, 0x00, null, 1);

        /// <summary>
        /// Лог wrapper
        /// </summary>
        private static readonly LogWrapper logWrapper = new LogWrapper(typeof (PCSCSmartCardReader));

        /// <summary>
        /// Объект для работы с устройством, поддерживающим интерфейс PS/SC (из Smart Card Framework for .NET).
        /// </summary>
        private readonly CardNative card = new CardNative();

        /// <summary>
        /// Идентификатор устройства в системе.
        /// </summary>
        private readonly string deviceName;

        /// <summary>
        /// Длина считываемого UID карты (байт), если не удалось считать через APDU
        /// </summary>
        private readonly byte uidLength;

        //private readonly List<RFIDTag> tags = new List<RFIDTag>();
        /// <summary>
        /// Последний считанный RFID-тег (содержит UID и пользовательские данные)
        /// </summary>
        private RFIDTag currentTag = new RFIDTag();

        private bool dataEventEnabled;

        /// <summary>
        /// Создать сервис-объект POS для RFID-сканера
        /// </summary>
        public PCSCSmartCardReader(string deviceName)
        {
            this.deviceName = deviceName;
            this.uidLength = 0;
            DevicePath = Properties.DeviceDescription = deviceName;
        }

        public PCSCSmartCardReader(string deviceName, byte uidLength)
        {
            this.deviceName = deviceName;
            this.uidLength = uidLength;
            DevicePath = Properties.DeviceDescription = deviceName;
        }

        private bool deviceEnabled;

        public override bool DeviceEnabled
        {
            get { return deviceEnabled; }
            set { deviceEnabled = true; }
        }

        /// <summary>
        /// Лог
        /// </summary>
        private static ILog LOG
        {
            get { return logWrapper.Log; }
        }

        /// <summary>
        /// Включить получение событий
        /// </summary>
        public override bool DataEventEnabled
        {
            get { return dataEventEnabled; }
            set
            {
                if (value)
                    card.StartCardEvents(deviceName);
                else
                    card.StopCardEvents();
                dataEventEnabled = value;
            }
        }

        /// <summary>
        /// Идентификатор вставленной карты в виде hex-строки (пустая строка при отсутствии карты)
        /// </summary>
        public string CurrentTagIdString
        {
            get { return currentTag.TagId.ToHexString(); }
        }

        /// <summary>
        /// Идентификатор вставленной карты (null при отсутствии карты)
        /// </summary>
        public override byte[] CurrentTagId
        {
            get { return currentTag.TagId; }
        }

        /// <summary>
        /// Пользовательские данные (null при отсутствии карты) (не реализовано)
        /// </summary>
        public override byte[] CurrentTagUserData
        {
            get { return currentTag.TagData; }
        }

        /// <summary>
        /// Команда APDU для получения UID (уникального идентификатора)
        /// </summary>
        /// <param name="length">Длина UID</param>
        private static APDUCommand CommandAPDUGetUID(byte length)
        {
            return new APDUCommand(0xFF, 0xCA, 0x00, 0x00, null, length);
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
            card.OnCardInserted -= CardInserted;
            card.OnCardRemoved -= CardRemoved;
            base.Close();
        }

        public override void Claim(int timeout)
        {
        }

        public override void Release()
        {
        }

        /// <summary>
        /// Событие получения новых данных (вставка карты)
        /// </summary>
        public override event DataEventHandler DataEvent;

        public event EventHandler<EventArgs<string>> ErrorStringEvent;

        /// <summary>
        /// Вызывается card при вставке карты
        /// </summary>
        private void CardInserted(string reader)
        {
            try
            {
                APDUResponse resp;
                //нет необходимости проверять название считывателя, т.к. используется только один считыватель через GemCard.dll (reader == deviceName)
                card.Connect(deviceName, SHARE.Shared, PROTOCOL.T0orT1);
                try
                {
                    var attrib = card.GetAttribute(SCARD_ATTR_VALUE.ATR_STRING);
                    LOG.Debug("Card ATR: " + attrib.ToHexString());
                    resp = card.Transmit(CommandAPDUGetUIDLength);
                    byte dataLength = resp.GetLengthOK() ? resp.GetRecievedLength() : (resp.GetDataOK() ? uidLength : (byte) 0);
                    if (dataLength > 0)
                    {
                        resp = card.Transmit(CommandAPDUGetUID(dataLength));
                        if (resp.GetDataOK())
                        {
                            //tags.Add(new RFIDTag(resp.Data, null, DateTime.Now));
                            //QueueEvent(new DataEventArgs(0));
                            currentTag = new RFIDTag(resp.Data, new byte[0], DateTime.Now);
                            var handler = DataEvent;
                            if (handler != null)
                            {
                                handler.Invoke(this, new DataEventArgs(0));
                            }
                        }
                        else
                            LOG.Debug("Read card UID failed, response: " + resp);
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
                var handler = ErrorStringEvent;
                if (handler != null)
                {
                    handler.Invoke(this, new EventArgs<string>(string.Format(Resources.PCSCSmartCardReaderDeviceError, e.Message)));
                }
            }
        }

        /// <summary>
        /// Вызывается card при извлечении карты
        /// </summary>
        private void CardRemoved(string reader)
        {
            currentTag = new RFIDTag();
        }

        public static bool IsAvailable(string device)
        {
            try
            {
                var readers = new CardNative().ListReaders();
                return readers != null && readers.Contains(device);
            }
            catch (Exception e)
            {
                LOG.Warn("PC/SC Smart card reader is not available.", e);
                return false;
            }
        }

        [DllImport("kernel32.dll")]
        public static extern int GetLastError();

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

        public override void WriteTagDataImpl(byte[] tagId, byte[] userData, int start, int timeout, byte[] password,
                                              DateTime startTime)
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
    }
}