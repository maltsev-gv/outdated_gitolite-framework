using System.Windows.Forms;
namespace Resto.Framework.UI.Common
{
    public class KeyMessagesTrapper
    {
        /// <summary>
        /// Код метода частично взят с сайта codeproject.com
        /// (см. http://www.codeproject.com/KB/cs/ProcessKeyPreview.aspx)
        /// </summary>
        /// <param name="m">Сообщение для конвертации</param>
        /// <param name="modiferKeys"></param>
        /// <returns>KeyEventArgs, если конвертация допустима и null
        /// в противном случае.
        /// </returns>
        public static KeyEventArgs ConvertMessageToKeyArg(Message m,Keys modiferKeys)
        {
            const int WM_KEYDOWN = 0x100;
            //const int WM_KEYUP = 0x101;
            const int WM_CHAR = 0x102;
            const int WM_SYSCHAR = 0x106;
            const int WM_SYSKEYDOWN = 0x104;
            //const int WM_SYSKEYUP = 0x105;
            const int WM_IME_CHAR = 0x286;

            KeyEventArgs e = null;

            if ((m.Msg != WM_CHAR) && (m.Msg != WM_SYSCHAR) && (m.Msg != WM_IME_CHAR))
            {
                e = new KeyEventArgs(((Keys)((int)((long)m.WParam))) | modiferKeys);
                if ((m.Msg == WM_KEYDOWN) || (m.Msg == WM_SYSKEYDOWN))
                {
                    return e;
                }
            }
            return null;
            
        }
    }
}