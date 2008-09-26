using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class FitToContentColumn : Column
    {
        public int MinWidth { get; set; }
        public int MaxWidth { get; set; }

        public FitToContentColumn(params XAttribute[] content) 
            : base(content)
        {
            MinWidth = 1;
            MaxWidth = int.MaxValue;
        }
    }
}
