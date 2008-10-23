using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Ipc;
using System.Security;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace Resto.Framework.Common
{
    public static class RemotingHelper
    {
        #region Shared Members

        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(RemotingHelper));
        private readonly static Dictionary<string, Mutex> createdMutexes = new Dictionary<string, Mutex>();

        #endregion Shared Members

        #region Constants

        private const int MAX_IDENTIFIER = 1000;
        private const string SERVER_CHANNEL_NAME = "srv_channel";
        private const string CLIENT_CHANNEL_NAME = "client_channel";
        private const string MUTEX_PREFIX = "Global\\";

        #endregion Constants

        #region Methods

        public static string GetChannelName(string objectInterfaceName, int objectUniqueIdentifier)
        {
            return objectInterfaceName + "_" + objectUniqueIdentifier;
        }

        /// <summary>
        /// Зарегистрировать объект в Remoting для доступа к нему через IPC.
        /// Объект регистрируется как Singleton.
        /// </summary>
        /// <param name="objectType">тип объекта</param>
        /// <param name="objectInterface">основной интерфейс, который будут запрашивать клиенты</param>
        /// <param name="objectUniqueIdentifier">уникальный (в пределах системы) идентификатор</param>
        public static void RegisterSingetonObjectForUsingThrowIpc(
            Type objectType,
            Type objectInterface,
            int objectUniqueIdentifier)
        {
            #region Проверка входных параметров

            //
            // тип должен быть задан
            //
            if (objectType == null)
            {
                throw new RestoException("Object type must be defined.");
            }

            //
            // интерфейс должен быть задан
            //
            if (objectInterface == null)
            {
                throw new RestoException("Object interface must be defined.");
            }

            //
            // интерфейс должен быть инетрфейсом
            //
            if (!objectInterface.IsInterface)
            {
                string message = String.Format(
                    "Type '{0}' is not interface.",
                    objectInterface);

                throw new RestoException(message);
            }

            //
            // тип должен быть наслдеником MarshalByRefObject
            //
            if (!objectType.IsSubclassOf(typeof(MarshalByRefObject)))
            {
                string message = String.Format(
                    "Type '{0}' must be subclass of MarshalByRefObject",
                    objectType.Name);

                throw new RestoException(message);
            }

            //
            // Тип должен реализовывать интерфейс
            //
            if (objectType.GetInterface(objectInterface.Name, true) == null)
            {
                string message = String.Format(
                    "Type '{0}' must implement interface '{1}'",
                    objectType,
                    objectInterface);

                throw new RestoException(message);
            }

            //
            // Идентификатор должен принадлежать интервалу [0..MAX_IDENTIFIER]
            //
            if ((objectUniqueIdentifier < 0) ||
                (objectUniqueIdentifier > MAX_IDENTIFIER))
            {
                string message = String.Format(
                    "Object identifier must be in [0..{0}] interval",
                    MAX_IDENTIFIER);

                throw new RestoException(message);
            }

            #endregion Проверка входных параметров

            string channelName = GetChannelName(
                objectInterface.Name,
                objectUniqueIdentifier);

            SecurityIdentifier si = new SecurityIdentifier(
                WellKnownSidType.WorldSid,
                null);

            IdentityReference ir = si.Translate(typeof(NTAccount));

            IDictionary props = new Hashtable();
            props["name"] = channelName;
            props["portName"] = channelName;
            props["tokenImpersonationLevel"] = TokenImpersonationLevel.Identification;
            props["includeVersions"] = false;
            props["strictBinding"] = false;
            props["secure"] = true;
            props["authorizedGroup"] = ir.Value;
            props["typeFilterLevel"] = "Full";
            props["exclusiveAddressUse"] = false;

            IpcChannel channel = new IpcChannel(
                props,
                new BinaryClientFormatterSinkProvider(props, null),
                new BinaryServerFormatterSinkProvider(props, null));

            ChannelServices.RegisterChannel(channel, true);

            RemotingConfiguration.RegisterWellKnownServiceType(
                objectType,
                SERVER_CHANNEL_NAME,
                WellKnownObjectMode.Singleton);

            bool isNew;

            MutexSecurity mutexSecurity = new MutexSecurity();

            SecurityIdentifier sidOwner = new SecurityIdentifier(
                WellKnownSidType.CreatorOwnerSid,
                null);

            SecurityIdentifier sidAuthUser = new SecurityIdentifier(
                WellKnownSidType.AuthenticatedUserSid,
                null);

            MutexAccessRule rule = new MutexAccessRule(
                sidOwner,
                MutexRights.FullControl,
                AccessControlType.Allow);

            mutexSecurity.AddAccessRule(rule);

            rule = new MutexAccessRule(
                sidAuthUser,
                MutexRights.FullControl,
                AccessControlType.Allow);

            mutexSecurity.AddAccessRule(rule);

            Mutex mutex = new Mutex(
                false,
                MUTEX_PREFIX + channelName,
                out isNew,
                mutexSecurity);

            createdMutexes.Add(channelName, mutex);

            logWrapper.Log.DebugFormat(
                "Type {0} has been registered on channel {1} as interface {2}",
                objectType.Name,
                "",
                objectInterface.Name);
        }

        public static IpcChannel RegisterSingetonObjectLight(Type objectType)
        {
            //
            // тип должен быть задан
            //
            if (objectType == null)
            {
                throw new RestoException("Object type must be defined.");
            }

            string channelName = objectType.Name + "_" + Guid.NewGuid().GetHashCode();

            SecurityIdentifier si = new SecurityIdentifier(
                WellKnownSidType.WorldSid,
                null);

            IdentityReference ir = si.Translate(typeof(NTAccount));

            IDictionary props = new Hashtable();
            props["name"] = channelName;
            props["portName"] = channelName;
            props["tokenImpersonationLevel"] = TokenImpersonationLevel.Identification;
            props["includeVersions"] = false;
            props["strictBinding"] = false;
            props["secure"] = true;
            props["authorizedGroup"] = ir.Value;
            props["typeFilterLevel"] = "Full";

            IpcChannel channel = new IpcChannel(
                props,
                new BinaryClientFormatterSinkProvider(props, null),
                new BinaryServerFormatterSinkProvider(props, null));

            ChannelServices.RegisterChannel(channel, true);

            RemotingConfiguration.RegisterWellKnownServiceType(
                objectType,
                CLIENT_CHANNEL_NAME,
                WellKnownObjectMode.Singleton);

            return channel;
        }

        public static IpcClientChannel RegisterClientChannel()
        {
            string channelName = CLIENT_CHANNEL_NAME + "_" + Guid.NewGuid().GetHashCode();
            IDictionary props = new Hashtable
            {
                {"name", channelName},
                {"impersonationLevel", TokenImpersonationLevel.Identification}
            };
            IpcClientChannel clientChannel = new IpcClientChannel(props, null);

            ChannelServices.RegisterChannel(clientChannel, true);

            return clientChannel;
        }

        public static void UnregisterSingletonObject(Type objectInterface, int objectUniqueIdentifier)
        {
            string channelName = objectInterface.Name + "_" + objectUniqueIdentifier;

            IChannel channel = ChannelServices.GetChannel(channelName);
            if (channel != null)
            {
                if (channel is IpcChannel)
                {
                    ((IpcChannel)channel).StopListening(null);
                }

                ChannelServices.UnregisterChannel(channel);
            }

            if (createdMutexes.ContainsKey(channelName))
            {
                createdMutexes[channelName].Close();
                createdMutexes.Remove(channelName);
            }
        }

        public static string GetObjectUrl(string channelName)
        {
            return "ipc://" + channelName + "/" + SERVER_CHANNEL_NAME;
        }

        public static T GetObjectFromChannel<T>(string channelName)
        {
            Type objectType = typeof(T);
            return (T)Activator.GetObject(objectType, GetObjectUrl(channelName));
        }

        public static List<T> GetAllRegisteredObjects<T>()
        {
            List<T> result = new List<T>();
            Type objectType = typeof(T);

            List<string> registeredChannels =
                GetAllRegisteredChannels(objectType.Name);

            foreach (string channelName in registeredChannels)
            {
                T obj = GetObjectFromChannel<T>(channelName);
                result.Add(obj);
            }

            return result;
        }

        #endregion Methods

        #region Implementation

        [DllImport("kernel32.dll")]
        [SuppressUnmanagedCodeSecurity]
        private static extern SafeWaitHandle OpenMutex(uint dwDesiredAccess, bool bInheritHandle, string lpName);

        private static bool MutexExists(string mutexName)
        {
            using (SafeHandle mutexHandle = OpenMutex((uint)MutexRights.Synchronize, false, mutexName))
            {
                return !mutexHandle.IsInvalid;
            }
        }

        private static List<string> GetAllRegisteredChannels(string objectInterfaceName)
        {
            List<string> result = new List<string>();

            for (int i = 0; i <= MAX_IDENTIFIER; i++ )
            {
                string mutexName = GetChannelName(objectInterfaceName, i);

                if (MutexExists(MUTEX_PREFIX + mutexName))
                {
                    result.Add(mutexName);
                }
            }

            return result;
        }

        #endregion Implementation
    }
}