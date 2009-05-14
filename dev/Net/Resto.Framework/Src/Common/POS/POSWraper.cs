using System.Collections.Generic;
using Microsoft.PointOfService;

namespace Resto.Framework.POS
{
    /// <summary>
    /// Обертка для POSExplorer, хранит статическую версию эксплорера
    /// </summary>
    public static class POSWraper
    {
        private static readonly Dictionary<string, Msr> createdMsrs = new Dictionary<string, Msr>();
        private static PosExplorer explorer;

        private static PosExplorer Explorer
        {
            get
            {
                if (explorer == null)
                    explorer = new PosExplorer();
                return explorer;
            }
        }

        public static List<Msr> GetMSRList()
        {
            var list = new List<Msr>();
            foreach (DeviceInfo deviceInfo in MsrDevices())
            {
                list.Add(CreateInstance(deviceInfo));
            }
            return list;
        }

        public static DeviceCollection MsrDevices()
        {
            return Explorer.GetDevices(DeviceType.Msr);
        }

        public static Msr CreateInstance(DeviceInfo info)
        {
            if (createdMsrs.ContainsKey(info.ServiceObjectName))
                return createdMsrs[info.ServiceObjectName];
            var instance = (Msr) Explorer.CreateInstance(info);
            createdMsrs[info.ServiceObjectName] = instance;
            return instance;
        }
    }
}