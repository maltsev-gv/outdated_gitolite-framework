using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Resto.CashServer.Agent.Print.Alignment
{
    public class AlignJustify : AlignBase
    {
        private const string SPACE = " ";

        public static readonly AlignJustify Instance;
        private static readonly char[] NoBreakSpace;

        private AlignJustify() { }

        static AlignJustify()
        {
            Instance = new AlignJustify();
            NoBreakSpace = new[] { '\u00A0', '\u202F', '\u2060', '\uFEFF' };
        }
        
        public override void Format(StringBuilder line, int width, string fillSymbols)
        {
            List<int> spacePositions = GetSpacePositions(line);
            if (spacePositions.Count == 0)
            {
                AlignLeft.Instance.Format(line, width, fillSymbols);
            }
            else
            {
                var spacesToAdd = (width - line.Length)/spacePositions.Count;
                var needAdditionalSpace = width - line.Length - spacePositions.Count*spacesToAdd;
                for (var i = spacePositions.Count - 1; i >= spacePositions.Count - needAdditionalSpace; i--)
                {
                    line.Insert(spacePositions[i], SPACE, spacesToAdd + 1);
                }
                for (var i = spacePositions.Count - needAdditionalSpace - 1; i >= 0; i--)
                {
                    line.Insert(spacePositions[i], SPACE, spacesToAdd);
                }
            }
        }

        private static List<int> GetSpacePositions(StringBuilder line)
        {
            var spaces = new List<int>();
            for (var i = 0; i < line.Length; i++)
            {
                if (IsWhiteSpace(line[i]))
                {
                    spaces.Add(i);
                }
            }
            return spaces;
        }

        private static bool IsWhiteSpace(char c)
        {
            return char.GetUnicodeCategory(c) == UnicodeCategory.SpaceSeparator && !NoBreakSpace.Contains(c);
        }
    }
}
