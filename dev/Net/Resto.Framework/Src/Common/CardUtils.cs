using System;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static class CardUtils
    {
        /// <summary>
        /// Маскирует трек карты.
        /// </summary>
        /// <returns>Трек карты в виде "12*****34"</returns>
        /// <remarks>
        /// Если трек пустой или корочее 4 символов, трек возвращается не изменным.
        /// Исходных символов останется "длина строки"/2, но не более 8. 
        /// При это половина этих символов будет вначале, половина в конце, а остальные символы будут заменены на '*'.
        /// </remarks>
        [CanBeNull]
        public static string MaskCardTrack([CanBeNull] string track)
        {
            if (string.IsNullOrEmpty(track) || track.Length < 4)
                return track;

            const int maxVisibleChars = 8;

            var visibleChars = Math.Min(track.Length / 2, maxVisibleChars);
            visibleChars = visibleChars % 2 == 0 ? visibleChars : visibleChars + 1;
            var visibleCharsHalf = visibleChars / 2;

            return track.Substring(0, visibleCharsHalf)
                + new string('*', track.Length - visibleChars)
                + track.Substring(track.Length - visibleCharsHalf);
        }
    }
}