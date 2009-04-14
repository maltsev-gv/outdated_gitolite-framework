using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using Resto.CashServer.Agent.Print.Alignment;
using Resto.CashServer.Agent.Print.Tags;
using Resto.CashServer.Agent.Print.TextBlockFormatters;

namespace Resto.CashServer.Agent.Print.VirtualTape
{
    public interface ITape
    {
        IAlign Align { get; }
        Font CurrentFont { get; }
        string FillSymbols { get; set; }
        FontPack Fonts { get; }
        ITextBlockFormatter TextBlockFormatter { get; set; }
        int TotalLength { get; }
        BarCodeFormatter BarCodeFormatter { get; }

        void AppendTextBlock(string s);
        void AppendLineWithoutFormatting(string s);
        void Clean();
        void Print(XmlNode node, Dictionary<string, ITag> tags);
        void Print(XNode node, Dictionary<string, ITag> tags);
        List<string> GetLines();
        void NewLine();
        void NewParagraph();
        void Reset();
        void SetAlign(IAlign align);
        void SetFont(Font font);
        void AddBarCode(string data);
    }
}
