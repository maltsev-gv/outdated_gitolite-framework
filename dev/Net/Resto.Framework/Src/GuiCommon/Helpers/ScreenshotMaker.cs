using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// утилитка для снятия скрина
    /// </summary>
    public class ScreenShoter
    {
        #region "unmanaged api"

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindowDC(IntPtr handle);

        [DllImport("gdi32.dll")]
        public static extern bool BitBlt(
            IntPtr hdcDest, // handle to destination DC
            int nXDest, // x-coord of destination upper-left corner
            int nYDest, // y-coord of destination upper-left corner
            int nWidth, // width of destination rectangle
            int nHeight, // height of destination rectangle
            IntPtr hdcSrc, // handle to source DC
            int nXSrc, // x-coordinate of source upper-left corner
            int nYSrc, // y-coordinate of source upper-left corner
            int dwRop // raster operation code
            );

        [DllImport("gdi32.dll")]
        public static extern bool StretchBlt(
            IntPtr hdcDest,
            int nXOriginDest,
            int nYOriginDest,
            int nWidthDest,
            int nHeightDest,
            IntPtr hdcSrc,
            int nXOriginSrc,
            int nYOriginSrc,
            int nWidthSrc,
            int nHeightSrc,
            int dwRop);

        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateCompatibleDC(
            IntPtr hdc // handle to DC
            );

        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateCompatibleBitmap(
            IntPtr hdc, // handle to DC
            int nWidth, // width of bitmap, in pixels
            int nHeight // height of bitmap, in pixels
            );


        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(
            IntPtr hObject // handle to graphic object
            );

        [DllImport("gdi32.dll")]
        public static extern bool DeleteDC(
            IntPtr hdc // handle to DC
            );


        public const int HORZRES = 8; /* Horizontal width in pixels               */
        public const int VERTRES = 10; /* Vertical height in pixels                */
        public const int SRCCOPY = 0x00CC0020; /* dest = source                            */


        [DllImport("gdi32.dll")]
        public static extern int GetDeviceCaps(
            IntPtr hdc, // handle to DC
            int nIndex // index of capability
            );


        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateDC(
            string lpszDriver, // driver name
            string lpszDevice, // device name
            string lpszOutput, // not used; should be null
            string lpInitData // optional printer data
            );


        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateDC(
            string lpszDriver, // driver name
            string lpszDevice, // device name
            string lpszOutput // not used; should be null
            );


        [DllImport("gdi32.dll")]
        public static extern IntPtr SelectObject(
            IntPtr hdc, // handle to DC
            IntPtr hgdiobj // handle to object
            );

        [DllImport("kernel32.dll")]
        public static extern bool CloseHandle(IntPtr hFile);

        [DllImport("kernel32.dll")]
        public static extern int GetLastError();

        [DllImport("user32.dll")]
        public static extern int ReleaseDC(
            IntPtr hWnd, // handle to window
            IntPtr hDC // handle to DC
            );

        #endregion        

        #region Properties

        public static string Exception
        {
            get; 
            private set;
        }
        #endregion Properties

        /// <summary>
        /// Функция получает изображение экрана
        /// </summary>
        /// <returns>объект Bitmap, который и есть фотографией рабочего стола</returns>
        public static Bitmap ScreenShot()
        {
            Bitmap MyBitmap = null;

            try
            {
                var hDesktopDC = CreateDC("DISPLAY", "", "", "");
                MyBitmap = GetMyScreenBitmap(hDesktopDC);
                //GC.Collect ();
                //GC.WaitForPendingFinalizers ();
            }
            catch(Exception e)
            {
                if(MyBitmap == null)
                {
                    MyBitmap = new Bitmap(1, 1);
                }
                Exception = e.StackTrace + '\t' + e.Message;
                if (e is AggregateException)
                {
                    var aggException = e as AggregateException;
                    foreach (var exception in aggException.InnerExceptions)
                        Exception += Environment.NewLine + exception.StackTrace + '\t' + exception.Message;
                }
            }

            return MyBitmap;
        }

        public static byte[] GetBitmapBytes(Bitmap bmp)
        {
            var ms = new MemoryStream();
            // InstanceSave to memory using the Jpeg format
            bmp.Save(ms, ImageFormat.Png);

            // read to end
            var bmpBytes = ms.GetBuffer();
            // Если будут глюки - убрать!
            //bmp.Dispose();
            ms.Close();

            return bmpBytes;
        }

        public static Bitmap GetMyScreenBitmap(IntPtr hDesktopDC)
        {
            return GetCurrentBitmap(hDesktopDC, MainFormInstance.MainForm.Left, MainFormInstance.MainForm.Top, MainFormInstance.MainForm.Width, MainFormInstance.MainForm.Height);
        }

        public static byte[] GetCurrentBitmapBytes(Graphics graphics, int left, int top, int width, int height)
        {
            return GetBitmapBytes(GetCurrentBitmap(graphics.GetHdc(), left, top, width, height));
        }

        public static Bitmap GetCurrentBitmap(IntPtr hDesktopDC, int left, int top, int width, int height)
        {
            #region saving current section map to bitmap

            Bitmap MyBitmap;

            IntPtr hBitmap;
            IntPtr hOffscreenDC;
            IntPtr hOldBmp;

            // Create an offscreen device context.
            hOffscreenDC = CreateCompatibleDC(hDesktopDC);
            // Create a bitmap for our offscreen device context.
            hBitmap = CreateCompatibleBitmap(hDesktopDC, width, height);
            // Copy the image and create an instance of the Bitmap class.
            hOldBmp = SelectObject(hOffscreenDC, hBitmap);

            //ScreenShoter.StretchBlt(hOffscreenDC, 0, 0, WIDTH, WIDTH, hDesktopDC, 0, 0, ShadowBorder.Width, ShadowBorder.Height, ScreenShoter.SRCCOPY);
            BitBlt(hOffscreenDC, 0, 0, width, height, hDesktopDC, left, top, SRCCOPY);

            MyBitmap = Bitmap.FromHbitmap(hBitmap);

            // Clean up.
            DeleteObject(SelectObject(hOffscreenDC, hOldBmp));
            DeleteDC(hOffscreenDC);
            DeleteDC(hDesktopDC);
            CloseHandle(hBitmap);
            CloseHandle(hOldBmp);
            ReleaseDC(IntPtr.Zero, hOffscreenDC);
            ReleaseDC(IntPtr.Zero, hDesktopDC);
            return MyBitmap;

            #endregion
        }
    }
}