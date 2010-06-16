using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>Таблица с ячейками, расположенными в столбцах и строках.</summary>
    public class Table : XElement
    {
        public Table(Columns collumns, Cells cells) : base(TagTable.Instance.Name, collumns, cells) { }
    }
}
