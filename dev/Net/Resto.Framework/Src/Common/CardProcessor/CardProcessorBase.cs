using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using log4net;
using Resto.CashServer.Services.Data;
using Resto.Framework.Common;
using Resto.Framework.Common.CardProcessor;
using Resto.Framework.Plugin;

namespace Resto.Front.Common.Core.CardProcessor
{
    public abstract class CardProcessorBase : ICardProcessor
    {
        private static readonly ILog LOG = LogFactory.Instance.GetLogger(typeof(CardProcessorBase));

        protected readonly List<Processor> processors = new List<Processor>();

        private readonly List<string> claimedProcessors = new List<string>();

        private const string PROCESSORS_FOLDER = "Processors";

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
            LOG.DebugFormat("CreateKeyProcessor called. Configured=[{0}]", config.Configured);
            // WORKAROUND - не работал сканер штрихкодов
            /*if (!config.Configured)
            {
                return;
            }*/

            foreach (Processor processor in processors)
            {
                LOG.DebugFormat("Unsubscribing processor [{0}]", processor.GetType());
                processor.OnCardRolledEvent -= ProcessorOnCardRolledEvent;
                processor.OnErrorEvent -= ProcessorOnErrorEvent;
                processor.OnCardRollStartedEvent -= ProcessorOnCardRollStartedEvent;
            }

            processors.Clear();

            AddExternalCardProcessors(config);

            foreach (Processor processor in processors)
            {
                LOG.DebugFormat("Subscribing processor [{0}]", processor.GetType());
                processor.Configurate(config);
                processor.OnCardRolledEvent += ProcessorOnCardRolledEvent;
                processor.OnErrorEvent += ProcessorOnErrorEvent;
                processor.OnCardRollStartedEvent += ProcessorOnCardRollStartedEvent;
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
            if(startHandlers.Contains(onCardRollStartedEvent))
            {
                startHandlers.Remove(onCardRollStartedEvent);
            }
        }

        public abstract void AddCardRolledHandler(EventHandler<EventArgs<ICardInfo>> onCardRolledEvent, string type);
        public abstract void AddCardRolledHandler(EventHandler<EventArgs<ICardInfo>> onCardRolledEvent, EventHandler errorHandler, string type);
        public abstract void RemoveCardRolledHandler(EventHandler<EventArgs<ICardInfo>> onCardRolledEvent);

        public void AddErrorHandler(EventHandler<EventArgs<string>> onErrorEvent)
        {
            ErrorHandlers += onErrorEvent;
        }

        ///<summary>
        ///
        ///</summary>
        public void Attach()
        {
            LOG.DebugFormat("Attach called. Enabled=[{0}]", Enabled);
            if (Enabled) return;
            foreach (Processor processor in processors)
            {
                LOG.DebugFormat("Attaching processor [{0}]", processor.GetType());
                try
                {
                    processor.Attach();
                    processor.Enabled = true;
                }
                catch (Exception ex)
                {
                    LOG.Error(string.Format("Error in attaching processor[{0}]", processor.GetType()), ex);
                }
            }
            ClaimProcessors(true);
        }

        protected void ClaimProcessors(bool byType)
        {
            LOG.Debug("Clainming processors");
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
                        LOG.Error(string.Format("Error in claiming processor[{0}]", processor.GetType()), ex);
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
            LOG.DebugFormat("Detach called. Enabled=[{0}]", Enabled);
            if (!Enabled) return;
            claimedProcessors.Clear();
            foreach (Processor processor in processors)
            {
                if (processor.Claimed)
                {
                    claimedProcessors.Add(processor.GetType().Name);
                }
                LOG.DebugFormat("Detaching processor [{0}]", processor.GetType());
                try
                {
                    processor.Detach();
                    processor.Enabled = false;
                }
                catch (Exception ex)
                {
                    LOG.Error(string.Format("Error in detaching processor[{0}]", processor.GetType()), ex);
                }
            }
        }

        public event EventHandler<EventArgs<string>> ErrorHandlers;
        protected void CallErrorHandlers(object sender, EventArgs<string> e)
        {
            if (ErrorHandlers != null)
            {
                ErrorHandlers(sender, e);
            }
        }


        protected void AddExternalCardProcessors(ICardReaderConfig config)
        {
            var externalProcessors = new List<Processor>();
            string pluginsDir = String.IsNullOrEmpty(Assembly.GetExecutingAssembly().Location)
                                    ? AppDomain.CurrentDomain.BaseDirectory
                                    : Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            LOG.InfoFormat("CardProcessor plugin dir [{0}]", pluginsDir);
            pluginsDir = Path.Combine(pluginsDir, PROCESSORS_FOLDER);
            PluginManager.LoadLibs(externalProcessors, pluginsDir, true);
            foreach (var processor in externalProcessors)
            {
                bool active = processor.IsActive(config);
                LOG.DebugFormat("New processor [{0}] is active: [{1}]", processor.GetType(), active);
                if (active)
                {
                    processors.Add(processor);
                }
            }
        }
    }
}