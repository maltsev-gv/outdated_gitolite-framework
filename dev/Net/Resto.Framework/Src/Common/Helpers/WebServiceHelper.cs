using System;
using log4net;

namespace Resto.Framework.Common.Helpers
{
    public static class WebServiceHelper
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof (WebServiceHelper));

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
                Log.DebugFormat("Try call remote service: {0}", client.Endpoint.Address);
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
                Log.Error("Remote call failed.", e);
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
                Log.DebugFormat("Try call remote service: {0}", client.Endpoint.Address);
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
                Log.Error("Remote call failed.", e);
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