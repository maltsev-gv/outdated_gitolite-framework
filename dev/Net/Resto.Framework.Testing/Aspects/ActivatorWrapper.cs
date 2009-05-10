using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Activation;
using System.Text;

namespace Resto.Framework.Testing.Aspects
{
    internal class ActivatorWrapper : IActivator
    {
        private IActivator Activator { get; set; }

        public ActivatorWrapper(IActivator activator)
        {
            Activator = activator;
        }
        
        [ComVisible(true)]
        public IConstructionReturnMessage Activate(IConstructionCallMessage msg)
        {
            var returnMessage = Activator.Activate(msg);
            return returnMessage;
        }

        public IActivator NextActivator
        {
            get { return Activator.NextActivator; }
            set { Activator.NextActivator = value; }
        }

        public ActivatorLevel Level
        {
            get { return Activator.Level; }
        }
    }
}
