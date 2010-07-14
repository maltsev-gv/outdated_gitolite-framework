using System;
using System.Linq;
using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>Ячейка с возможностью измерения ширины содержимого. Может содержать только строки.</summary>
    public class TextCell : Cell
    {
        public TextCell(string text, params XAttribute[] attributes) : base(TagTable.TEXTCELL_TAG, text, attributes)
        {
            if (attributes.Any(attr => attr is ColSpanAttr))
                throw new NotSupportedException("ColSpan on TextCell not supported");
        }
    }
}
