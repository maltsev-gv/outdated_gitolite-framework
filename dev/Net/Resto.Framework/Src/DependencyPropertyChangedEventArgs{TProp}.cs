using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace Resto.Framework
{
    public class DependencyPropertyChangedEventArgs<TProp>
    {
        public DependencyPropertyChangedEventArgs(DependencyPropertyChangedEventArgs baseArgs)
        {
            OldValue = (TProp)baseArgs.OldValue;
            NewValue = (TProp)baseArgs.NewValue;
            Property = baseArgs.Property;
        }

        public TProp OldValue { get; private set; }
        public TProp NewValue { get; private set; }
        public DependencyProperty Property { get; private set; }
    }
}
