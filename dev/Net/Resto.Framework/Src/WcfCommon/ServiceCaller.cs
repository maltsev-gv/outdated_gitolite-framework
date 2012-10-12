using System;
using System.Collections.Concurrent;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security;
using Resto.Framework.Common;
using Resto.Framework.WcfCommon.Internationalization;

namespace Resto.Framework.Src.WcfCommon
{
    public static class ServiceCaller
    {
        private static readonly ConcurrentDictionary<Pair<Type, Pair<string, string>>, IChannelFactory> ChannelFactoryCache =
            new ConcurrentDictionary<Pair<Type, Pair<string, string>>, IChannelFactory>();

        private static ChannelFactory<TServiceContract> GetChannelFactory<TServiceContract>(UserNamePasswordClientCredential credentials)
            where TServiceContract : class
        {
            var key = credentials == null 
                ? new Pair<Type, Pair<string, string>>(typeof(TServiceContract), new Pair<string, string>(null, null))
                : new Pair<Type, Pair<string, string>>(typeof(TServiceContract), new Pair<string, string>(credentials.UserName, credentials.Password));
            return (ChannelFactory<TServiceContract>)ChannelFactoryCache.GetOrAdd(
                key,
                type =>
                {
                    var channelFactory = new ChannelFactory<TServiceContract>(typeof(TServiceContract).Name);
                    // невозможно добавить internationalization как behaviorExtensions через конфиг
                    // bug:http://connect.microsoft.com/wcf/feedback/details/216431/wcf-fails-to-find-custom-behaviorextensionelement-if-type-attribute-doesnt-match-exactly
                    if (!channelFactory.Endpoint.Behaviors.Contains(typeof(InternationalizationBehavior)))
                        channelFactory.Endpoint.Behaviors.Add(new InternationalizationBehavior());
                    if (credentials != null)
                    {
                        if (channelFactory.Credentials == null)
                            throw new InvalidOperationException();
                        channelFactory.Credentials.UserName.UserName = credentials.UserName;
                        channelFactory.Credentials.UserName.Password = credentials.Password;
                    }
                    channelFactory.Open();
                    return channelFactory;
                });
        }

        private static TServiceContract GetService<TServiceContract>(UserNamePasswordClientCredential credentials)
            where TServiceContract : class
        {
            var channelFactory = GetChannelFactory<TServiceContract>(credentials);
            return channelFactory.CreateChannel();
        }

        public static TResult Call<TServiceContract, TResult>(Func<TServiceContract, TResult> serviceCall, UserNamePasswordClientCredential credentials)
            where TServiceContract : class
        {
            return Call(serviceCall, credentials, null);
        }

        public static TResult Call<TServiceContract, TResult>(Func<TServiceContract, TResult> serviceCall)
            where TServiceContract : class
        {
            return Call(serviceCall, null, null);
        }

        public static TResult Call<TServiceContract, TResult>(Func<TServiceContract, TResult> serviceCall, UserNamePasswordClientCredential credentials, TimeSpan? timeout)
            where TServiceContract : class
        {
            var service = GetService<TServiceContract>(credentials);

            var clientChannel = (IClientChannel)service;
            if (timeout != null)
                clientChannel.OperationTimeout = timeout.Value;

            var channel = (IChannel)service;
            bool success = false;
            try
            {
                TResult result = serviceCall(service);
                if (channel.State != CommunicationState.Faulted)
                {
                    channel.Close();
                    success = true;
                }
                return result;
            }
            finally
            {
                if (!success)
                    channel.Abort();
            }
        }
    }
}