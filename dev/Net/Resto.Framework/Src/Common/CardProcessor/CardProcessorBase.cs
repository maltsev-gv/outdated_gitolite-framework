using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using log4net;
using Resto.Framework.Plugin;

namespace Resto.Framework.Common.CardProcessor
{
    public abstract class CardProcessorBase : ICardProcessor
    {
        public const int BaseProirity = 100;
        public const int PopupPriority = 10;

        private static readonly ILog Log = LogFactory.Instance.GetLogger(typeof(CardProcessorBase));
        protected readonly List<Processor> processors = new List<Processor>();
        private readonly List<string> claimedProcessors = new List<string>();
        private const string ProcessorsFolder = "Processors";
        private readonly List<EventHandler> startHandlers = new List<EventHandler>();

        public bool Enabled
        {
            get { return processors.All(processor => processor.Enabled); }
            set { processors.ForEach(processor => processor.Enabled = value); }
        }

        ///<summary>
        /// Загружает из плагина все доступные процессоры,
        /// проверяет включены ли они в конфигурации и если да - подключает
        ///</summary>
        ///<param name="config"></param>
        public virtual void CreateKeyProcessor(ICardReaderConfig config)
        {
            Log.DebugFormat("CreateKeyProcessor called. Configured=[{0}]", config.Configured);
            // WORKAROUND - не работал сканер штрихкодов
            /*if (!config.Configured)
            {
                return;
            }*/

            foreach (Processor processor in processors)
            {
                Log.DebugFormat("Unsubscribing processor [{0}]", processor.GetType());
                processor.OnCardRolledEvent -= ProcessorOnCardRolledEvent;
                processor.OnErrorEvent -= ProcessorOnErrorEvent;
                processor.OnCardRollStartedEvent -= ProcessorOnCardRollStartedEvent;
            }

            processors.Clear();

            AddExternalCardProcessors(config);

            foreach (Processor processor in processors)
            {
                Log.DebugFormat("Subscribing processor [{0}]", processor.GetType());
                try
                {
                    processor.Configurate(config);
                    processor.OnCardRolledEvent += ProcessorOnCardRolledEvent;
                    processor.OnErrorEvent += ProcessorOnErrorEvent;
                    processor.OnCardRollStartedEvent += ProcessorOnCardRollStartedEvent;
                }
                catch (Exception ex)
                {
                    Log.Error("Failed to configure processor", ex);
                }
            }
        }

        private void ProcessorOnCardRollStartedEvent(object sender, EventArgs e)
        {
            foreach (var handler in startHandlers.ToList())
            {
                handler(sender, e);
            }
        }

        protected abstract void ProcessorOnCardRolledEvent(object sender, EventArgs<IMagnetTrackData> e);
        protected abstract void ProcessorOnErrorEvent(object sender, EventArgs<string> e);

        public void AddCardRollStartHandler(EventHandler onCardRollStartedEvent)
        {
            startHandlers.Add(onCardRollStartedEvent);
        }

        public void RemoveCardRollStartHandler(EventHandler onCardRollStartedEvent)
        {
            if (startHandlers.Contains(onCardRollStartedEvent))
            {
                startHandlers.Remove(onCardRollStartedEvent);
            }
        }

        public abstract void AddCardRolledHandler(EventHandler<CardRolledEventArgs> onCardRolledEvent, string type);
        public abstract void AddCardRolledHandler(EventHandler<CardRolledEventArgs> onCardRolledEvent, EventHandler errorHandler, string type);
        public abstract void RemoveCardRolledHandler(EventHandler<CardRolledEventArgs> onCardRolledEvent);
        public abstract void AddCardRolledHandler(EventHandler<CardRolledEventArgs> onCardRolledEvent, EventHandler errorHandler, string type, int priority);

        ///<summary>
        ///
        ///</summary>
        public void Attach()
        {
            Log.DebugFormat("Attach called. Enabled=[{0}]", Enabled);
            if (Enabled) return;
            foreach (Processor processor in processors)
            {
                Log.DebugFormat("Attaching processor [{0}]", processor.GetType());
                try
                {
                    processor.Attach();
                    processor.Enabled = true;
                }
                catch (Exception ex)
                {
                    Log.Error(string.Format("Error in attaching processor[{0}]", processor.GetType()), ex);
                }
            }
            ClaimProcessors(true);
        }

        protected void ClaimProcessors(bool byType)
        {
            Log.Debug("Clainming processors");
            foreach (var processor in processors)
            {
                if (!processor.Claimed && (!byType || claimedProcessors.Contains(processor.GetType().Name)))
                {
                    try
                    {
                        processor.Claim();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(string.Format("Error in claiming processor[{0}]", processor.GetType()), ex);
                    }
                }
            }
            claimedProcessors.Clear();
        }

        ///<summary>
        ///
        ///</summary>
        public void Detach()
        {
            Log.DebugFormat("Detach called. Enabled=[{0}]", Enabled);
            if (!Enabled) return;
            claimedProcessors.Clear();
            foreach (Processor processor in processors)
            {
                if (processor.Claimed)
                {
                    claimedProcessors.Add(processor.GetType().Name);
                }
                Log.DebugFormat("Detaching processor [{0}]", processor.GetType());
                try
                {
                    processor.Detach();
                    processor.Enabled = false;
                }
                catch (Exception ex)
                {
                    Log.Error(string.Format("Error in detaching processor[{0}]", processor.GetType()), ex);
                }
            }
        }

        protected void AddExternalCardProcessors(ICardReaderConfig config)
        {
            var externalProcessors = new List<Processor>();
            string pluginsDir = String.IsNullOrEmpty(Assembly.GetExecutingAssembly().Location)
                                    ? AppDomain.CurrentDomain.BaseDirectory
                                    : Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            Log.InfoFormat("CardProcessor plugin dir [{0}]", pluginsDir);
            pluginsDir = Path.Combine(pluginsDir, ProcessorsFolder);
            PluginManager.LoadLibs(externalProcessors, pluginsDir, true);
            foreach (var processor in externalProcessors)
            {
                bool active = processor.IsActive(config);
                Log.DebugFormat("New processor [{0}] is active: [{1}]", processor.GetType(), active);
                if (active)
                {
                    processors.Add(processor);
                }
            }
        }
    }
}