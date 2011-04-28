using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Threading;
using Resto.Framework.Properties;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Вспомогательный класс для работы с MsHtml
    /// </summary>
    public sealed class MsHtmlHelper
    {
        #region Win32Native

        /// <summary>
        /// PInvoke сигнатуры для используемых WIN32-функций
        /// </summary>
        internal static class Win32Native
        {
            [DllImport("user32.dll", SetLastError = true)]
            internal static extern IntPtr FindWindowEx(
                IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

            [DllImport("user32.dll", SetLastError = true)]
            internal static extern IntPtr FindWindowEx(
                IntPtr parentHandle, IntPtr childAfter, string className, IntPtr windowTitle);

            [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = false)]
            internal static extern void SendMessage(
                IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParams);

            internal const UInt32 WM_LBUTTONDOWN = 0x0201;
            internal const UInt32 WM_LBUTTONUP = 0x0202;
        }

        #endregion

        #region Methods

        // нить для слежения за появлением диалогового окна "Page Setup"
        private static volatile Thread spiderThread;

        /// <summary>
        /// Параметры, передаваемый в нить поиска окна
        /// </summary> 
        internal sealed class SearchParams
        {
            /// <summary>
            /// Родительское окно для диалога настроек печати
            /// </summary>
            internal IntPtr ParentWnd { get; set; }
            
            /// <summary>
            /// Ориентация страницы, которую нужно выставить
            /// </summary>
            internal Orientation Orientation { get; set; }
        }

        //private const string TRIDENT_FRAME_CLASS_NAME = "Internet Explorer_TridentDlgFrame";

        // Класс окна диалога "Page Setup"
        private const string DIALOG_CLASS_NAME = "#32770";
        // Класс окна для радиаобаттонов
        private const string RADION_BUTTON_CLASS_NAME = "button";

        // Возможные названия (WindowText) диалога PageSetup 
        // для разных версий Exporer'а и разных локализаций
        private static readonly string[] DIALOG_CAPTIONS =
            new[]
                {
                    "Page Setup",
                    Resources.MsHtmlHelperPageSetup
                };

        // Возможные названия (WindowText) радиобаттона Partrait 
        // для разных версий Exporer'а и разных локализаций
        private readonly static string[] PORTRAIT_CAPTIONS =
            new[]
                {
                    "Portrait",
                    "P&ortrait",
                    Resources.MsHtmlHelperBook,
                    Resources.MsHtmlHelperBook1
                };

        // Возможные названия (WindowText) радиобаттона Landscape 
        // для разных версий Exporer'а и разных локализаций
        private readonly static string[] LANDSCAPE_CAPTIONS =
            new[]
                {
                    "Landscape",
                    "L&andscape",
                    Resources.MsHtmlHelperLandscape,
                    Resources.MsHtmlHelperLandscape1
                };

        /// <summary>
        /// Найти окно по классу окна и списку возможных заголовков
        /// </summary>
        /// <param name="parentWnd">Родительское окно, среди потомков которого будет производится поиск
        /// (IntPtr.Zero - в качестве родительского окна будет использоваться Desktop)</param>
        /// <param name="className">Название класса окна</param>
        /// <param name="captions">Список возможных заголовков окна</param>
        /// <returns>Хэндл окна</returns>
        private static IntPtr FindWindowByCaption(
            IntPtr parentWnd, string className, IEnumerable<string> captions)
        {
            IntPtr result = IntPtr.Zero;
            foreach (string caption in captions)
            {
                result = Win32Native.FindWindowEx(parentWnd, IntPtr.Zero, className, caption);
                if (result != IntPtr.Zero) break;
            }
            return result;
        }

        /// <summary>
        /// Точка входа в нить слежения
        /// </summary>
        /// <param name="prms">Параметры нити</param>
        private static void SpiderThreadEntry(object prms)
        {
            try
            {
                SearchParams searchParams = (SearchParams)prms;
                while (true)
                {
                    // немного ждем
                    Thread.Sleep(100);
                    // ищем окно диалога Page Setup
                    IntPtr dlg = FindWindowByCaption(
                        IntPtr.Zero, DIALOG_CLASS_NAME, DIALOG_CAPTIONS);

                    if (dlg == IntPtr.Zero) continue;

                    // ищем нужную кнопку
                    IEnumerable<string> captions = 
                        searchParams.Orientation == Orientation.Horizontal ?
                        LANDSCAPE_CAPTIONS : PORTRAIT_CAPTIONS;
                    IntPtr radioButton = FindWindowByCaption(
                        dlg, RADION_BUTTON_CLASS_NAME, captions);

                    if (radioButton == IntPtr.Zero) continue;

                    // эмулируем нажатие
                    Win32Native.SendMessage(
                        radioButton, Win32Native.WM_LBUTTONDOWN, IntPtr.Zero, IntPtr.Zero);
                    Win32Native.SendMessage(
                        radioButton, Win32Native.WM_LBUTTONUP, IntPtr.Zero, IntPtr.Zero);
                    return;
                }
            }
            catch (ThreadAbortException)
            {
                return;
            }
        }

        /// <summary>
        /// Начать слежение за появлением диалога "Page Setup", при появлении установить ориентацию страницы
        /// </summary>
        /// <param name="parentWnd">Родительское окно</param>
        /// <param name="orientation">Требуемая ориентация</param>
        public static void StartWaitForPageSetupDialogShown(
            IntPtr parentWnd, Orientation orientation)
        {
            spiderThread = new Thread(SpiderThreadEntry) {Priority = ThreadPriority.BelowNormal};
            SearchParams prms = new SearchParams {ParentWnd = parentWnd, Orientation = orientation}; 
            spiderThread.Start(prms);
        }

        /// <summary>
        /// Закончить слежение за диалогом PageSetup, освободить ресурсы
        /// </summary>
        public static void StopWaitForPageSetupDialogShown()
        {
            if ((spiderThread != null) && (spiderThread.ThreadState == ThreadState.Running))
            {
                spiderThread.Abort();
                spiderThread = null;
            }
        }

        #endregion

    }
}