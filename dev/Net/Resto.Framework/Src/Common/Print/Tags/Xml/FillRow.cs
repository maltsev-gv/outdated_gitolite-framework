using System.Collections.Generic;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class FillRow : List<Cell>
    {
        public string FillString { get; private set; }

        public FillRow(int columns)
            : base(columns)
        {
            Add(new Cell(new Np()));
            for (int i = 1; i < columns; i++)
                Add(new Cell());
        }

        public FillRow(int columns, string fillString)
            : base(columns)
        {
            FillString = fillString;
            for (int i = 0; i < columns; i++)
                Add(new Cell(new Line { Symbols = fillString }));
        }
    }
}
