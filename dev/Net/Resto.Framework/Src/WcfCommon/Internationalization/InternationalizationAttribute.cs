using System;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using System.ServiceModel.Description;

namespace Resto.Framework.Src.WcfCommon.Internationalization
{
    public sealed class InternationalizationAttribute : Attribute, IOperationBehavior
    {
        public string Locale { get; set; }
        public string TimeZone { get; set; }

        #region IOperationBehavior Members

        public void AddBindingParameters(OperationDescription operationDescription, BindingParameterCollection bindingParameters)
        {
        }

        public void ApplyClientBehavior(OperationDescription operationDescription, ClientOperation clientOperation)
        {
            clientOperation.Parent.MessageInspectors.Add(new InternationalizationMessageInspector(Locale, TimeZone)); 
        }

        public void ApplyDispatchBehavior(OperationDescription operationDescription, DispatchOperation dispatchOperation)
        {
            dispatchOperation.Parent.MessageInspectors.Add(new InternationalizationMessageInspector()); 
        }
        
        public void Validate(OperationDescription operationDescription)
        {
        }
        #endregion

    }

}
