using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows;
using System.Windows.Input;

namespace Resto.Framework.Src.Common.Helpers
{
    public static class MouseClickCountHelper
    {
        private static int lastClickTime;
        private static Point lastDownPt;
        private static int clickCount;

        public static int CalculateClickCount
        {
            get
            {
                var newPosition = Mouse.PrimaryDevice.GetPosition(null);
                var timeStamp = Environment.TickCount;
                var isTimeLessThenSystemClick = timeStamp - lastClickTime < GetDoubleClickTime();
                if (isTimeLessThenSystemClick && IsSameSpot(newPosition))
                {
                    clickCount++;
                }
                else
                {
                    lastDownPt = newPosition;
                    lastClickTime = timeStamp;
                    clickCount = 1;
                }
                return clickCount;
            }
        }

        private static bool IsSameSpot(Point newPosition)
        {
            return (Math.Abs(newPosition.X - lastDownPt.X) < DoubleClickDeltaX) &&
                   (Math.Abs(newPosition.Y - lastDownPt.Y) < DoubleClickDeltaY);
        }



        private static int DoubleClickDeltaX
        {
            [SecurityTreatAsSafe, SecurityCritical]
            get
            {
                return GetSystemMetrics(0x24);
            }
        }

        private static int DoubleClickDeltaY
        {
            [SecurityCritical, SecurityTreatAsSafe]
            get
            {
                return GetSystemMetrics(0x25);
            }
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
        private static extern int GetDoubleClickTime();

        [SuppressUnmanagedCodeSecurity, SecurityCritical, DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
        private static extern int GetSystemMetrics(int nIndex);
    }
}
