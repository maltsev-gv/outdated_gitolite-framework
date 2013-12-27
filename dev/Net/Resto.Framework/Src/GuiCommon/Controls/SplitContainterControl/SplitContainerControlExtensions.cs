using System.IO;
using System.Text;
using DevExpress.XtraEditors;
using JetBrains.Annotations;
using Resto.Framework.Common.XmlSerialization;
using Resto.Framework.GuiCommon.Controls;
using Resto.Framework.Src.GuiCommon.Controls.SplitContainterControl;

namespace Resto.Framework.UI.Common.SplitContainterControl
{
    public static class SplitContainerControlExtensions
    {
        public static void UpdateSettings(this SplitContainerControl splitContainerControl, [NotNull] string uniqueLayoutName)
        {
            using (splitContainerControl.WithoutLayout())
            {
                if (LayoutSaveHelperBuilder.Factory != null)
                {
                    LayoutSaveHelperBuilder.CreateLayoutSaveHelper(
                        splitContainerControl,
                        null,
                        true,
                        uniqueLayoutName);
                }
            }
        }

        public static void RestoreLayoutFromXml(this SplitContainerControl splitContainerControl, string fileName)
        {
            if (!File.Exists(fileName)) return;
            using (Stream file = new FileStream(fileName, FileMode.Open))
            {
                using (TextReader reader = new StreamReader(file, Encoding.UTF8))
                {
                    var splitContainerControlSettings =
                        Serializer.Deserialize<SplitContainerControlSettings>(reader.ReadToEnd(), true);
                    splitContainerControl.SplitterPosition = splitContainerControlSettings.SplitterPosition;
                    splitContainerControl.Update();
                }
            }
        }
    }
}
