using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Microsoft.PointOfService;

namespace Resto.Framework.POS
{
    public delegate void CardSlidedDelegate(List<string> tracks);

    /// <summary>
    /// Обертка для кардридера, позволяет подписаться на события прокатки карт
    /// </summary>
    public class MagneticStripeReader : IDisposable
    {
        private const int CLAIM_TIMEOUT = 1000;
        public const string MsrErrorName = "[Error]";
        private static readonly List<string> activatedMSRs = new List<string>();
        private static readonly Encoding encoding = Encoding.UTF8;

        private static MagneticStripeReader instance;
        private Msr currentMSR;

        public MagneticStripeReader(Msr currentMSR, string serviceObjectName)
        {
            if (string.IsNullOrEmpty(serviceObjectName) || serviceObjectName == MsrErrorName)
                return;
            this.currentMSR = currentMSR;
            if (!activatedMSRs.Contains(serviceObjectName))
            {
                this.currentMSR.Open();
                if (!this.currentMSR.Claimed)
                {
                    try
                    {
                        this.currentMSR.Claim(CLAIM_TIMEOUT);
                    }
                    catch (PosControlException)
                    {
                        //сделано потому что девайс мог неотклеймится в прошлый раз
                        this.currentMSR.Close();
                        this.currentMSR.Open();
                        this.currentMSR.Claim(CLAIM_TIMEOUT);
                    }
                }
                EnableDevice();
                this.currentMSR.AutoDisable = true;
                this.currentMSR.ClearInput();
                activatedMSRs.Add(serviceObjectName);
            }
            this.currentMSR.DataEvent += OnMSRDataEvent;
        }

        #region IDisposable Members

        public void Dispose()
        {
            Deactivate();
        }

        #endregion

        /// <summary>
        /// Событие, вызываемое при прокатке карты
        /// </summary>
        public static event CardSlidedDelegate CardSlided;

        /// <summary>
        /// Активирует кардридер, после чего можно получать события считывания
        /// </summary>
        public static void Activate(string serviceObjectName)
        {
            foreach (DeviceInfo msr in POSWraper.MsrDevices())
            {
                if (msr.ServiceObjectName == serviceObjectName
                    && !string.IsNullOrEmpty(msr.ServiceObjectName)
                    && msr.ServiceObjectName != MsrErrorName)
                    instance = new MagneticStripeReader(POSWraper.CreateInstance(msr), serviceObjectName);
            }
        }

        private static void OnMSRDataEvent(object sender, DataEventArgs e)
        {
            FireCardSlided();

            ThreadPool.QueueUserWorkItem(delegate { instance.EnableDevice(); });
        }

        private static void FireCardSlided()
        {
            var list = new List<string>
                           {
                               encoding.GetString(instance.currentMSR.Track1Data),
                               encoding.GetString(instance.currentMSR.Track2Data),
                               encoding.GetString(instance.currentMSR.Track3Data)
                           };
            if (CardSlided != null)
                CardSlided(list);
        }

        private void EnableDevice()
        {
            currentMSR.DeviceEnabled = true;
            currentMSR.DataEventEnabled = true;
        }

        public static void Deactivate()
        {
            if (instance != null && instance.currentMSR != null)
            {
                if (instance.currentMSR.State != ControlState.Closed)
                    instance.currentMSR.Close();
                instance.currentMSR = null;
            }
        }

        ~MagneticStripeReader()
        {
            Deactivate();
        }
    }
}