using System.Xml.Linq;
using JetBrains.Annotations;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>Столбец таблицы.</summary>
    public sealed class Column : ColumnBase
    {
        public Column([NotNull] params XAttribute[] attributes)
            : base(TagTable.COLUMN_TAG, attributes)
        { }
    }
}