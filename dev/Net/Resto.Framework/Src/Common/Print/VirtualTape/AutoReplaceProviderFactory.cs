using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Resto.Framework.Common.Print.VirtualTape
{
    public static class AutoReplaceProviderFactory
    {
        public static readonly IAutoReplaceProvider PortWriterAutoReplace;
        public static readonly IAutoReplaceProvider DefaultAutoReplace;

        static AutoReplaceProviderFactory()
        {
            PortWriterAutoReplace = new PortWriterAutoReplaceProvider();
            DefaultAutoReplace = new DefaultAutoReplaceProvider();
        }

        private sealed class PortWriterAutoReplaceProvider : IAutoReplaceProvider
        {
            private static Dictionary<string, string> portWriterAutoReplaceDictionary;

            static PortWriterAutoReplaceProvider()
            {
                portWriterAutoReplaceDictionary = new Dictionary<string, string>()
                    {
                        //Замена неразрывного пробела на простой пробел
                        {"\u00A0", " "}
                    };
            }

            public IDictionary<string, string> GetAutoReplaceDictionary()
            {
                return portWriterAutoReplaceDictionary;
            }
        }

        private sealed class DefaultAutoReplaceProvider : IAutoReplaceProvider
        {
            private static Dictionary<string, string> defaultAutoReplaceDictionary;

            static DefaultAutoReplaceProvider()
            {
                defaultAutoReplaceDictionary = new Dictionary<string, string>();
            }

            public IDictionary<string, string> GetAutoReplaceDictionary()
            {
                return defaultAutoReplaceDictionary;
            }
        }

    }
}
