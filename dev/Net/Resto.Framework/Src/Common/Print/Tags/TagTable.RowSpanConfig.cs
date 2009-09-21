using System.Collections.Generic;
using System.Linq;

namespace Resto.CashServer.Agent.Print.Tags
{
    public partial class TagTable
    {
        private class IntArrayComparer : IEqualityComparer<List<int>>
        {
            public bool Equals(List<int> x, List<int> y)
            {
                return x.SequenceEqual(y);
            }

            public int GetHashCode(List<int> obj)
            {
                return obj[0].GetHashCode();
            }
        }
    }
}
