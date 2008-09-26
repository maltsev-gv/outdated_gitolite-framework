using System.Collections.Generic;
using System.Xml;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    public interface ITag
    {
        string Name { get; }
        void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags);
    }
}
