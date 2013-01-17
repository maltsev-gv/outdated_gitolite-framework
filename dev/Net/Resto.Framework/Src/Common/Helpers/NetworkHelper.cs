using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using JetBrains.Annotations;

namespace Resto.Framework.Common.Helpers
{
    public static class NetworkHelper
    {
        /// <summary>
        /// Возвращает список адресов, по которым к данному компьютеру можно подключиться.
        /// Порядок: IPv4, IPv6, имя NetBIOS.
        /// </summary>        
        [NotNull, Pure]
        public static IEnumerable<string> GetExternalAddresses()
        {
            string hostName;
            IPAddress[] hostAddresses;
            try
            {
                hostName = Dns.GetHostName();
                hostAddresses = Dns.GetHostAddresses(hostName);
            }
            catch (SocketException)
            {
                return Enumerable.Empty<string>();
            }

            return hostAddresses
                .Where(ipAddress => !IPAddress.IsLoopback(ipAddress))
                .Where(ipAddress => ipAddress.AddressFamily == AddressFamily.InterNetwork || ipAddress.AddressFamily == AddressFamily.InterNetworkV6)
                .OrderBy(ipAddress => ipAddress.AddressFamily == AddressFamily.InterNetworkV6)
                .Do(ipAddress => { if (ipAddress.AddressFamily == AddressFamily.InterNetworkV6) ipAddress.ScopeId = 0; })
                .Select(ipAddress => ipAddress.ToString())
                .ContinueWith(hostName);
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