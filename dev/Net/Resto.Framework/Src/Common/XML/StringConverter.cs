namespace Resto.Framework.Xml
{
    public class StringConverter : AtomConverter
    {
        public override object Parse(string text)
        {
            return text;
        }
    }
}