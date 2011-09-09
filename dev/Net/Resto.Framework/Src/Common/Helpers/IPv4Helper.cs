using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;

namespace Resto.Framework.Common.Helpers
{
    public static class IPv4Helper
    {
        public static IPAddress GetFirstExternalAddress()
        {
            string hostName = Dns.GetHostName();
            IPHostEntry hostEntry = Dns.GetHostEntry(hostName);
            return hostEntry.AddressList.FirstOrDefault(address =>
                    (!IPAddress.IsLoopback(address)) &&
                    (address.AddressFamily == AddressFamily.InterNetwork));            
        }

        public static bool IsValidExternalIPv4Address(string ipStringOrUrl)
        {
            if (string.IsNullOrEmpty(ipStringOrUrl))
            {
                return false;
            }
            Uri uri;
            // если передан URL - он должен быть корректен и для IPv4
            Uri.TryCreate(ipStringOrUrl, UriKind.Absolute, out uri);
            if (uri != null)
            {
                if (uri.HostNameType != UriHostNameType.IPv4)
                    return false;
                // берем из URL IP-адрес
                ipStringOrUrl = uri.Host;
            }
            // IP-адрес должен быть корректен
            IPAddress addr;
            if (!IPAddress.TryParse(ipStringOrUrl, out addr))
                return false;
            // IP-адрес должен быть для IPv4 и внешний
            return (addr.AddressFamily == AddressFamily.InterNetwork) && (!IPAddress.IsLoopback(addr));
        }
    }
}