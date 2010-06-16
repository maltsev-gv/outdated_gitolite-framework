namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Pair : Table
    {
        public Pair(string leftContent, string rightContent)
            : this(leftContent, rightContent, false)
        { }

        public Pair(string leftContent, string rightContent, bool fitLeft)
            : base(GetColumns(fitLeft), new Cells(new TextCell(leftContent), new TextCell(rightContent)))
        { }

        private static Columns GetColumns(bool fitLeft)
        {
            return fitLeft
                ? new Columns(new Column(AlignAttr.Left, new AutoWidthAttr()), new Column(AlignAttr.Right))
                : new Columns(new Column(AlignAttr.Left), new Column(AlignAttr.Right, new AutoWidthAttr()));
        }
    }
}
