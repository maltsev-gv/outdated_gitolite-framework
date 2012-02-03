using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Disposables;
using System.Windows;
using System.Windows.Data;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public sealed class HandleChangesPropertyMetadata : FrameworkPropertyMetadata
    {
        private static readonly Dictionary<DependencyProperty, EventHandlerSet> AllPropertiesHandlers = new Dictionary<DependencyProperty, EventHandlerSet>();
        private EventHandlerSet propertyHandlers;
        private PropertyChangedCallback propertyChangedCallbackInternal;

        #region Ctors
        [PublicAPI]
        public HandleChangesPropertyMetadata()
        {}

        [PublicAPI]
        public HandleChangesPropertyMetadata(object defaultValue)
            : base(defaultValue)
        {}

        [PublicAPI]
        public HandleChangesPropertyMetadata(object defaultValue, FrameworkPropertyMetadataOptions flags)
            : base(defaultValue, flags)
        {}

        [PublicAPI]
        public HandleChangesPropertyMetadata(object defaultValue, PropertyChangedCallback propertyChangedCallback)
            : base(defaultValue, propertyChangedCallback)
        {}

        [PublicAPI]
        public HandleChangesPropertyMetadata(PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback)
            : base(propertyChangedCallback, coerceValueCallback)
        {}

        [PublicAPI]
        public HandleChangesPropertyMetadata(object defaultValue, FrameworkPropertyMetadataOptions flags, PropertyChangedCallback propertyChangedCallback)
            : base(defaultValue, flags, propertyChangedCallback)
        {}

        [PublicAPI]
        public HandleChangesPropertyMetadata(CoerceValueCallback coerceValueCallback)
            : base(null, coerceValueCallback)
        {}

        [PublicAPI]
        public HandleChangesPropertyMetadata(PropertyChangedCallback propertyChangedCallback)
            : base(propertyChangedCallback)
        {}

        [PublicAPI]
        public HandleChangesPropertyMetadata(object defaultValue, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback)
            : base(defaultValue, propertyChangedCallback, coerceValueCallback)
        {}

        [PublicAPI]
        public HandleChangesPropertyMetadata(object defaultValue, FrameworkPropertyMetadataOptions flags, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback)
            : base(defaultValue, flags, propertyChangedCallback, coerceValueCallback)
        {}

        [PublicAPI]
        public HandleChangesPropertyMetadata(object defaultValue, FrameworkPropertyMetadataOptions flags, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback,
                                             bool isAnimationProhibited)
            : base(defaultValue, flags, propertyChangedCallback, coerceValueCallback, isAnimationProhibited)
        {}

        [PublicAPI]
        public HandleChangesPropertyMetadata(object defaultValue, FrameworkPropertyMetadataOptions flags, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback,
                                             bool isAnimationProhibited, UpdateSourceTrigger defaultUpdateSourceTrigger)
            : base(defaultValue, flags, propertyChangedCallback, coerceValueCallback, isAnimationProhibited, defaultUpdateSourceTrigger)
        {}
        #endregion

        protected override void OnApply(DependencyProperty dp, Type targetType)
        {
            if (targetType != null && !AllPropertiesHandlers.TryGetValue(dp, out propertyHandlers))
            {
                propertyHandlers = new EventHandlerSet();
                propertyChangedCallbackInternal = PropertyChangedCallback;
                PropertyChangedCallback = OnPropertyChanged;
                AllPropertiesHandlers.Add(dp, propertyHandlers);
            }

            base.OnApply(dp, targetType);
        }

        private void OnPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (propertyChangedCallbackInternal != null)
                propertyChangedCallbackInternal(d, e);

            propertyHandlers.CallHandlers(d, e);
        }

        public static IDisposable Subscribe(DependencyProperty dp, Type type, DependencyPropertyChangedEventHandler handler)
        {
            EventHandlerSet ehs;
            if (!AllPropertiesHandlers.TryGetValue(dp, out ehs))
                throw new ArgumentException(string.Format("DependencyProperty {0} has no owner type with HandleChangesPropertyMetadata metadata type", dp.Name), "dp");
            return ehs.Subscribe(type, handler);
        }

        private sealed class EventHandlerSet
        {
            private readonly Cache<Type, TypeHandlers> handlersCache;

            public EventHandlerSet()
            {
                handlersCache = new Cache<Type, TypeHandlers>(HandlersCacheEvaluator);
            }

            public IDisposable Subscribe(Type type, DependencyPropertyChangedEventHandler handler)
            {
                return handlersCache[type].AddHandler(handler);
            }

            public void CallHandlers(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
            {
                var typeHandlers = handlersCache[dependencyObject.DependencyObjectType.SystemType];

                var typeHierarchy = typeHandlers.TypeHierarchy;
                var handlersToCall = new DependencyPropertyChangedEventHandler[typeHierarchy.Length + 1][];
                handlersToCall[0] = typeHandlers.Handlers;

                for (var i = 0; i < typeHierarchy.Length; i++)
                    handlersToCall[i + 1] = typeHierarchy[i].Handlers;

                // ReSharper disable ForCanBeConvertedToForeach
                for (var i = 0; i < handlersToCall.Length; i++)
                {
                    var currentTypeHandlers = handlersToCall[i];
                    for (var j = 0; j < currentTypeHandlers.Length; j++)
                        currentTypeHandlers[j](dependencyObject, args);
                }
                // ReSharper restore ForCanBeConvertedToForeach
            }

            private TypeHandlers HandlersCacheEvaluator(Type type)
            {
                return type.IsInterface
                    ? new TypeHandlers(new TypeHandlers[0])
                    : new TypeHandlers(GetHierarchy(type).Select(t => handlersCache[t]).ToArray());
            }

            private static IEnumerable<Type> GetHierarchy(Type type)
            {
                foreach (var i in type.GetInterfaces())
                    yield return i;

                type = type.BaseType;
                while (type != null)
                {
                    yield return type;
                    type = type.BaseType;
                }
            }

            private sealed class TypeHandlers
            {
                public readonly TypeHandlers[] TypeHierarchy;
                private readonly LinkedList<DependencyPropertyChangedEventHandler> handlers = new LinkedList<DependencyPropertyChangedEventHandler>();

                public TypeHandlers(TypeHandlers[] typeHandlers)
                {
                    TypeHierarchy = typeHandlers;
                }

                private DependencyPropertyChangedEventHandler[] handlersCache;
                public DependencyPropertyChangedEventHandler[] Handlers
                {
                    get { return handlersCache ?? (handlersCache = handlers.ToArray()); }
                }

                public IDisposable AddHandler(DependencyPropertyChangedEventHandler handler)
                {
                    var node = handlers.AddLast(handler);
                    handlersCache = null;

                    return Disposable.Create(() =>
                    {
                        handlersCache = null;
                        handlers.Remove(node);
                    });
                }
            }
        }
    }
}