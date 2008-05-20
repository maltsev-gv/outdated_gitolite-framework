using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Resto.Framework
{
    public class HelpHelper
    {
        private const string helpFile = "iiko_help.chm";

        private static readonly string parent = new DirectoryInfo(Application.StartupPath).Parent != null
                                                    ? new DirectoryInfo(Application.StartupPath).Parent.FullName
                                                    : "";

        public static void ShowHelp(Control ctrl, string index)
        {
            if (!string.IsNullOrEmpty(index))
                Help.ShowHelp(ctrl, Path.Combine(parent, helpFile), HelpNavigator.TopicId, index);
            else
                Help.ShowHelp(ctrl, Path.Combine(parent, helpFile), HelpNavigator.TableOfContents);
        }

        public static void ShowPopup(Control ctrl)
        {
            Help.ShowPopup(ctrl, "Настройка конфигурации ресторана", new Point(ctrl.Left, ctrl.Top));
        }
    }
}