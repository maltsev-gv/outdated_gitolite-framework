namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class LeftPair : Table
    {
        public LeftPair(string leftContent, string rightContent)
            : base(GetColumns(), new Cells(new TextCell(leftContent), new TextCell(rightContent)))
        {
        }

        private static Columns GetColumns()
        {
            return new Columns(new Column(AlignAttr.Left, new AutoWidthAttr()), new Column(AlignAttr.Left));
        }
    }
}
