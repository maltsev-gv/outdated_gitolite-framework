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
        private readonly List<EventHandler> completedHandlers = new List<EventHandler>();

        ///<summary>
        /// Çàãðóæàåò èç ïëàãèíà âñå äîñòóïíûå ïðîöåññîðû,
        /// ïðîâåðÿåò âêëþ÷åíû ëè îíè â êîíôèãóðàöèè è åñëè äà - ïîäêëþ÷àåò
        ///</summary>
        ///<param name="config"></param>
        public virtual void CreateKeyProcessor(ICardReaderConfig config)
        {
            Log.DebugFormat("CreateKeyProcessor called. Configured=[{0}]", config.Configured);
            // WORKAROUND - íå ðàáîòàë ñêàíåð øòðèõêîäîâ
            /*if (!config.Configured)
            {
                return;
            }*/

            foreach (Processor processor in processors)
            {
                Log.DebugFormat("Unsubscribing processor [{0}]", processor.GetType());
                processor.CardRollSucceeded -= ProcessorOnCardRolledHandler;
                processor.CardRollFailed -= ProcessorOnErrorEvent;
                processor.CardRollStarted -= CardRollStartedHandler;
                processor.CardRollCompleted -= CardRollCompletedHandler;
            }

            processors.Clear();

            AddExternalCardProcessors(config);

            foreach (Processor processor in processors)
            {
                Log.DebugFormat("Subscribing processor [{0}]", processor.GetType());
                try
                {
                    processor.Configurate(config);
                    processor.CardRollSucceeded += ProcessorOnCardRolledHandler;
                    processor.CardRollFailed += ProcessorOnErrorEvent;
                    processor.CardRollStarted += CardRollStartedHandler;
                    processor.CardRollCompleted += CardRollCompletedHandler;
                }
                catch (Exception ex)
                {
                    Log.Error("Failed to configure processor", ex);
                }
            }
        }

        protected abstract void ProcessorOnCardRolledHandler(object sender, EventArgs<IMagnetTrackData> e);
        protected abstract void ProcessorOnErrorEvent(object sender, EventArgs<string> e);

        private void CardRollCompletedHandler(object sender, EventArgs e)
        {
            foreach (var handler in completedHandlers.ToList())
            {
                handler(sender, e);
            }
        }

        private void CardRollStartedHandler(object sender, EventArgs e)
        {
            foreach (var handler in startHandlers.ToList())
            {
                handler(sender, e);
            }
        }

        public void AddCardRollCompletedHandler(EventHandler ñardRollCompletedHandler)
        {
            completedHandlers.Add(ñardRollCompletedHandler);
        }

        public void RemoveCardRollCompletedHandler(EventHandler ñardRollCompletedHandler)
        {
            if (completedHandlers.Contains(ñardRollCompletedHandler))
            {
                completedHandlers.Remove(ñardRollCompletedHandler);
            }
        }

        public void AddCardRollStartedHandler(EventHandler onCardRollStartedEvent)
        {
            startHandlers.Add(onCardRollStartedEvent);
        }

        public void RemoveCardRollStartedHandler(EventHandler onCardRollStartedEvent)
        {
            if (startHandlers.Contains(onCardRollStartedEvent))
            {
                startHandlers.Remove(onCardRollStartedEvent);
            }
        }

        public abstract void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, string type);
        public abstract void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, string type, ICardParserSettings settings);
        public abstract void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, EventHandler errorHandler, string type);
        public abstract void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, EventHandler errorHandler, string type, ICardParserSettings settings);
        public abstract void AddMultCardRolledHandler(EventHandler<MultCardRolledEventArgs> multCardRolledHandler, IEnumerable<SubCardHandlerInfo> types);
        public abstract void AddMultCardRolledHandler(EventHandler<MultCardRolledEventArgs> multCardRolledHandler, EventHandler errorHandler, IEnumerable<SubCardHandlerInfo> types);
        public abstract void RemoveMultCardRolledHandler(EventHandler<MultCardRolledEventArgs> successHandler);
        public abstract void RemoveCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler);
        public abstract void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, EventHandler errorHandler, string type, int priority);
        public abstract void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, EventHandler errorHandler, string type, int priority, ICardParserSettings settings);

        public void Attach()
        {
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
            Log.Debug("Claiming processors");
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
            PluginManager.LoadLibs(externalProcessors, pluginsDir);
            foreach (var processor in externalProcessors)
            {
                bool active = processor.CheckIsActive(config);
                Log.DebugFormat("New processor [{0}] is active: [{1}]", processor.GetType(), active);
                if (active)
                {
                    processors.Add(processor);
                }
            }
        }
    }
}