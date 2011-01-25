using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Resto.Framework.Common.Helpers
{
    ///<summary>
    /// Попмощник для класса <seealso cref="System.Drawing.Image"/>.
    ///</summary>
    public static class ImageHelper
    {
        /// <summary>
        /// Получает картинку из строки Base64
        /// </summary>
        /// <param name="image64">Строка, содержащая данные картинки</param>
        /// <returns>Картинка</returns>
        public static Image FromBase64String(string image64)
        {
            return !string.IsNullOrEmpty(image64)
                       ? Image.FromStream(new MemoryStream(Convert.FromBase64String(image64)))
                       : null;
        }

        /// <summary>
        /// Преобразует картинку в формат Base64.
        /// </summary>
        /// <param name="image">Картинка</param>
        /// <returns>Строка Base64</returns>
        /// <remarks>Картинка преобразуется к png и далее конвертируется в формат Base64.</remarks>
        public static string ToBase64String(this Image image)
        {
            return image != null ? Convert.ToBase64String(image.ToBytes()) : string.Empty;
        }

        /// <summary>
        /// Преобразует картинку в формат Base64.
        /// </summary>
        /// <param name="image">Картинка</param>
        /// <param name="format">Формат в котором сохранять изображение</param>
        /// <returns>Строка Base64</returns>
        /// <remarks>Картинка преобразуется к выбранному формату и далее конвертируется в формат Base64.</remarks>
        public static string ToBase64String(this Image image, ImageFormat format)
        {
            return image != null ? Convert.ToBase64String(image.ToBytes(format)) : string.Empty;
        }

        /// <summary>
        /// Преобразует изображение к масиву байт.
        /// </summary>
        /// <param name="image">Изображение</param>
        /// <returns>Массив байт.</returns>
        /// <remarks>Изображение сохраняется в формате PNG.</remarks>
        public static byte[] ToBytes(this Image image)
        {
            return ToBytes(image, ImageFormat.Png);
        }

        /// <summary>
        /// Преобразует изображение к масиву байт.
        /// </summary>
        /// <param name="image">Изображение</param>
        /// <param name="format">Формат изображения.</param>
        /// <returns>Массив байт.</returns>
        public static byte[] ToBytes(this Image image, ImageFormat format)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                using (Bitmap bmp = new Bitmap(image))
                {
                    bmp.Save(ms, format);
                    return ms.GetBuffer();
                }
            }
        }

        /// <summary>
        /// По необходимости уменьшает изображение чтобы поместилось в максимальные границы
        /// </summary>
        /// <param name="image">Исходное изображение</param>
        /// <param name="maxWidth">Максимальная ширина</param>
        /// <param name="maxHeight">Максимальная высота</param>
        /// <returns>исходное изображение если оно помещается в границы
        /// или новая уменьшенная версия в противном случае</returns>
        public static Image FitTo(this Image image, int maxWidth, int maxHeight)
        {
            if (image != null)
            {
                int newHeight = image.Height;
                int newWidth = image.Width;

                if (newHeight > maxHeight)
                {
                    newHeight = maxHeight;
                    newWidth = (image.Width * maxHeight) / image.Height;
                }

                if (newWidth > maxWidth)
                {
                    newHeight = (image.Height * maxWidth) / image.Width;
                    newWidth = maxWidth;
                }

                if (image.Height != newHeight || image.Width != newWidth)
                {
                    image = new Bitmap(image, newWidth, newHeight);
                }
            }

            return image;
        }
    }
}