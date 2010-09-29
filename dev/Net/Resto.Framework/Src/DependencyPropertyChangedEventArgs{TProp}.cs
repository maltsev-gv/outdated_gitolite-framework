using System;
using System.Windows;

namespace Resto.Framework
{
    public abstract class DpChangedBaseEventArgs : EventArgs
    {
        public abstract object OldValueUntyped { get; }
        public abstract object NewValueUntyped { get; }
        public abstract DependencyProperty Property { get; protected set; }
    }

    public sealed class DpChangedEventArgs<TProp> : DpChangedBaseEventArgs
    {
        public DpChangedEventArgs(DependencyPropertyChangedEventArgs baseArgs)
        {
            OldValue = (TProp)baseArgs.OldValue;
            NewValue = (TProp)baseArgs.NewValue;
            Property = baseArgs.Property;
        }

        public TProp OldValue { get; private set; }
        public TProp NewValue { get; private set; }
        public override DependencyProperty Property { get; protected set; }
        public override object OldValueUntyped { get { return OldValue; } }
        public override object NewValueUntyped { get { return NewValue; } }
    }

    public delegate void DpChangedEventHandler<TProp>(object sender, DpChangedEventArgs<TProp> args);
}
