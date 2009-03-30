using System;
using System.Diagnostics;
using System.IO;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Хелпер для работы с adplus.vbs
    /// </summary>
    public static class DbgHelper
    {
        #region Consts

        private const string DBG_DIR_NAME = "DBG";
        private const string DEBUGGER_SCRIPT_NAME = "adplus.vbs";
        private const string DUMPS_DIR_NAME = "Dumps";

        private const string CMD_TEMPATE = "\"{0}\" -crash -p {1} -quiet -o \"{2}\"";

        #endregion

        #region Fields / Properties

        public static bool IsDebuggerAttached {get; private set;}

        #endregion

        /// <summary>
        /// Если в папке с приложением присутствует папка с дебаггером ("DBG") -
        /// запустить отладчик и подключить его к текущему процессу в режиме снятия полного дампа 
        /// при необработаботанном исключении
        /// </summary>
        public static void AttachDebuggerIfPresent()
        {
            string currentDir = AppDomain.CurrentDomain.BaseDirectory;
            string dbgScriptPath = Path.Combine(
                Path.Combine(currentDir, DBG_DIR_NAME), 
                DEBUGGER_SCRIPT_NAME);
            if (!File.Exists(dbgScriptPath))
            {
                return;
            }

            string dumpsDirPath = Path.Combine(
                currentDir.Contains(" ") ? "c:\\" : currentDir, 
                DUMPS_DIR_NAME);
            if (!Directory.Exists(dumpsDirPath))
            {
                Directory.CreateDirectory(dumpsDirPath);
            }

            string command = string.Format(CMD_TEMPATE, dbgScriptPath, Process.GetCurrentProcess().Id, dumpsDirPath);
            string wscriptPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "wscript.exe");
            //TODO убрать окно от cmd.exe
            ProcessStartInfo pi =
                new ProcessStartInfo
                    {
                        FileName = wscriptPath,
                        CreateNoWindow = true,
                        Arguments = command,
                        UseShellExecute = false
                    };
            Process.Start(pi);
            IsDebuggerAttached = true;
        }
    }
}