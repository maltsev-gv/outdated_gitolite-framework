using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Pair : Table
    {
        public Pair(string leftContent, string rightContent)
            : base(GetColumns(false), new Cells(new TextCell(leftContent), new TextCell(rightContent)))
        {
        }

        private static Columns GetColumns(bool fitLeft)
        {
            return fitLeft
                ? new Columns(new FitToContentColumn(new AlignAttr("left")), new Column(new AlignAttr("right")))
                : new Columns(new Column(new AlignAttr("left")), new FitToContentColumn(new AlignAttr("right")));
        }
    }
}
