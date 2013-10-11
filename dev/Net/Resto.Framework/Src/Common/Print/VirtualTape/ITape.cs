using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using Resto.CashServer.Agent.Print.Alignment;
using Resto.CashServer.Agent.Print.Tags;
using Resto.CashServer.Agent.Print.TextBlockFormatters;
using Resto.Framework.Common.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.VirtualTape
{
    public interface ITape
    {
        IAlign Align { get; }
        Font CurrentFont { get; }
        string FillSymbols { get; set; }
        FontPack Fonts { get; }
        ICharWidthProvider CharWidthProvider { get; }
        IAutoReplaceProvider AutoReplaceProvider { get; }
        ITextBlockFormatter TextBlockFormatter { get; set; }
        int TotalLength { get; }
        bool RightToLeftSupported { get; }

        void AppendTextBlock(string s);
        void AppendRawLine(string s);
        void Clean();
        void Print(XmlNode node, Dictionary<string, ITag> tags);
        void Print(XNode node, Dictionary<string, ITag> tags);
        List<string> GetLines();
        void NewLine();
        void NewParagraph();
        void Pagecut();
        void Reset();
        void SetAlign(IAlign align);
        void SetFont(Font font);
        void AppendLineWithoutFormatting(string s);
        void StartNewLineWithFontEsc();
    }
}
