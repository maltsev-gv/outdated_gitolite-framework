using System.Text;

namespace Resto.CashServer.Agent.Print.Alignment
{
    public class AlignLeft : AlignBase
    {
        public static readonly AlignLeft Instance;

        private AlignLeft() { }

        static AlignLeft()
        {
            Instance = new AlignLeft();
        }

        public override void Format(StringBuilder line, int width, string fillSymbols)
        {
            Fill(line, line.Length, width - line.Length, fillSymbols);
        }
    }
}
