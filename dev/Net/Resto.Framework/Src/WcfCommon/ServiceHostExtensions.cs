using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.ServiceModel;
using System.Threading.Tasks;

namespace Resto.Framework.Src.WcfCommon
{
    public static class ServiceHostExtensions
    {
        public static void StartAll(this IEnumerable<ServiceHost> hosts)
        {
            var openTasks = hosts.Select(
                host => Task.Factory.FromAsync(
                    host.BeginOpen,
                    result =>
                        {
                            host.EndOpen(result);
                            // TODO Переделать на ILog когда Log4net в FW будет обновлен на версию > 1.2.10
                            // этот код используется в iikoNet, где используется более новая версия Log4Net, не совместимая со старой по подписи сборки
                            // в данный момент ILog использовать нельзя
                            Debug.WriteLine("Service host for '{0}' started.", host.Description.ServiceType.Name);
                        }, null));
            Task.WaitAll(openTasks.ToArray());
        }

        public static void StopAllSafe(this IEnumerable<ServiceHost> hosts, TimeSpan waitTimeout)
        {
            try
            {
                var closeTasks = hosts.Select(
                    host => Task.Factory.FromAsync(
                        host.BeginClose,
                        result =>
                        {
                            host.EndClose(result);
                            Debug.WriteLine("Service host for '{0}' stopped.", host.Description.ServiceType.Name);
                        }, null));
                Task.WaitAll(closeTasks.ToArray(), waitTimeout);
            }
            catch (AggregateException e)
            {
                Debug.WriteLine("Errors occured at stopping: {0}", e.Flatten());
            }            
        }
    }
}