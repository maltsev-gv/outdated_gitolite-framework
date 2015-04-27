using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

namespace Resto.Build.Extensions
{
    /// <summary>
    /// A task that signs a list of files with the given password-protected certificate при помощи сертификата, защищенного паролем.
    /// </summary>
    /// <remarks>
    /// Если данный код используется как scriptlet (без явной компиляции в сборку), тогда см. объявление задачи в .tasks-файле 
    /// </remarks>
    public sealed class SignCode : Task
    {
        private const string ToolName = "signtool.exe";
        private const uint DefaultRetryCount = 2;
        private const uint DefaultDelayInterval = 100; // in milliseconds

        private static readonly HashSet<string> ValidExtensions =
            new HashSet<string>(StringComparer.InvariantCultureIgnoreCase)
            {
                ".exe",
                ".dll",
                ".ocx",
                ".msi",
                ".msp",
                ".mst",
                ".vbs",
                ".wsf",
                ".js",
                ".cab",
                ".ps1",
                ".psm1",
                ".psd1"
            };

        private static readonly Lazy<string> ToolPathInstance = new Lazy<string>(ResolveToolPath);

        private static string ToolPath
        {
            get { return ToolPathInstance.Value; }
        }

        public SignCode()
        {
            Delay = SignCode.DefaultDelayInterval;
            Retries = SignCode.DefaultRetryCount;
        }

        [Required]
        public string Certificate { get; set; }

        [Required]
        public string PasswordSource { get; set; }

        [Required]
        public ITaskItem[] Files { get; set; }

        public uint Retries { get; set; }

        public uint Delay { get; set; }

        public bool StrictSignatureCheck { get; set; }

        public override bool Execute()
        {
            var cert =
                new SignCertificateInfo(Certificate, PasswordSource);

            if (Files == null || Files.Length == 0)
            {
                throw new InvalidOperationException("File list to sign can't be empty");
            }

            foreach (ITaskItem fileItem in Files)
            {
                if (!ValidExtensions.Contains(fileItem.GetExtension()))
                {
                    Log.LogMessage("Unsupported file type ({0}) for: {1}. Skipping...", fileItem.GetExtension(),
                        fileItem.GetName());
                    continue;
                }

                bool fileSigned = IsFileSigned(fileItem);
                if (!fileSigned)
                {
                    Log.LogMessage("Signature is not found. Signing...");
                    fileSigned = SignFie(fileItem, cert);
                }

                if (fileSigned)
                {
                    Log.LogMessage("Ok.");
                }
            }

            return !Log.HasLoggedErrors;
        }


        private static string ResolveToolPath()
        {
            return
                ToolLocationHelper.GetPathToWindowsSdkFile(ToolName, TargetDotNetFrameworkVersion.VersionLatest,
                    VisualStudioVersion.VersionLatest) ??
                ToolLocationHelper.GetPathToWindowsSdkFile(ToolName, TargetDotNetFrameworkVersion.Version45,
                    VisualStudioVersion.Version110) ??
                Path.Combine(
                    ToolLocationHelper.GetPathToDotNetFrameworkSdk(TargetDotNetFrameworkVersion.Version40,
                        VisualStudioVersion.Version100), "bin", ToolName);
        }

        private bool IsFileSigned(ITaskItem file)
        {
            return StrictSignatureCheck
                ? VerifyFileSignature(file) != SigntoolResult.Fail
                : IsSignatureExists(file);
        }

        /// <summary>
        /// Облегченная проверка сигнатуры - только есть/нет. Это намного быстрее  чем запускать команду "signtool verify..."
        /// </summary>
        /// <param name="file">ссылка на файл для проверки</param>
        /// <returns>true -  цифровая подпись есть, false - подписи нет</returns>
        private bool IsSignatureExists(ITaskItem file)
        {
            try
            {
                Log.LogMessage("Verifying file: {0}", file.ItemSpec);

                X509Certificate.CreateFromSignedFile(file.ItemSpec);

                // if we are here signature is applied
                return true;
            }
            catch (CryptographicException)
            {
                return false;
            }
        }

        /// <summary>
        /// Полная проверка цифровой подписи - есть/нет и проходит проверку или нет
        /// </summary>
        /// <param name="file">ссылка на файл для проверки</param>
        /// <returns>0 - подпись есть и проходит проверку, 1 - подписи нет или она не проходит проверку, 2 - проверка прошла, но с предупреждениями</returns>
        private int VerifyFileSignature(ITaskItem file)
        {
            try
            {
                Log.LogMessage("Verifing file: {0}", file.GetName());

                var cb = new CommandLineBuilder();
                cb.AppendSwitchIfNotNull("verify /pa /q ", file);

                ExecuteTool(cb);
            }
            catch (WarningException ex)
            {
                Log.LogWarningFromException(ex);
                return SigntoolResult.Warning;
            }
            catch (ApplicationException ex)
            {
                Log.LogErrorFromException(ex);
                return SigntoolResult.Fail;
            }

            return SigntoolResult.Success;
        }


        private bool SignFie(ITaskItem file, SignCertificateInfo cert)
        {
            try
            {
                var cb = new CommandLineBuilder();
                cb.AppendSwitch("sign /q");
                cb.AppendSwitchIfNotNull("/f ", cert.CertificatePath);
                cb.AppendSwitchIfNotNull("/p ", cert.Password);
                cb.AppendSwitch("/t http://timestamp.verisign.com/scripts/timstamp.dll");
                cb.AppendFileNameIfNotNull(file);

                for (var iteration = 1;; iteration++)
                {
                    try
                    {
                        ExecuteTool(cb);
                        return true;
                    }
                    catch (WarningException ex)
                    {
                        Log.LogWarningFromException(ex);
                        return true;
                    }
                    catch (ApplicationException ex)
                    {
                        if (iteration == Retries) throw; // exiting with error if last retry iteration 

                        Log.LogWarningFromException(ex);
                    }

                    if (Delay > 0)
                    {
                        Thread.Sleep((int) Delay);
                    }
                    Log.LogMessage("Retrying ({0} of {1} iteration) ...", iteration, Retries);
                }
            }
            catch (Exception ex)
            {
                Log.LogErrorFromException(ex);
            }

            return false;
        }

        private static void ExecuteTool(CommandLineBuilder commandLine)
        {
            var si = new ProcessStartInfo(ToolPath, commandLine.ToString())
            {
                CreateNoWindow = true,
                ErrorDialog = false,
                UseShellExecute = false,
                WindowStyle = ProcessWindowStyle.Hidden,
                RedirectStandardError = true,
                RedirectStandardOutput = true
            };

            var p = Process.Start(si);

            p.WaitForExit();

            switch (p.ExitCode)
            {
                case SigntoolResult.Success:
                    break;
                case SigntoolResult.Warning:
                    throw new WarningException(String.Format("Completed with warning: {0}{1}", Environment.NewLine,
                        p.StandardError.ReadToEnd()));
                default: // SigntoolResult.Fail
                    throw new ApplicationException(String.Format("Completed with error: {0}{1}", Environment.NewLine,
                        p.StandardError.ReadToEnd()));
            }
        }

        private sealed class SignCertificateInfo
        {
            private readonly string certificatePath;
            private readonly string passwordSource;
            private string password;

            public SignCertificateInfo(string certificate, string passwordSource)
            {
                if (certificate == null)
                    throw new ArgumentNullException("certificate");
                if (passwordSource == null)
                    throw new ArgumentNullException("passwordSource");
                if (!File.Exists(certificate))
                    throw new FileNotFoundException("Unable to find pfx-certificate file:", certificate);
                if (!File.Exists(passwordSource))
                    throw new FileNotFoundException("Unable to find pfx-certificate password file:", passwordSource);

                this.certificatePath = certificate;
                this.passwordSource = passwordSource;
            }

            public string Password
            {
                get { return password ?? (password = File.ReadAllText(passwordSource)); }
            }

            public string CertificatePath
            {
                get { return certificatePath; }
            }
        }
    }


    internal static class SigntoolResult
    {
        public const int Success = 0;
        public const int Fail = 1;
        public const int Warning = 2;
    }

    internal static class TaskItemExtensions
    {
        public static string GetFullPath(this ITaskItem item)
        {
            return item.GetMetadata("FullPath");
        }

        public static string GetFileName(this ITaskItem item)
        {
            return item.GetMetadata("Filename");
        }

        public static string GetExtension(this ITaskItem item)
        {
            return item.GetMetadata("Extension");
        }

        internal static string GetName(this ITaskItem item)
        {
            return string.Format("{0}{1}", item.GetFileName(), item.GetExtension());
        }
    }
}