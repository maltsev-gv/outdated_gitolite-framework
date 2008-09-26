using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Fill : XElement
    {
        private XAttribute symbolsAttribute;
        private const string defaultSymbols = ".";

        public string Symbols
        {
            get
            {
                return symbolsAttribute.Value;
            }
            set
            {
                symbolsAttribute.Value = value;
            }
        }

        public Fill()
            : base(TagFill.Instance.Name)
        {
            addSymbolAttribute(defaultSymbols);
        }

        public Fill(string symbol)
            : base(TagFill.Instance.Name)
        {
            addSymbolAttribute(symbol);
        }

        public Fill(object content)
            : base(TagFill.Instance.Name, content)
        {
            addSymbolAttribute(defaultSymbols);
        }

        public Fill(params object[] content)
            : base(TagFill.Instance.Name, content)
        {
            addSymbolAttribute(defaultSymbols);
        }

        public Fill(string symbol, object content)
            : base(TagFill.Instance.Name, content)
        {
            addSymbolAttribute(symbol);
        }

        public Fill(string symbol, params object[] content)
            : base(TagFill.Instance.Name, content)
        {
            addSymbolAttribute(symbol);
        }

        private void addSymbolAttribute(string value)
        {
            symbolsAttribute = new XAttribute(TagFill.SYMBOLS_ATTRIBUTE, value);
            Add(symbolsAttribute);
        }
    }
}
