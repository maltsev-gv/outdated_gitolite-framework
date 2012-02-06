using System;
using System.Runtime.Serialization;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Ќе настроена карта приготовлени€ блюда
    /// </summary>
    [Serializable]
    public class CookingPlaceTypeNotConfiguredException : RestoException
    {
        public CookingPlaceTypeNotConfiguredException()
        {
        }

        public CookingPlaceTypeNotConfiguredException(string message)
            : base(message)
        {
        }


        public CookingPlaceTypeNotConfiguredException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        protected CookingPlaceTypeNotConfiguredException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}