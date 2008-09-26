using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.TextBlockFormatters
{
    public interface ITextBlockFormatter
    {
        void Format(ITextBlock textBlock, string text);
    }
}
