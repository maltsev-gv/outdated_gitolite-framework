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
                hostName = Environment.MachineName;
            }
            catch (InvalidOperationException)
            {
                return Enumerable.Empty<string>();
            }

            try
            {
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
                .Distinct()
                .Select(ipAddress => ipAddress.ToString())
                .ContinueWith(hostName);
        }
    }
}