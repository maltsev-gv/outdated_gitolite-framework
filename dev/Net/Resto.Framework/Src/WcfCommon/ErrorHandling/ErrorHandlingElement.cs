using System;
using System.ServiceModel.Configuration;

namespace Resto.Framework.WcfCommon.ErrorHandling
{
    public sealed class ErrorHandlingElement : BehaviorExtensionElement
    {
        protected override object CreateBehavior()
        {
            return new ErrorHandlingBehavior();
        }

        public override Type BehaviorType
        {
            get { return typeof(ErrorHandlingBehavior); }
        }
    }
}