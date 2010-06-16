using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>Заполнение пустого пространства символами (по умолчанию '-').</summary>
    public class Fill : XElement
    {
        private XAttribute symbolsAttribute;
        private const string defaultSymbols = ".";

        protected Fill(string name, string symbol)
            : base(name)
        {
            addSymbolAttribute(symbol);
        }

        public string Symbols
        {
            get { return symbolsAttribute.Value; }
            set { symbolsAttribute.Value = value; }
        }

        public Fill()
            : base(TagFill.Fill.Name)
        {
            addSymbolAttribute(defaultSymbols);
        }

        public Fill(string symbol)
            : base(TagFill.Fill.Name)
        {
            addSymbolAttribute(symbol);
        }

        public Fill(object content)
            : base(TagFill.Fill.Name, content)
        {
            addSymbolAttribute(defaultSymbols);
        }

        public Fill(params object[] content)
            : base(TagFill.Fill.Name, content)
        {
            addSymbolAttribute(defaultSymbols);
        }

        public Fill(string symbol, object content)
            : base(TagFill.Fill.Name, content)
        {
            addSymbolAttribute(symbol);
        }

        public Fill(string symbol, params object[] content)
            : base(TagFill.Fill.Name, content)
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
