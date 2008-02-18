using System.Drawing;
using System.Windows.Forms;

namespace Resto.Framework
{
    public class HelpHelper
    {
        private static readonly string helpFile = "iiko_help.chm";

        public static void ShowHelp(Control ctrl)
        {
            Help.ShowHelp(ctrl, helpFile, HelpNavigator.TableOfContents, "Настройка конфигурации ресторана");
        }

        public static void ShowPopup(Control ctrl)
        {
            Help.ShowPopup(ctrl, "Настройка конфигурации ресторана", new Point(ctrl.Left, ctrl.Top));
        }
    }
}