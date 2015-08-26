using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

namespace Resto.Build.Extensions
{
    public sealed class SplitToItem: Task
    {
        internal static class ItemParserTerminals
        {
            public const string DefaultListDelimiter = ";";
            public const string MetadataKeyValueDelimiter = "=";
        }

        [Required]
        public string Include { get; set; }

        public string Delimiter { get; set; }

        public string Metadata { get; set; }

        [Output]
        public ITaskItem[] Result { get; set; }

        public SplitToItem()
        {
            Delimiter = ";";            
        }

        public override bool Execute()
        {
            var metadata = GetMetadata();

            Result = (from itemSpec in Include.Split(new[] {Delimiter}, StringSplitOptions.RemoveEmptyEntries)
                            select new TaskItem(itemSpec, metadata))
                            .Cast<ITaskItem>()
                            .ToArray();


            return !Log.HasLoggedErrors;
        }

        private IDictionary GetMetadata()
        {
            return (Metadata ?? string.Empty)
                .Split(new[] {ItemParserTerminals.DefaultListDelimiter}, StringSplitOptions.RemoveEmptyEntries)
                .Select(
                    part =>
                        part.Contains(ItemParserTerminals.MetadataKeyValueDelimiter)
                            ? part.Split(new[] {ItemParserTerminals.MetadataKeyValueDelimiter}, 2,
                                StringSplitOptions.None)
                            : new[] {part, String.Empty})
                .Where(split => !string.IsNullOrWhiteSpace(split[0]))
                .ToDictionary(split => split[0].Trim(), split => split[1].Trim());
        }
        
    }
}
