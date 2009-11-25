namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Pair : Table
    {
        public Pair(string leftContent, string rightContent)
            : this(leftContent, rightContent, false)
        { }

        public Pair(string leftContent, string rightContent, bool fitLeft)
            : base(GetColumns(fitLeft), new Cells(new TextCell(leftContent), new TextCell(rightContent)), true)
        { }

        private static Columns GetColumns(bool fitLeft)
        {
            return fitLeft
                ? new Columns(new FitToContentColumn(new AlignAttr("left")), new Column(new AlignAttr("right")))
                : new Columns(new Column(new AlignAttr("left")), new FitToContentColumn(new AlignAttr("right")));
        }
    }
}
