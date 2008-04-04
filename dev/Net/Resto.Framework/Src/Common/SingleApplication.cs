using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Reflection;
using System.IO;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Приложение, которое может быть запущенно только в одном экземпляре 
    /// </summary>
	public static class SingleApplication
    {
        #region Fields / Properties

        private static Mutex mutex;
        private const int SW_RESTORE = 9;
        private static string sTitle;
        private static IntPtr windowHandle;

        #endregion

        #region Таблица импорта Win32 API

        [DllImport("user32.dll")]
		private static extern int EnumWindows(EnumWinCallBack callBackFunc, int lParam);

        [DllImport("user32.dll")]
		private static extern void GetWindowText(int hWnd, StringBuilder str, int nMaxCount);

		[DllImport("user32.dll",EntryPoint="SetForegroundWindow")]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern Boolean ShowWindow(IntPtr hWnd,Int32 nCmdShow);

        #endregion

        #region Methods

        private delegate bool EnumWinCallBack(int hwnd, int lParam);

		private static bool EnumWindowCallBack(int hwnd, int lParam) 
		{ 
			windowHandle = (IntPtr)hwnd;

			StringBuilder sbuilder = new StringBuilder(256);
			GetWindowText((int)windowHandle, sbuilder, sbuilder.Capacity);
			string strTitle = sbuilder.ToString();
			
			if(strTitle == sTitle)
			{
				ShowWindow(windowHandle, SW_RESTORE); 
				SetForegroundWindow(windowHandle);
				return false;
			}
			return true;
		}
         
        /// <summary>
        /// Проверяет, запущенна ли уже копия этого приложения.
        /// </summary>
        /// <param name="frmMain">главная форма приложения</param>
        /// <returns>true если приложение ещё не было запущенно, иначе false</returns>
        public static bool CheckApplication(Form frmMain)
		{
			if (IsAlreadyRunning())
			{
                sTitle = frmMain.Text;

				// Активирует копию приложения, которое было запущенно ранее
				EnumWindows (EnumWindowCallBack, 0);
			
                return false;
			}

			return true;
		}
	
	    /// <summary>
	    /// Запускает копию одноэкземплярного Windows Form приложения. Если приложение уже запущенно,
        /// то ещё одна копия не запускаеться, а активируется копия, которая была запущенна ранее.
	    /// </summary>
	    /// <param name="frmMain">главная форма приложения</param>
	    /// <param name="setForeground">параметр, показывающий следует ли активировать форму, запущенную ранее</param>
        /// <returns>true если запускается первая копия приложения, иначе false</returns>
		public static bool Run(Form frmMain, bool setForeground)
		{
			if (IsAlreadyRunning())
			{
				sTitle = frmMain.Text;
				
                //set focus on previously running app
                if (setForeground)
                {
                    EnumWindows(EnumWindowCallBack, 0);
                }
				return false;
			}
			Application.Run(frmMain);

			return true;
		}

		/// <summary>
		/// Запускает приложение в одноэкземплярном режиме для консольных приложений
        /// </summary>
		/// <returns>true если запускается первая копия приложения, иначе false</returns>
		public static bool Run()
		{
		    return !IsAlreadyRunning();
		}

        /// <summary>
		/// Проверяет, запущенно ли приложение или нет
		/// </summary>
		/// <returns>returns true if already running</returns>
		private static bool IsAlreadyRunning()
		{
            string sExeName = Path.GetFileName(Assembly.GetEntryAssembly().Location);
			mutex = new Mutex(true, sExeName);

			return !mutex.WaitOne(0, false);
        }

        #endregion

    }
}
