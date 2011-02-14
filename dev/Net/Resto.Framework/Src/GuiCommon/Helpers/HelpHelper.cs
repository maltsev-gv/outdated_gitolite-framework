using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Resto.Framework.Properties;

namespace Resto.Framework
{
    public static class HelpHelper
    {
        #region Private fields

        /// <summary>
        /// Содержит имя файла справки.
        /// </summary>
        private static string helpFile;

        /// <summary>
        /// Содержит путь к файлу справки.
        /// </summary>
        private static readonly string parent = new DirectoryInfo(Application.StartupPath).Parent != null
                                                    ? new DirectoryInfo(Application.StartupPath).Parent.FullName
                                                    : String.Empty; 
        #endregion

        #region Private constants

        /// <summary>
        /// Сообщение исключения, генерируемого при использовании непроинициализированного класса.
        /// </summary>
        private const string CLASS_NOT_INITIALIZED_MSG = "Класс должен быть проинициализирован вызовом метода Initialize().";

        #endregion

        #region Public methods

        /// <summary>
        /// Инициализирует класс значением имени файла справки.
        /// </summary>
        /// <param name="helpFileName">
        /// Имя файла справки.
        /// </param>
        public static void Initialize(string helpFileName)
        {
            if (helpFileName == null)
            {
                throw new ArgumentOutOfRangeException("helpFileName", string.Format(Resources.HelpFileNameIsNull, helpFileName));
            }
            helpFile = helpFileName;
        }

        public static void ShowHelp(Control ctrl, int? index)
        {
            if (helpFile == null)
            {
                throw new InvalidOperationException(CLASS_NOT_INITIALIZED_MSG);
            }

            if (index.HasValue)
            {
                Help.ShowHelp(ctrl, Path.Combine(parent, helpFile), HelpNavigator.TopicId, index.Value.ToString());
            }
            else
            {
                Help.ShowHelp(ctrl, Path.Combine(parent, helpFile), HelpNavigator.TableOfContents);
            }
        }

        public static void ShowPopup(Control ctrl)
        {
            if (helpFile == null)
            {
                throw new InvalidOperationException(CLASS_NOT_INITIALIZED_MSG);
            }

            Help.ShowPopup(ctrl, Resources.HelpHelperShowPopupRestaurantSettings, new Point(ctrl.Left, ctrl.Top));
        } 

        #endregion
    }
}