using System;

namespace Resto.Framework.Common.BarCode
{
    public static class BarCodeHelper
    {
        /// <summary>
        /// Является ли штрих-код внутренним кодом iiko
        /// </summary>
        /// <param name="barcode">Штрих-код</param>
        /// <returns></returns>
        public static bool IsInternalIIKOBarCode(BarCode barcode)
        {
            return (barcode.IsValid && (barcode as EAN13BarCode != null))
                       ? (barcode as EAN13BarCode).DataWithoutControlSum[0] == BarCodeInfo.InnerEAN13Prefix
                       : false;
        }

        /// <summary>
        /// Получаем тип внутреннего ресто-кода
        /// </summary>
        /// <param name="barcode"></param>
        /// <returns></returns>
        public static RestoBarCodeType? GetRestoBarCodeType(BarCode barcode)
        {
            /// Если код не внутренний, то никакого типа быть не может
            if (!IsInternalIIKOBarCode(barcode))
            {
                return null;
            }

            if (barcode as UPCEANBaseBarCode != null)
            {
                switch ((barcode as UPCEANBaseBarCode).Data[1])
                {
                    case '0':
                        return RestoBarCodeType.ORDER;
                    default:
                        return null;
                }
            }

            return null;
        }

        /// <summary>
        /// Получаем хэш-код из штрих-кода
        /// </summary>
        /// <param name="barcode"></param>
        /// <returns></returns>
        public static int? GetHashFromRestoBarCode(BarCode barcode)
        {
            if (!IsInternalIIKOBarCode(barcode) || barcode as EAN13BarCode == null)
            {
                return null;
            }

            string hashCode = (barcode as LinearBarCode).DataWithoutControlSum.Substring(2, 10);

            UInt32 result;
            if (!UInt32.TryParse(hashCode, out result))
            {
                return null;
            }

            return (int) result;
        }
    }
}
