using System;
using System.Collections.Concurrent;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security;
using JetBrains.Annotations;
using Resto.Framework.WcfCommon.Internationalization;

namespace Resto.Framework.Src.WcfCommon
{
    public static class ServiceCaller
    {
        private static readonly ConcurrentDictionary<ConnectionInfo, IChannelFactory> ChannelFactoryCache =
            new ConcurrentDictionary<ConnectionInfo, IChannelFactory>();

        #region Call Action overloads

        public static void Call<TServiceContract>([NotNull] Action<TServiceContract> serviceCall,
            [CanBeNull] UserNamePasswordClientCredential credentials)
            where TServiceContract : class
        {
            Call(serviceCall, credentials, null);
        }

        public static void Call<TServiceContract>([NotNull] Action<TServiceContract> serviceCall)
            where TServiceContract : class
        {
            Call(serviceCall, null, null);
        }

        public static void Call<TServiceContract>([NotNull] Action<TServiceContract> serviceCall,
            [CanBeNull] UserNamePasswordClientCredential credentials, TimeSpan? timeout)
            where TServiceContract : class
        {
            Call < TServiceContract, bool>(service =>
                {
                    serviceCall(service);
                    return true;
                }, null, credentials, timeout);
        }
        
        #endregion

        #region Call Func overloads

        public static TResult Call<TServiceContract, TResult>([NotNull] Func<TServiceContract, TResult> serviceCall,
            [CanBeNull] UserNamePasswordClientCredential credentials)
            where TServiceContract : class
        {
            return Call(serviceCall, credentials, null);
        }

        public static TResult Call<TServiceContract, TResult>([NotNull] Func<TServiceContract, TResult> serviceCall)
            where TServiceContract : class
        {
            return Call(serviceCall, null, null);
        }

        public static TResult Call<TServiceContract, TResult>([NotNull] Func<TServiceContract, TResult> serviceCall,
            [CanBeNull] UserNamePasswordClientCredential credentials, TimeSpan? timeout)
            where TServiceContract : class
        {
            return Call(serviceCall, null, credentials, timeout);
        }

        public static TResult Call<TServiceContract, TResult>([NotNull] Func<TServiceContract, TResult> serviceCall,
            [CanBeNull] string hostName, [CanBeNull] UserNamePasswordClientCredential credentials, TimeSpan? timeout)
            where TServiceContract : class
        {
            if (serviceCall == null)
                throw new ArgumentNullException("serviceCall");
            var service = GetService<TServiceContract>(hostName, credentials);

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

        #endregion

        #region channel factory

        private static TServiceContract GetService<TServiceContract>([CanBeNull] string hostName, [CanBeNull] UserNamePasswordClientCredential credentials)
            where TServiceContract : class
        {
            var channelFactory = GetChannelFactory<TServiceContract>(hostName, credentials);
            return channelFactory.CreateChannel();
        }


        private static ChannelFactory<TServiceContract> GetChannelFactory<TServiceContract>([CanBeNull] string hostName, [CanBeNull] UserNamePasswordClientCredential credentials)
            where TServiceContract : class
        {
            var connectionInfo = new ConnectionInfo(typeof(TServiceContract), hostName,
                credentials == null ? null : credentials.UserName,
                credentials == null ? null : credentials.Password);

            return (ChannelFactory<TServiceContract>)ChannelFactoryCache.GetOrAdd(
                connectionInfo,
                type =>
                {
                    var channelFactory = new ChannelFactory<TServiceContract>(typeof(TServiceContract).Name);
                    // невозможно добавить internationalization как behaviorExtensions через конфиг
                    // bug: http://connect.microsoft.com/wcf/feedback/details/216431/wcf-fails-to-find-custom-behaviorextensionelement-if-type-attribute-doesnt-match-exactly
                    if (!channelFactory.Endpoint.Behaviors.Contains(typeof(InternationalizationBehavior)))
                        channelFactory.Endpoint.Behaviors.Add(new InternationalizationBehavior());
                    // add credentials if specified
                    if (credentials != null)
                    {
                        if (channelFactory.Credentials == null)
                            throw new InvalidOperationException();
                        channelFactory.Credentials.UserName.UserName = credentials.UserName;
                        channelFactory.Credentials.UserName.Password = credentials.Password;
                    }
                    // replace host name in service url
                    if (!string.IsNullOrEmpty(connectionInfo.HostName))
                    {
                        Uri actualUri;
                        if (!Uri.TryCreate(connectionInfo.HostName, UriKind.RelativeOrAbsolute, out actualUri))
                            throw new ArgumentException("Invalid Uri format: " + connectionInfo.HostName);

                        var defaultAddress = channelFactory.Endpoint.Address;
                        var actualUriBuilder = new UriBuilder(defaultAddress.Uri) { Host = actualUri.Host };
                        var builder = new EndpointAddressBuilder(defaultAddress) { Uri = actualUriBuilder.Uri };
                        channelFactory.Endpoint.Address = builder.ToEndpointAddress();
                    }
                    channelFactory.Open();
                    return channelFactory;
                });
        }

        private sealed class ConnectionInfo
        {
            [NotNull]
            public Type Contract { get; private set; }

            [CanBeNull]
            public string HostName { get; private set; }

            [CanBeNull]
            public string UserName { get; private set; }

            [CanBeNull]
            public string Password { get; private set; }

            public ConnectionInfo([NotNull] Type contract, string hostName, string userName, string password)
            {
                if (contract == null)
                    throw new ArgumentNullException("contract");
                Contract = contract;
                HostName = hostName;
                UserName = userName;
                Password = password;
            }

            #region Equality members

            private bool Equals(ConnectionInfo other)
            {
                return Contract.Equals(other.Contract)
                    && string.Equals(HostName, other.HostName)
                    && string.Equals(UserName, other.UserName)
                    && string.Equals(Password, other.Password);
            }

            public override bool Equals(object obj)
            {
                if (ReferenceEquals(null, obj))
                    return false;
                if (ReferenceEquals(this, obj))
                    return true;
                return obj is ConnectionInfo && Equals((ConnectionInfo)obj);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    int hashCode = Contract.GetHashCode();
                    hashCode = (hashCode * 397) ^ (HostName != null ? HostName.GetHashCode() : 0);
                    hashCode = (hashCode * 397) ^ (UserName != null ? UserName.GetHashCode() : 0);
                    hashCode = (hashCode * 397) ^ (Password != null ? Password.GetHashCode() : 0);
                    return hashCode;
                }
            }

            #endregion
        }

        #endregion
    }
}