using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Resto.Framework.Common.Print.VirtualTape
{
    public static class AutoReplaceProviderFactory
    {
        public static readonly IAutoReplaceProvider PortWriterAutoReplaceProvider;
        public static readonly IAutoReplaceProvider DefaultAutoReplaceProvider;

        static AutoReplaceProviderFactory()
        {
            PortWriterAutoReplaceProvider = new PortWriterAutoReplaceProviderImpl();
            DefaultAutoReplaceProvider = new DefaultAutoReplaceProviderImpl();
        }

        private sealed class PortWriterAutoReplaceProviderImpl : IAutoReplaceProvider
        {
            private static readonly Dictionary<string, string> PortWriterAutoReplaceDictionary = new Dictionary<string, string>()
                {
                    //Замена неразрывного пробела на простой пробел
                    {"\u00A0", " "}
                };

            public IDictionary<string, string> GetAutoReplaceDictionary()
            {
                return PortWriterAutoReplaceDictionary;
            }
        }

        private sealed class DefaultAutoReplaceProviderImpl : IAutoReplaceProvider
        {
            private static readonly Dictionary<string, string> DefaultAutoReplaceDictionary = new Dictionary<string, string>();

            public IDictionary<string, string> GetAutoReplaceDictionary()
            {
                return DefaultAutoReplaceDictionary;
            }
        }

    }
}
