using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Класс для разбора параметров командной строки
    /// </summary>
    /// <remarks>
    /// Регистронезависимый, разделитель параметров '/', разделитель значений '='
    /// </remarks>
    /// <example>
    /// "/ParentProcessId=56 /ServerChannelId=65 /HomePath=C:\Program Files\Some App /StartedEventName=SomeAppStarted"
    /// </example>
    public sealed class CommandLineParameters
    {
        private const char ParamDelimiter = '/';
        private const char ValueDelimiter = '=';

        private readonly IDictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public static CommandLineParameters Parse(string[] args)
        {
            return Parse(string.Join(" ", args));
        }
        
        public static CommandLineParameters Parse(string commandLine)
        {
            var parameters = new CommandLineParameters();
            foreach (var line in commandLine.Split(new[] { ParamDelimiter }, StringSplitOptions.RemoveEmptyEntries)
                           .Select(val => val.Trim())
                           .Where(val => !String.IsNullOrEmpty(val)))
            {
                var pair = line.Split(new[] { ValueDelimiter }, StringSplitOptions.RemoveEmptyEntries);
                if (pair.Length != 2)
                    throw new ArgumentException(string.Format("Can not parse '{0}': not found key-value pair in fragment '{1}'.",
                        commandLine, pair));
                parameters.values[pair[0].Trim()] = pair[1].Trim();
            }
            return parameters;
        }

        private static void AppendParam(StringBuilder sb, string paramName, object paramValue)
        {
            sb.Append(ParamDelimiter + paramName + ValueDelimiter + paramValue + " ");
        }

        public T GetParamValue<T>(string paramName)
        {
            string rawValue;
            if (!values.TryGetValue(paramName, out rawValue))
            {
                throw new ArgumentException(@"Parameter not found", paramName);
            }
            return (T)Convert.ChangeType(rawValue, typeof(T));
        }

        public void SetParamValue<T>(string paramName, T paramValue)
        {
            values[paramName] = paramValue.ToString();
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            foreach (var value in values.Where(v => !v.Value.IsNullOrEmptyOrWhiteSpace()))
            {
                AppendParam(sb, value.Key, value.Value);
            }
            return sb.ToString();
        }

    }
}