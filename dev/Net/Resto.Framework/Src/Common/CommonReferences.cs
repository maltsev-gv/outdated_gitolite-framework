using System.Windows.Forms;

namespace Resto.Framework.Common
{
    /// <summary>
    /// —одержит ссылку на главную форму приложени€
    /// </summary>
    public class MainFormInstance
    {
        /// <summary>
        /// —сылка на главную форму приложени€
        /// </summary>
        public static Form MainForm;
    }

    public interface ICheckForClose
    {
        bool CheckForClose();
    }

    public delegate string ToStringHandler<T>(T obj); 

    public delegate string ToStringHandler(object data);
}
