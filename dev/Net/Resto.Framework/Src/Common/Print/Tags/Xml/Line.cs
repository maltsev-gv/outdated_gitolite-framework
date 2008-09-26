namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>
    /// solid line
    /// </summary>
    public class Line : Fill
    {
        public Line()
            : base(new Np())
        {
            Symbols = "-";
        }
    }
}
