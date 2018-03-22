using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Resto.Framework.Common.Helpers;
using log4net;

namespace Resto.Framework.Common.CardProcessor
{
    using CardRollFailedHandler = EventHandler<EventArgs<object>>;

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
        private readonly List<CardRollFailedHandler> failedHandlers = new List<CardRollFailedHandler>();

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

            foreach (var processor in processors)
            {
                Log.DebugFormat("Unsubscribing processor [{0}]", processor.GetType());
                processor.CardRollSucceeded -= ProcessorOnCardRolledHandler;
                processor.CardRollStarted -= CardRollStartedHandler;
                processor.CardRollCompleted -= CardRollCompletedHandler;
                processor.CardRollFailed -= CardRollFailedHandler;
            }

            processors.Clear();

            AddExternalCardProcessors(config);

            foreach (var processor in processors)
            {
                Log.DebugFormat("Subscribing processor [{0}]", processor.GetType());
                try
                {
                    processor.Configurate(config);
                    processor.CardRollSucceeded += ProcessorOnCardRolledHandler;
                    processor.CardRollStarted += CardRollStartedHandler;
                    processor.CardRollCompleted += CardRollCompletedHandler;
                    processor.CardRollFailed += CardRollFailedHandler;
                }
                catch (Exception ex)
                {
                    Log.Error("Failed to configure processor", ex);
                }
            }
        }

        protected abstract void ProcessorOnCardRolledHandler(object sender, EventArgs<MagnetTrackData> e);
        protected abstract void ProcessorOnErrorEvent(object sender, EventArgs<object> e);

        private void CardRollFailedHandler(object sender, EventArgs<object> e)
        {
            UiDispatcher.Execute(() =>
            {
                foreach (var handler in failedHandlers.ToList())
                {
                    handler(sender, e);
                }
                ProcessorOnErrorEvent(sender, e);
            });
        }

        private void CardRollCompletedHandler(object sender, EventArgs e)
        {
            UiDispatcher.Execute(() =>
            {
                foreach (var handler in completedHandlers.ToList())
                {
                    handler(sender, e);
                }
            });
        }

        private void CardRollStartedHandler(object sender, EventArgs e)
        {
            UiDispatcher.Execute(() =>
            {
                foreach (var handler in startHandlers.ToList())
                {
                    handler(sender, e);
                }
            });
        }

        public void AddCardRollCompletedHandler(EventHandler cardRollCompletedHandler)
        {
            completedHandlers.Add(cardRollCompletedHandler);
        }

        public void RemoveCardRollCompletedHandler(EventHandler cardRollCompletedHandler)
        {
            if (completedHandlers.Contains(cardRollCompletedHandler))
            {
                completedHandlers.Remove(cardRollCompletedHandler);
            }
        }

        public void AddCardRollFailedHandler(CardRollFailedHandler cardRollFailedHandler)
        {
            failedHandlers.Add(cardRollFailedHandler);
        }

        public void RemoveCardRollFailedHandler(CardRollFailedHandler cardRollFailedHandler)
        {
            if (failedHandlers.Contains(cardRollFailedHandler))
            {
                failedHandlers.Remove(cardRollFailedHandler);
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
        public abstract void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, CardRollFailedHandler errorHandler, string type);
        public abstract void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, CardRollFailedHandler failedHandler, string type, int priority);
        public abstract void AddMultCardRolledHandler(EventHandler<MultCardRolledEventArgs> multCardRolledHandler, IEnumerable<SubCardHandlerInfo> types);
        public abstract void AddMultCardRolledHandler(EventHandler<MultCardRolledEventArgs> multCardRolledHandler, CardRollFailedHandler errorHandler, IEnumerable<SubCardHandlerInfo> types, int priority);
        public abstract void RemoveMultCardRolledHandler(EventHandler<MultCardRolledEventArgs> successHandler);
        public abstract void RemoveCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler);

        public void Attach()
        {
            foreach (var processor in processors)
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
            foreach (var processor in processors)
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
            var pluginsDir = String.IsNullOrEmpty(Assembly.GetExecutingAssembly().Location)
                                    ? AppDomain.CurrentDomain.BaseDirectory
                                    : Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            Log.InfoFormat("CardProcessor plugin dir [{0}]", pluginsDir);
            pluginsDir = Path.Combine(pluginsDir, ProcessorsFolder);
            LibsLoader.LoadLibs(externalProcessors, pluginsDir);
            foreach (var processor in externalProcessors)
            {
                var active = processor.CheckIsActive(config);
                Log.DebugFormat("New processor [{0}] is active: [{1}]", processor.GetType(), active);
                if (active)
                {
                    processors.Add(processor);
                }
            }
        }

        public abstract IDisposable CreateProcessorPriorityThresholdHolder(int priorityThreshold);
    }
}