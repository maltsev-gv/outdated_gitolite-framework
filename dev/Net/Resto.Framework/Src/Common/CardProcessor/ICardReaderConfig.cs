using System.Collections.Generic;

namespace Resto.Framework.Common.CardProcessor
{
    public interface ICardReaderConfig : IPOSCardReaderConfig, INonPOSCardReaderConfig
    {
        bool IsPOSCardReader { get; set; }
        bool Configured { get; set; }
        void Save();
        string KodosPortName { get; set; }
        List<string> OPOSBarcodeScanerName { get; set; }
        List<string> ComBarcodeScanerPort { get; set; }
        bool UseKeyboardBarcodeScaner { get; set; }
        string ComIikoCardPort { get; set; }
    }
}
