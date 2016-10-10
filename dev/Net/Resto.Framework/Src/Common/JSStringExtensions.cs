using System;
using System.Text;
using RestSharp.Serializers;

namespace Resto.Framework.Common
{
    public static class JSStringExtensions
    {
        /// <summary>
        /// Преобразует C# строку в JS строку.
        /// </summary>
        /// <param name="someString">C# строка.</param>
        /// <returns>JS строка.</returns>
        /// <remarks>
        /// Под JS строкой нужно полагать не JS выражение или JSON, а именно значение строки.
        /// <para>
        /// var temp = "преобразованная строка"
        /// </para>
        /// </remarks>
        public static string ToJsString(this string someString)
        {
            return JavaScriptStringEncode(someString, false);
        }

        /// <summary>
        /// Конвертирует дату, в строку, эквивалентную созданию новой даты в JS.
        /// </summary>
        /// <param name="startTime">Конвертируемая дата.</param>
        /// <returns>
        /// Строка, котороя в JS создаст объект типа Date.
        /// </returns>
        public static string ToJSDateNewObject(this DateTime startTime)
        {
            var dateStr = String.Format("new Date({0}, {1}, {2}, {3}, {4}, {5}, {6})", startTime.Year, startTime.Month - 1,
                                        startTime.Day, startTime.Hour, startTime.Minute, startTime.Second, startTime.Millisecond);
            return dateStr;
        }

        private static readonly JsonSerializer serializer = new JsonSerializer();
        /// <summary>
        /// Конвертирует объект в JSON строку.
        /// В результирующей строке заменяются специальные символы (двойные ковычки, перенос на новую строку)
        /// таким образом, что полученную строку можно использовать как объект в JS (без доп изменений).
        /// </summary>
        /// <param name="toJsonObject">Объект для конвертации.</param>
        /// <returns>JSON строка.</returns>
        public static string ToJsonStringWithoutSpecialSymbols(object toJsonObject)
        {
            var jsonString = serializer.Serialize(toJsonObject);

            // Для того, чтобы символы правильно экранировались в JS, необходимо также прогнать и через JavaScriptStringEncode
            // К примеру: в исходном объекте была строка с символом \n, для того, чтобы данный символ правильно был 
            // экранирован при парсинге строки на стороне JS (из строки в объект), он должен иметь вид \\n (пр. Json.Parse('"text" : "hello \\n world"')),
            // а для этого, исходный символ переноса строки должен быть преобразован в \\\\n (C#->JSString->JSObject).
            return JavaScriptStringEncode(jsonString, false);
        }

        /// <summary>
        /// Экранирует строку из C# представления в JS.
        /// <remarks>
        /// Скопировано из System.Web.HttpUtility.cs (Mono реализация .NET).
        /// </remarks>
        /// </summary>
        private static string JavaScriptStringEncode(string value, bool addDoubleQuotes)
        {
            if (String.IsNullOrEmpty(value))
                return addDoubleQuotes ? "\"\"" : String.Empty;

            int len = value.Length;
            bool needEncode = false;
            char c;
            for (int i = 0; i < len; i++)
            {
                c = value[i];

                if (c >= 0 && c <= 31 || c == 34 || c == 39 || c == 60 || c == 62 || c == 92)
                {
                    needEncode = true;
                    break;
                }
            }

            if (!needEncode)
                return addDoubleQuotes ? "\"" + value + "\"" : value;

            var sb = new StringBuilder();
            if (addDoubleQuotes)
                sb.Append('"');

            for (var i = 0; i < len; i++)
            {
                c = value[i];
                if (c >= 0 && c <= 7 || c == 11 || c >= 14 && c <= 31 || c == 39 || c == 60 || c == 62)
                    sb.AppendFormat("\\u{0:x4}", (int)c);
                else switch ((int)c)
                    {
                        case 8:
                            sb.Append("\\b");
                            break;

                        case 9:
                            sb.Append("\\t");
                            break;

                        case 10:
                            sb.Append("\\n");
                            break;

                        case 12:
                            sb.Append("\\f");
                            break;

                        case 13:
                            sb.Append("\\r");
                            break;

                        case 34:
                            sb.Append("\\\"");
                            break;

                        case 92:
                            sb.Append("\\\\");
                            break;

                        default:
                            sb.Append(c);
                            break;
                    }
            }

            if (addDoubleQuotes)
                sb.Append('"');

            return sb.ToString();
        }
    }
}
