using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using JetBrains.Annotations;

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
        [CanBeNull]
        public static Image FromBase64String([CanBeNull]string image64)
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
        [NotNull]
        public static string ToBase64String([CanBeNull] this Image image)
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
        [NotNull]
        public static string ToBase64String([CanBeNull] this Image image, ImageFormat format)
        {
            return image != null ? Convert.ToBase64String(image.ToBytes(format)) : string.Empty;
        }

        /// <summary>
        /// Преобразует изображение к масиву байт.
        /// </summary>
        /// <param name="image">Изображение</param>
        /// <returns>Массив байт.</returns>
        public static byte[] ToBytes([NotNull] this Image image)
        {
            return ToBytes(image, image.RawFormat);
        }

        /// <summary>
        /// Преобразует изображение к масиву байт.
        /// </summary>
        /// <param name="image">Изображение</param>
        /// <param name="format">Формат изображения.</param>
        /// <returns>Массив байт.</returns>
        public static byte[] ToBytes([NotNull] this Image image, [NotNull] ImageFormat format)
        {
            using (var ms = new MemoryStream())
            {
                image.Save(ms, format);
                return ms.GetBuffer();
            }
        }

        /// <summary>
        /// По необходимости уменьшает изображение чтобы поместилось в максимальные границы
        /// </summary>
        /// <param name="image">Исходное изображение</param>
        /// <param name="maxWidth">Максимальная ширина</param>
        /// <param name="maxHeight">Максимальная высота</param>
        /// <param name="highQuality">Если true resize с сохранением высокого качества изображения</param>
        /// <returns>исходное изображение если оно помещается в границы
        /// или новая уменьшенная версия в противном случае</returns>
        [CanBeNull]
        public static Image FitTo([CanBeNull] this Image image, int maxWidth, int maxHeight, bool highQuality = false)
        {
            if (image != null)
            {
                var newHeight = image.Height;
                var newWidth = image.Width;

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
                    if (!highQuality)
                    {
                        image = new Bitmap(image, newWidth, newHeight);
                    }
                    else
                    {
                        Bitmap memoryImage = new Bitmap(newWidth, newHeight, PixelFormat.Format24bppRgb);

                        using (Graphics graphics = Graphics.FromImage(memoryImage))
                        {
                            graphics.CompositingQuality = CompositingQuality.HighQuality;
                            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            graphics.SmoothingMode = SmoothingMode.HighQuality;
                            graphics.Clear(Color.Transparent);
                            graphics.DrawImage(image, 0, 0, newWidth, newHeight);
                        }
                        image = memoryImage;
                    }
                }
            }

            return image;
        }
    }
}