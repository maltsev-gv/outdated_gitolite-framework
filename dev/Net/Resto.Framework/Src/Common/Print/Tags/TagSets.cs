using System.Collections.Generic;
using System.Linq;

namespace Resto.CashServer.Agent.Print.Tags
{
    public static class TagSets
    {
        private static Dictionary<string, ITag> tagsDictionary;

        private static readonly ITag[] fullSet = new ITag[]
        {
             TagAlign.Center,
             TagAlign.Justify,
             TagAlign.Left,
             TagAlign.Right,
             TagBr.Instance,
             TagDoc.Instance,
             TagFill.Instance,
             TagNp.Instance,
             TagFont.F0,
             TagFont.F1,
             TagFont.F2,
             TagFormatter.Cut,
             TagFormatter.Split,
             TagFormatter.Wrap,
             TagTable.Instance,
             TagBarCode.Instance
        };

        public static Dictionary<string, ITag> Full
        {
            get
            {
                if (tagsDictionary == null)
                {
                    tagsDictionary = fullSet.ToDictionary(tag => tag.Name);
                }
                return tagsDictionary;
            }
        }
    }
}
