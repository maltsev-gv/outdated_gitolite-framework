using System;

namespace Resto.Framework.Common.DataAccess.BDE
{
    /// <summary>
    /// Исключение об ошибке при выполнении запроса к BDE.
    /// Бросается функциями <see cref="Dbi.CheckError(ushort)"/>
    /// и <see cref="Dbi.CheckError(string,ushort)"/>.
    /// </summary>
    public class DbiException : Exception
    {
        private readonly ushort result;

        /// <summary>
        /// Конструктор исключения.
        /// </summary>
        /// <param name="message">Сообщение об ошибке</param>
        public DbiException(string message) : base(message)
        {
            result = Dbi.DBIERR_NONE;
        }

        /// <summary>
        /// Конструктор исключения.
        /// </summary>
        /// <param name="result">Код ошибки</param>
        public DbiException(ushort result)
            : base(GetErrorMessage(result))
        {
            this.result = result;
        }

        /// <summary>
        /// Конструктор исключения.
        /// </summary>
        /// <param name="message">Сообщение об ошибке</param>
        /// <param name="result">Код ошибки</param>
        public DbiException(string message, ushort result)
            : base(GetErrorMessage(message, result))
        {
            this.result = result;
        }

        /// <summary>
        /// Код ошибки.
        /// </summary>
        public ushort Result
        {
            get { return result; }
        }

        /// <summary>
        /// Получить сообщение об ошибке BDE по ее коду.
        /// </summary>
        /// <param name="result">Код ошибки</param>
        /// <returns>Сообщение об ошибке</returns>
        public static string GetErrorMessage(ushort result)
        {
            return GetErrorMessage(null, result);
        }

        /// <summary>
        /// Получить сообщение об ошибке BDE по ее коду.
        /// <para>
        /// Для получения текстового описания ошибки вызывает специальную функцию BDE.
        /// </para>
        /// <seealso cref="Dbi.GetErrorInfo"/>
        /// <seealso cref="Dbi.GetErrorString"/>
        /// </summary>
        /// <param name="message">Пользовательская часть сообщения (может быть <c>null</c>)</param>
        /// <param name="result">Код ошибки</param>
        /// <returns>Сообщение об ошибке</returns>
        public static string GetErrorMessage(string message, ushort result)
        {
            
            string text = null;
            try
            {
                Dbi.ErrInfo info;
                Dbi.GetErrorInfo(true, out info);
                if (info.iError == result)
                {
                    text = info.szErrCode;
                    if (info.szContext1.Length > 0)
                        text += info.szContext1;
                    if (info.szContext2.Length > 0)
                        text += info.szContext2;
                    if (info.szContext3.Length > 0)
                        text += info.szContext3;
                    if (info.szContext4.Length > 0)
                        text += info.szContext4;
                }
            }
            catch(Exception)
            {
                text = null;
            }

            if (string.IsNullOrEmpty(text))
            {
                Dbi.ErrorString str;
                Dbi.GetErrorString(result, out str);
                text = str.pszError;
            }

            return (message ?? "") + "[" + result + "]" +
                   "\n\tCategory: " + (result >> 8) +
                   "\n\tCode:     " + (result & 0x00FF) +
                   "\n\tMessage:  " + text;
        }
    }
}