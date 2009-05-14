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
    public class CardProcessorBase : ICardProcessor
    {
        private static readonly ILog LOG = LogFactory.Instance.GetLogger(typeof(CardProcessorBase));

        protected readonly Dictionary<string, Stack<Pair<EventHandler<EventArgs<ICardInfo>>, EventHandler>>> handlers =
            new Dictionary<string, Stack<Pair<EventHandler<EventArgs<ICardInfo>>, EventHandler>>>();

        protected readonly List<IProcessor> processors = new List<IProcessor>();
        private bool claimed;

        private const string PROCESSORS_FOLDER = "Processors";

        public bool Enabled
        {
            get { return processors.All(processor => processor.Enabled); }
            set { processors.ForEach(processor => processor.Enabled = value); }
        }

        public void AddCardRolledHandler(EventHandler<EventArgs<ICardInfo>> onCardRolledEvent, string type)
        {
            AddCardRolledHandler(onCardRolledEvent, null, type);
        }

        ///<summary>
        ///
        ///</summary>
        ///<param name="onCardRolledEvent"></param>
        /// <param name="errorHandler"></param>
        ///<param name="type"></param>
        public void AddCardRolledHandler(EventHandler<EventArgs<ICardInfo>> onCardRolledEvent, EventHandler errorHandler,
                                         string type)
        {
            if (!handlers.ContainsKey(type))
            {
                handlers[type] = new Stack<Pair<EventHandler<EventArgs<ICardInfo>>, EventHandler>>();
            }
            handlers[type].Push(new Pair<EventHandler<EventArgs<ICardInfo>>, EventHandler>(onCardRolledEvent,
                                                                                           errorHandler));
            if (!claimed)
            {
                processors.ForEach(processor => processor.Claim());
            }
            claimed = true;
        }

        ///<summary>
        ///
        ///</summary>
        ///<param name="onCardRolledEvent"></param>
        public void RemoveCardRolledHandler(EventHandler<EventArgs<ICardInfo>> onCardRolledEvent)
        {
            foreach (var stack in handlers.Values)
            {
                if (stack.Count > 0 && Equals(stack.Peek().First, onCardRolledEvent))
                {
                    stack.Pop();
                }
            }
            if (claimed && handlers.Sum(stack => stack.Value.Count) == 0)
            {
                processors.ForEach(processor => processor.Release());
                claimed = false;
            }
        }

        public void AddErrorHandler(EventHandler<EventArgs<string>> onErrorEvent)
        {
            errorHandlers += onErrorEvent;
        }

        ///<summary>
        ///
        ///</summary>
        public void Attach()
        {
            LOG.DebugFormat("Attach called. Enabled=[{0}]", Enabled);
            if (Enabled) return;
            foreach (IProcessor processor in processors)
            {
                LOG.DebugFormat("Attaching processor [{0}]", processor.GetType());
                processor.Attach();
                processor.Enabled = true;
            }
        }

        ///<summary>
        ///
        ///</summary>
        public void Detach()
        {
            LOG.DebugFormat("Detach called. Enabled=[{0}]", Enabled);
            if (!Enabled) return;
            foreach (IProcessor processor in processors)
            {
                LOG.DebugFormat("Detaching processor [{0}]", processor.GetType());
                processor.Detach();
                processor.Enabled = false;
            }
        }

        protected virtual event EventHandler<EventArgs<string>> errorHandlers;

        protected void AddExternalCardProcessors(ICardReaderConfig config)
        {
            var externalProcessors = new List<IProcessor>();
            string pluginsDir = String.IsNullOrEmpty(Assembly.GetExecutingAssembly().Location)
                                    ? AppDomain.CurrentDomain.BaseDirectory
                                    : Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            pluginsDir = Path.Combine(pluginsDir, PROCESSORS_FOLDER);
            PluginManager.LoadLibs(externalProcessors, pluginsDir, true);
            foreach (var processor in externalProcessors)
            {
                if (processor.IsActive(config))
                {
                    processors.Add(processor);
                }
            }
        }
    }
}