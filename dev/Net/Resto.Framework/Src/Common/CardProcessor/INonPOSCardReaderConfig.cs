using System.Collections.Generic;

namespace Resto.Framework.Common.CardProcessor
{
    public interface INonPOSCardReaderConfig
    {
        List<int> CardReaderPrefix { get; set; }
        List<int> CardReaderSuffix { get; set; }
        bool IsUnicode { get; set; }
        uint Timeout { get; set; }
    }
}