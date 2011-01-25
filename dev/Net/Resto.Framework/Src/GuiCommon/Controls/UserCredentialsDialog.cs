using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Windows.Forms;
using Resto.Framework.Common;

namespace Resto.Framework.GuiCommon.Controls
{
    /// <summary>
    /// Displays a dialog box and promts the user for login credentials.
    /// </summary>
    public class UserCredentialsDialog : CommonDialog
    {
        public const int MaxMessageLength = WinApi.CredUiMaxMessageLength;
        public const int MaxCaptionLength = WinApi.CredUiMaxCaptionLength;
        public const int MaxGenericTargetLength = WinApi.CredUiMaxGenericTargetLength;
        public const int MaxDomainTargetLength = WinApi.CredUiMaxDomainTargetLength;
        public const int MaxUserNameLength = WinApi.CredUiMaxUserNameLength;
        public const int MaxPasswordLength = WinApi.CredUiMaxPasswordLength;
        public const int BannerHeight = WinApi.CredUiBannerHeight;
        public const int BannerWidth = WinApi.CredUiBannerWidth;

        private string user;
        private SecureString password;
        private string domain;
        private string target;
        private string message;
        private string caption;
        private Image banner;

        #region Properties
        
        [Localizable(true)]
        public string User
        {
            get { return user; }
            set
            {
                if (value != null && value.Length > MaxUserNameLength)
                {
                    throw new ArgumentException(string.Format("The user name has a maximum length of {0} characters.", MaxUserNameLength));
                }
                user = value;
            }
        }
        
        [Localizable(true)]
        public SecureString Password
        {
            get { return password; }
            set
            {
                if (value != null && value.Length > MaxPasswordLength)
                {
                    throw new ArgumentException(string.Format("The password has a maximum length of {0} characters.", MaxPasswordLength));
                }
                password = value;
            }
        }

        [Localizable(true)]
        public string Domain
        {
            get { return domain; }
            set
            {
                if (value != null && value.Length > MaxDomainTargetLength)
                {
                    throw new ArgumentException(string.Format("The domain name has a maximum length of {0} characters.", MaxDomainTargetLength));
                }
                domain = value;
            }
        }
        
        [Localizable(true)]
        public string Target
        {
            get { return target; }
            set
            {
                if (value != null && value.Length > MaxGenericTargetLength)
                {
                    throw new ArgumentException(string.Format("The target has a maximum length of {0} characters.", MaxGenericTargetLength));
                }
                target = value;
            }
        }

        [Localizable(true)]
        public string Message
        {
            get { return message; }
            set
            {
                if (value != null && value.Length > MaxMessageLength)
                {
                    throw new ArgumentException(string.Format("The message has a maximum length of {0} characters.", MaxMessageLength));
                }
                message = value;
            }
        }

        [Localizable(true)]
        public string Caption
        {
            get { return caption; }
            set
            {
                if (value != null && value.Length > MaxCaptionLength)
                {
                    throw new ArgumentException(string.Format("The caption has a maximum length of {0} characters.", MaxCaptionLength));
                }
                caption = value;
            }
        }
        
        [Localizable(true)]
        public Image Banner
        {
            get { return banner; }
            set
            {
                if (value != null)
                {
                    if (value.Width != BannerWidth)
                    {
                        throw new ArgumentException(string.Format("The banner image width must be {0} pixels.", BannerWidth));
                    }
                    if (value.Height != BannerHeight)
                    {
                        throw new ArgumentException(string.Format("The banner image height must be {0} pixels.", BannerHeight));
                    }
                }
                banner = value;
            }
        }

        private bool saveChecked;
        public bool SaveChecked
        {
            get { return saveChecked; }
            set { saveChecked = value; }
        }

        public bool UseOnScreenKeyboard { get; set; }

        public WinApi.CredUiFlags Flags { get; set; }

        #endregion


        #region Constructors and public methods

        public UserCredentialsDialog()
        {
            ResetToDefaults();
        }

        public UserCredentialsDialog(string target, string caption)
            : this(target, caption, null)
        { }

        public UserCredentialsDialog(string target, string caption, string message) :
            this(target, caption, message, null)
        { }

        public UserCredentialsDialog(string target, string caption, string message, Image banner)
            : this()
        {
            Target = target;
            Caption = caption;
            Message = message;
            Banner = banner;
        }

        public void ConfirmCredentials(bool confirm)
        {
            new UIPermission(UIPermissionWindow.SafeSubWindows).Demand();
            var result = WinApi.CredUiConfirmCredentials(Target, confirm);

            switch (result)
            {
                case WinApi.CredUiConfirmCredentialsReturnCodes.NoError:
                case WinApi.CredUiConfirmCredentialsReturnCodes.ErrorNotFound:
                    return;
                case WinApi.CredUiConfirmCredentialsReturnCodes.ErrorInvalidParameter:
                    throw new InvalidOperationException("Parameters for the method call are invalid");
                default:
                    throw new InvalidOperationException(string.Format("Unknown return value: {0}", result));
            }
        }

        #endregion



        #region CommonDialog overrides

        public override void Reset()
        {
            ResetToDefaults();
        }

        protected override bool RunDialog(IntPtr hwndOwner)
        {
            if (Environment.OSVersion.Version.Major < 5)
            {
                throw new PlatformNotSupportedException("The Credential Management API requires Windows XP / Windows Server 2003 or later.");
            }

            var hBitmap = IntPtr.Zero;
            var userBuffer = new StringBuilder(MaxUserNameLength, MaxUserNameLength);
            var passwordBuffer = new StringBuilder(MaxPasswordLength, MaxPasswordLength);

            if (!string.IsNullOrEmpty(User))
            {
                if (!string.IsNullOrEmpty(Domain))
                {
                    userBuffer.Append(Domain);
                    userBuffer.Append('\\');
                }
                userBuffer.Append(User);
            }

            Process onScreenKeyboardProcess = null;

            try
            {
                hBitmap = CreateBitmapHandle(Banner);
                var uiInfo = new WinApi.CredUiInfo(hwndOwner, Caption, Message, hBitmap);

                if (UseOnScreenKeyboard)
                {
                    onScreenKeyboardProcess = ActivateOnScreenKeyboard();
                }

                var result = WinApi.CredUIPromptForCredentials(ref uiInfo, Target, IntPtr.Zero, 0, userBuffer, MaxUserNameLength, passwordBuffer, MaxPasswordLength, ref saveChecked, Flags);

                switch (result)
                {
                    case WinApi.CredUiPromptForCredentialsReturnCodes.NoError:
                        UpdateUserDomain(userBuffer);
                        UpdatePassword(passwordBuffer);
                        return true;
                    case WinApi.CredUiPromptForCredentialsReturnCodes.ErrorCancelled:
                        User = null;
                        Domain = null;
                        Password = null;
                        return false;
                    case WinApi.CredUiPromptForCredentialsReturnCodes.ErrorInvalidParameter:
                    case WinApi.CredUiPromptForCredentialsReturnCodes.ErrorInvalidFlags:
                    case WinApi.CredUiPromptForCredentialsReturnCodes.ErrorNoSuchLogonSession:
                        throw new InvalidOperationException(string.Format("Function call error: {0}", result));
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
            finally
            {
                DeactivateOnScreenKeyboard(onScreenKeyboardProcess);
                userBuffer.Clear();
                passwordBuffer.Clear();
                DeleteBitmapHandle(hBitmap);
            }
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (password != null)
            {
                password.Dispose();
                password = null;
            }
        }

        #endregion



        #region Methods

        private void ResetToDefaults()
        {
            Target = Environment.MachineName;
            User = null;
            Password = null;
            Domain = null;
            Caption = null;
            Message = null;
            Banner = null;
            SaveChecked = false;
            Flags = 0;
        }

        private static IntPtr CreateBitmapHandle(Image image)
        {
            return image != null ? new Bitmap(image).GetHbitmap() : IntPtr.Zero;
        }

        private static void DeleteBitmapHandle(IntPtr handle)
        {
            if (handle != IntPtr.Zero)
            {
                WinApi.DeleteObject(handle);
            }
        }

        private void UpdatePassword(StringBuilder receivedPassword)
        {
            var result = new SecureString();

            for (int i = 0; i < receivedPassword.Length; i++)
            {
                result.AppendChar(receivedPassword[i]);
            }

            result.MakeReadOnly();
            Password = result;
        }

        private void UpdateUserDomain(StringBuilder userDomain)
        {
            var userDomainToParse = userDomain.ToString();
            var parsedUser = new StringBuilder(MaxUserNameLength, MaxUserNameLength);
            var parsedDomain = new StringBuilder(MaxDomainTargetLength, MaxDomainTargetLength);

            var result = WinApi.CredUiParseUserName(userDomainToParse, parsedUser, MaxUserNameLength, parsedDomain, MaxDomainTargetLength);

            if (result == WinApi.CredUiParseUserNameReturnCodes.NoError)
            {
                User = parsedUser.ToString();
                Domain = parsedDomain.ToString();
            }
            else
            {
                User = userDomainToParse;
                Domain = Environment.MachineName;
            }
        }


        #region On Screen Keyboard methods

        private static Process ActivateOnScreenKeyboard()
        {
            if (!IsScreenKeyboardAvailable())
            {
                return null;
            }

            var psi = new ProcessStartInfo
            {
                FileName = GetOnScreenKeyboardExecutalbePath(),
                UseShellExecute = true,
                ErrorDialog = true
            };

            var process = Process.Start(psi);
            return process;
        }

        private static void DeactivateOnScreenKeyboard(Process process)
        {
            if (process == null || process.HasExited)
            {
                return;
            }

            process.CloseMainWindow();
        }

        private static bool IsScreenKeyboardAvailable()
        {
            return File.Exists(GetOnScreenKeyboardExecutalbePath());
        }

        private static string GetOnScreenKeyboardExecutalbePath()
        {
            const string onScreenKeyboardExecutableName = "osk.exe";
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), onScreenKeyboardExecutableName);
        }

        #endregion


        #endregion


    }
}
