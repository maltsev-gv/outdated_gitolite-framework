using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resto.CashServer.Agent.Print.Tags.Xml;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class LeftPair : Table
    {
        public LeftPair(string leftContent, string rightContent)
            : base(GetColumns(), new Cells(new TextCell(leftContent), new TextCell(rightContent)), true)
        {
        }

        private static Columns GetColumns()
        {
            return new Columns(new FitToContentColumn(new AlignAttr("left")), new Column(new AlignAttr("left")));
        }
    }
}
