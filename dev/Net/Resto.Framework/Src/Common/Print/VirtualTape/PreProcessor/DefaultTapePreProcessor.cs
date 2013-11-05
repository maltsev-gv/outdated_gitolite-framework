using System.Xml;


namespace Resto.CashServer.Agent.Print.VirtualTape
{
    /// <summary>
    /// Препроцессор, обрабатываюший документ по умолчанию
    /// </summary>
    public class DefaultTapePreProcessor : BaseTapePreProcessor
    {
        public override void Process(XmlNode document)
        {
            foreach (XmlNode childNode in document.ChildNodes)
            {
                if (childNode.NodeType == XmlNodeType.Element)
                {
                    Process(childNode);
                }
                else if (childNode.NodeType == XmlNodeType.Text)
                {
                    childNode.InnerText = "message";
                }
            }
        }
    }
}
