using System.Text;
using Resto.Framework.Common.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Alignment
{
    public interface IAlign
    {
        void Format(StringBuilder line, int tapeCurrentWidth, string fillSymbols, ICharWidthProvider charWidthProvider);
    }
}
