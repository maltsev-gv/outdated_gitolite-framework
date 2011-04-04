using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using JetBrains.Annotations;

namespace Resto.Framework.Common.CardProcessor
{
    public sealed class MaskMatcher
    {
        private readonly List<Mask> masks = new List<Mask>();

        public MaskMatcher([NotNull] IEnumerable<string> masks)
        {
            if (masks == null)
                throw new ArgumentNullException("masks");
            if (masks.Any(s => string.IsNullOrEmpty(s)))
                throw new ArgumentOutOfRangeException("masks");
            foreach (var mask in masks)
            {
                this.masks.Add(new Mask(mask));
            }
        }

        public IList<string> GetMatches([NotNull] string value)
        {
            if (value == null)
                throw new ArgumentNullException("value");
            return masks.Select(m => m.Match(value)).Where(m => m != null).Select(m => m.Match).ToList();
        }

        public IList<string> GetCaptures([NotNull] string value)
        {
            if (value == null)
                throw new ArgumentNullException("value");
            return masks.Select(m => m.Match(value)).Where(m => m != null).Select(m => m.Capture).ToList();
        }
        
        private sealed class Mask
        {
            private Regex Regex { get; set; }

            public Mask(string mask)
            {
                Regex = CreateRegex(mask);
            }

            private static Regex CreateRegex(string mask)
            {
                var buffer = new StringBuilder();
                buffer.Append("^");
                for (var i = 0; i < mask.Length; i++)
                {
                    switch (mask[i])
                    {
                        case 'N':
                            AddRegexItem(buffer, mask, ref i, c => ".", true);
                            break;
                        case '*':
                            AddRegexItem(buffer, mask, ref i, c => ".", false);
                            break;
                        default:
                            AddRegexItem(buffer, mask, ref i, c => Regex.Escape(c.ToString()), false);
                            break;
                    }
                }
                buffer.Append("$");

                return new Regex(buffer.ToString(), RegexOptions.Compiled);
            }

            public MaskMatch Match(string text)
            {
                var match = Regex.Match(text);
                if (!match.Success)
                    return null;
                return new MaskMatch 
                {
                    Match = match.Value, 
                    Capture = match.Groups.Cast<Group>().Skip(1).SelectMany(
                        gr => gr.Captures.Cast<Capture>().Select(c => c.Value)).Join(string.Empty)
                };
            }

            private static void AddRegexItem(StringBuilder buffer, string inputString, ref int index, Func<char, string> regexReplacment, bool isCapture)
            {
                var symbol = inputString[index];
                int k = index;
                while (k < inputString.Length && inputString[k] == symbol)
                    k++;
                buffer.AppendFormat(isCapture ? "({0}{{{1}}})" : "{0}{{{1}}}", regexReplacment(symbol), k - index);
                index = k - 1;
            }
        }

        private sealed class MaskMatch
        {
            public string Match { get; set; }
            public string Capture { get; set; }
        }
    }
}