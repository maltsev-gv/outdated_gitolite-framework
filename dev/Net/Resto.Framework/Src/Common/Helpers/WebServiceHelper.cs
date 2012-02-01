using System;
using System.Diagnostics;

namespace Resto.Framework.Common.Helpers
{
    public static class WebServiceHelper
    {

        public static TResult CallWithClient<TResult, TClient, TService>(
            Func<TClient, TResult> func, string login, string password) 
            where TService : class
            where TClient : System.ServiceModel.ClientBase<TService>, new()
        {
            return CallWithClient<TResult, TClient, TService>(new TClient(), func, login, password);
        }

        public static TResult CallWithClient<TResult, TClient, TService>(
            TClient client, Func<TClient, TResult> func, string login, string password)
            where TService : class
            where TClient : System.ServiceModel.ClientBase<TService>
        {
            bool success = false;
            try
            {
                // Этот класс используется и в RMS и в iikoNet. Но в iikoNet более новая версия log4net, в которой авторы, 
                // по странным причинам изменили public key token в подписи. Поэтому фокусы с биндингом сборок и AppDomain.AssemblyResolver
                // не работают. Устраняем зависимость от общего log4net путем отказа от него в этом классе.
                Trace.TraceInformation("Try call remote service: {0}", client.Endpoint.Address);
                if ((login != null) && (client.ClientCredentials != null))
                {
                    client.ClientCredentials.UserName.UserName = login;
                    client.ClientCredentials.UserName.Password = password;
                }
                TResult result = func(client);
                if (client.State != System.ServiceModel.CommunicationState.Faulted)
                {
                    client.Close();
                    success = true;
                }
                return result;
            }
            catch (Exception e)
            {
                Trace.TraceError("Remote call failed. {0}", e);
                throw;
            }
            finally
            {
                if (!success)
                {
                    client.Abort();
                }
            }
        }

        public static void RunWithClient<TClient, TService>(
            Action<TClient> action, string login, string password)
            where TService : class
            where TClient : System.ServiceModel.ClientBase<TService>, new()
        {
            RunWithClient<TClient, TService>(new TClient(), action, login, password);
        }

        public static void RunWithClient<TClient, TService>(
            TClient client, Action<TClient> action, string login, string password)
            where TService : class
            where TClient : System.ServiceModel.ClientBase<TService>
        {
            bool success = false;
            try
            {
                Trace.TraceInformation("Try call remote service: {0}", client.Endpoint.Address);
                if ((login != null) && (client.ClientCredentials != null))
                {
                    client.ClientCredentials.UserName.UserName = login;
                    client.ClientCredentials.UserName.Password = password;
                }
                action(client);
                if (client.State != System.ServiceModel.CommunicationState.Faulted)
                {
                    client.Close();
                    success = true;
                }
            }
            catch (Exception e)
            {
                Trace.TraceError("Remote call failed. {0}", e);
                throw;
            }
            finally
            {
                if (!success)
                {
                    client.Abort();
                }
            }
        }
    }
}