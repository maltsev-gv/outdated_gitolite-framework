using System;
using System.IO;
using System.Text;
using DevExpress.XtraEditors;
using Resto.Framework.Common.XmlSerialization;
using Resto.Framework.Src.GuiCommon.Controls.SplitContainterControl;

namespace Resto.Framework.UI.Common.SplitContainterControl
{
    /// <summary>
    /// Методы для работы с SplitContainerControl
    /// </summary>
    public static class SplitContainerControlExtensions
    {
        /// <summary>
        /// Восстанавливает layout контрола <paramref name="splitContainerControl"/> из xml-файла <paramref name="fileName"/>
        /// </summary>
        /// <param name="splitContainerControl">Контрол</param>
        /// <param name="fileName">Имя XML-файла, хранящего layout</param>
        public static void RestoreLayoutFromXml(this SplitContainerControl splitContainerControl, string fileName)
        {
            if (!File.Exists(fileName)) return;
            using (Stream file = new FileStream(fileName, FileMode.Open))
            {
                using (TextReader reader = new StreamReader(file, Encoding.UTF8))
                {
                    var splitContainerControlSettings =
                        Serializer.Deserialize<SplitContainerControlSettings>(reader.ReadToEnd(), true);
                    splitContainerControl.PanelVisibility = splitContainerControlSettings.PanelVisibility;
                    var splitterPosition = splitContainerControl.Horizontal
                                               ? (int)
                                                 (splitContainerControl.Width*
                                                  splitContainerControlSettings.SplitterPositionPercentage)
                                               : (int)
                                                 (splitContainerControl.Height*
                                                  splitContainerControlSettings.SplitterPositionPercentage);
                    splitContainerControl.SplitterPosition = splitterPosition;
                }
            }
        }

        /// <summary>
        /// Сохраняет layout контрола <paramref name="splitContainerControl"/> в xml-файл <paramref name="fileName"/>
        /// </summary>
        /// <param name="splitContainerControl">Контрол</param>
        /// <param name="fileName">Имя XML-файла, в который необходимо сохранить layout</param>
        public static void SaveLayoutToXml(this SplitContainerControl splitContainerControl, string fileName)
        {
            using (Stream file = new FileStream(fileName, FileMode.Create))
            {
                using (TextWriter writer = new StreamWriter(file, Encoding.UTF8))
                {
                    decimal splitterPositionPercentage;
                    if (splitContainerControl.Horizontal)
                    {
                        if (splitContainerControl.Width == 0)
                            return;
                        splitterPositionPercentage =
                            Math.Round(splitContainerControl.SplitterPosition/(decimal) splitContainerControl.Width, 2);
                    }
                    else
                    {
                        if (splitContainerControl.Height == 0)
                            return;
                        splitterPositionPercentage =
                            Math.Round(splitContainerControl.SplitterPosition/(decimal) splitContainerControl.Height, 2);
                    }
                    var settings = new SplitContainerControlSettings(splitterPositionPercentage,
                                                                     splitContainerControl.PanelVisibility);
                    writer.Write(Serializer.GetXmlText(settings));
                }
            }
        }
    }
}
