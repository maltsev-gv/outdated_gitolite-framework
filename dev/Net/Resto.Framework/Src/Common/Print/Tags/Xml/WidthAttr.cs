using System.Globalization;
using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>Ширина столбца таблицы.</summary>
    public sealed class WidthAttr : XAttribute
    {
        public WidthAttr(int value) : base(TagTable.WIDTH_ATTRIBUTE, value.ToString(CultureInfo.InvariantCulture)) { }
    }
}
