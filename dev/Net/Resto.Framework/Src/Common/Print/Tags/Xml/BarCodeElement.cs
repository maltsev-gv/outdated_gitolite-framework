using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>
    /// xml-элемент Штрих-код
    /// </summary>
    public class BarCodeElement : XElement
    {
        /// <summary>
        /// Аттрибут штрих-код (данные штрих-кода)
        /// </summary>
        private XAttribute barCodeAttribute;

        public string BarCodeData
        {
            get
            {
                return barCodeAttribute.Value;
            }
            set
            {
                barCodeAttribute.Value = value;
            }
        }

        public BarCodeElement()
            : base(TagBarCode.Instance.Name)
        {
            addBarCodeAttribute(string.Empty);
        }

        public BarCodeElement(string barCode)
            : base(TagBarCode.Instance.Name)
        {
            addBarCodeAttribute(barCode);
        }

        public BarCodeElement(object content)
            : base(TagBarCode.Instance.Name, content)
        {
            addBarCodeAttribute(string.Empty);
        }

        public BarCodeElement(params object[] content)
            : base(TagBarCode.Instance.Name, content)
        {
            addBarCodeAttribute(string.Empty);
        }

        public BarCodeElement(string barCode, object content)
            : base(TagBarCode.Instance.Name, content)
        {
            addBarCodeAttribute(barCode);
        }

        public BarCodeElement(string barCode, params object[] content)
            : base(TagBarCode.Instance.Name, content)
        {
            addBarCodeAttribute(barCode);
        }

        private void addBarCodeAttribute(string value)
        {
            barCodeAttribute = new XAttribute(TagBarCode.BARCODE_ATTRIBUTE, value);
            Add(barCodeAttribute);
        }
    }
}
