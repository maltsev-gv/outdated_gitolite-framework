using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Ipc;
using System.Security.Principal;
using System.Threading;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static class RemotingHelper
    {
        #region Shared Members
        private static readonly Dictionary<string, Mutex> CreatedMutexes = new Dictionary<string, Mutex>();

        #endregion Shared Members

        #region Constants

        private const int MaxIdentifier = 1000;
        private const string ServerChannelName = "srv_channel";
        private const string ClientChannelName = "client_channel";
        private static readonly TimeSpan IpcPortConnectionTimeout = TimeSpan.FromSeconds(5);

        #endregion Constants

        #region Methods

        [NotNull, Pure]
        public static string GetChannelName(string objectInterfaceName, int objectUniqueIdentifier)
        {
            return objectInterfaceName + "_" + objectUniqueIdentifier;
        }

        private static int GetObjectIdentifierFromChannelName(string channelName, string objectInterfaceName)
        {
            return int.Parse(channelName.Substring(objectInterfaceName.Length + 1));
        }

        public static string GetObjectUrl(string channelName)
        {
            return "ipc://" + channelName + "/" + ServerChannelName;
        }

        [NotNull]
        public static IChannel CreateAndRegisterIpcChannel(string channelName, bool exclusiveAddressUse = false)
        {
            var securityIdentifier = new SecurityIdentifier(WellKnownSidType.WorldSid, null);
            var identityReference = securityIdentifier.Translate(typeof(NTAccount));

            IDictionary props = new Hashtable();
            props["name"] = channelName;
            props["portName"] = channelName;
            props["tokenImpersonationLevel"] = TokenImpersonationLevel.Identification;
            props["includeVersions"] = false;
            props["strictBinding"] = false;
            props["secure"] = true;
            props["authorizedGroup"] = identityReference.Value;
            props["typeFilterLevel"] = "Full";
            props["exclusiveAddressUse"] = exclusiveAddressUse;
            props["connectionTimeout"] = (int)IpcPortConnectionTimeout.TotalMilliseconds;

            var channel = new IpcChannel(props,
                new BinaryClientFormatterSinkProvider(props, null),
                new BinaryServerFormatterSinkProvider(props, null));

            ChannelServices.RegisterChannel(channel, true);

            return channel;
        }

        /// <summary>
        /// Зарегистрировать объект в Remoting для доступа к нему через IPC.
        /// Объект регистрируется как Singleton.
        /// </summary>
        /// <typeparam name="TService">Тип сервиса.</typeparam>
        /// <typeparam name="TInterface">Основной интерфейс, который будут запрашивать клиенты.</typeparam>
        /// <param name="objectUniqueIdentifier">Уникальный (в пределах системы) идентификатор.</param>
        public static void RegisterSingletonObjectForUsingThroughIpc<TService, TInterface>(int objectUniqueIdentifier)
            where TService : MarshalByRefObject, TInterface
        {
            if (objectUniqueIdentifier < 0 || objectUniqueIdentifier > MaxIdentifier)
                throw new ArgumentOutOfRangeException("objectUniqueIdentifier", objectUniqueIdentifier, string.Format("Object identifier must be in [0..{0}] interval", MaxIdentifier));
            if (!typeof(TInterface).IsInterface)
                throw new RestoException(string.Format("Type '{0}' is not interface.", typeof(TInterface)));

            var channelName = GetChannelName(typeof(TInterface).Name, objectUniqueIdentifier);

            CreateAndRegisterIpcChannel(channelName);

            RemotingConfiguration.RegisterWellKnownServiceType(typeof(TService), ServerChannelName, WellKnownObjectMode.Singleton);

            bool isNew;
            var mutex = new Mutex(false, Win32KernelObjectsHelper.GetKernelObjectName(channelName, true), out isNew,
                Win32KernelObjectsHelper.CreateFullAccessMutexSecurity());

            CreatedMutexes.Add(channelName, mutex);

            LogFactory.Instance.GetLogger(typeof(RemotingHelper)).DebugFormat("Type {0} has been registered on channel {1} as interface {2}", typeof(TService).Name, "", typeof(TInterface).Name);
        }

        [NotNull]
        public static IChannel RegisterSingletonObjectLight<TService>([CanBeNull] string channelName = null, [CanBeNull] string uri = null)
        {
            var channel = CreateAndRegisterIpcChannel(channelName ?? (typeof(TService).Name + "_" + Guid.NewGuid().GetHashCode()));
            RemotingConfiguration.RegisterWellKnownServiceType(typeof(TService), uri ?? ClientChannelName, WellKnownObjectMode.Singleton);

            return channel;
        }

        public static IpcClientChannel RegisterClientChannel()
        {
            var channelName = ClientChannelName + "_" + Guid.NewGuid().GetHashCode();
            IDictionary props = new Hashtable
            {
                {"name", channelName},
                {"impersonationLevel", TokenImpersonationLevel.Identification}
            };
            var clientChannel = new IpcClientChannel(props, null);

            ChannelServices.RegisterChannel(clientChannel, true);

            return clientChannel;
        }

        public static void UnregisterSingletonObject(Type objectInterface, int objectUniqueIdentifier)
        {
            var channelName = objectInterface.Name + "_" + objectUniqueIdentifier;

            var channel = ChannelServices.GetChannel(channelName);
            if (channel != null)
            {
                var ipcChannel = channel as IpcChannel;
                if (ipcChannel != null)
                    ipcChannel.StopListening(null);

                ChannelServices.UnregisterChannel(channel);
            }

            Mutex mutex;
            if (!CreatedMutexes.TryGetValue(channelName, out mutex))
                return;
            mutex.Close();
            CreatedMutexes.Remove(channelName);
        }

        public static T GetObjectFromChannel<T>(string channelName)
        {
            var objectType = typeof(T);
            return (T)Activator.GetObject(objectType, GetObjectUrl(channelName));
        }

        public static IList<T> GetAllRegisteredObjects<T>()
        {
            return GetAllRegisteredChannels(typeof(T).Name)
                .Select(GetObjectFromChannel<T>)
                .ToList();
        }

        public static IEnumerable<int> GetAllRegisteredObjectsIdentifiers<T>()
        {
            var typeName = typeof(T).Name;
            return GetAllRegisteredChannels(typeName)
                .Select(channelName => GetObjectIdentifierFromChannelName(channelName, typeName));
        }

        #endregion Methods

        #region Implementation

        private static IEnumerable<string> GetAllRegisteredChannels(string objectInterfaceName)
        {
            var result = new List<string>();

            for (var i = 0; i <= MaxIdentifier; i++)
            {
                var mutexName = GetChannelName(objectInterfaceName, i);

                if (Win32KernelObjectsHelper.MutexExists(mutexName))
                    result.Add(mutexName);
            }

            return result;
        }

        #endregion Implementation
    }
}