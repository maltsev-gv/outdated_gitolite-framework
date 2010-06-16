using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>Толщина пустой границы между ячейками.</summary>
    public class CellSpacingAttr : XAttribute
    {
        public CellSpacingAttr(int value) : base(TagTable.CELLSPACING_ATTR, value) { }
    }
}
