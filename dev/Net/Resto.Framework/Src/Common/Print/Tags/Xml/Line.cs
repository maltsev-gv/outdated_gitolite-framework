namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>Заполнение строки символами (по умолчанию '-').</summary>
    public class Line : Fill
    {
        public Line() : base(TagDoc.LINE_TAG, "-") { }
    }
}
