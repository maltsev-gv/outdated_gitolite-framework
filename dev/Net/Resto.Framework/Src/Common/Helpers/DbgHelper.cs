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
        private const string DbgDirName = "DBG";
        private const string DebuggerScriptName = "adplus.vbs";
        private const string DumpsDirName = "Dumps";

        private const string CmdTempate = "\"{0}\" -crash -p {1} -quiet -o \"{2}\"";
        #endregion

        #region Fields / Properties
        public static bool IsDebuggerAttached { get; private set; }
        #endregion

        /// <summary>
        /// Если в папке с приложением присутствует папка с дебаггером ("DBG") -
        /// запустить отладчик и подключить его к текущему процессу в режиме снятия полного дампа 
        /// при необработаботанном исключении
        /// </summary>
        public static void AttachDebuggerIfPresent()
        {
            var currentDir = AppDomain.CurrentDomain.BaseDirectory;
            var dbgScriptPath = Path.Combine(currentDir, DbgDirName, DebuggerScriptName);
            if (!File.Exists(dbgScriptPath))
                return;

            var dumpsDirPath = Path.Combine(currentDir.Contains(" ") ? "c:\\" : currentDir, DumpsDirName);
            Directory.CreateDirectory(dumpsDirPath);

            var command = string.Format(CmdTempate, dbgScriptPath, Process.GetCurrentProcess().Id, dumpsDirPath);
            var wscriptPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "wscript.exe");
            //TODO убрать окно от cmd.exe
            var pi =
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