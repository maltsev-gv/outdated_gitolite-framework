using System;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class XmlFormatSettings
    {
        #region Instances
        private static readonly XmlFormatSettings @default = new XmlFormatSettings(false, false);
        private static readonly XmlFormatSettings withFancyFormat = new XmlFormatSettings(true, false);
        private static readonly XmlFormatSettings withoutXmlDeclaration = new XmlFormatSettings(false, true);

        public static XmlFormatSettings Default
        {
            get { return @default; }
        }

        public static XmlFormatSettings WithoutXmlDeclaration
        {
            get { return withoutXmlDeclaration; }
        }

        public static XmlFormatSettings Get(bool fancyFormat)
        {
            return fancyFormat ? withFancyFormat : @default;
        }
        #endregion

        #region Fields
        private readonly bool fancyFormat;
        private readonly bool omitXmlDeclaration;
        #endregion

        #region Ctor
        private XmlFormatSettings(bool fancyFormat, bool omitXmlDeclaration)
        {
            this.fancyFormat = fancyFormat;
            this.omitXmlDeclaration = omitXmlDeclaration;
        }
        #endregion

        #region Props
        public bool FancyFormat
        {
            get { return fancyFormat; }
        }

        public bool OmitXmlDeclaration
        {
            get { return omitXmlDeclaration; }
        }
        #endregion
    }
}