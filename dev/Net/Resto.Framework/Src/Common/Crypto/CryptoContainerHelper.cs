using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Resto.Framework.Common.Crypto
{
    public delegate void WriteMetadataDelegate(XmlWriter writer);

    public delegate void ReadMetadataDelegate(XmlReader reader);

    public static class CryptoContainerHelper
    {
        #region Общие методы и свойства
        public const string DEFAULT_CONTAINER_NAME = "iikoData.xml";
        private const int CONTAINER_VERSION = 1;
        public const string DATE_TIME_FORMAT = "dd.MM.yyyy HH:mm:ss";

        private static void WriteXMLAttribute(XmlWriter writer, string attributeName, string attributeValue)
        {
            writer.WriteStartAttribute(attributeName);
            writer.WriteString(attributeValue);
            writer.WriteEndAttribute();
        }
        #endregion

        #region Запись
        private static void WriteCryptoSection(XmlWriter writer, CrypterBase crypter)
        {
            writer.WriteStartElement(CryptoContainerXmlConsts.CryptoNode);
            switch (crypter.Algorithm)
            {
                case CryptoAlgorithmType.DES:
                    WriteXMLAttribute(writer, CryptoXmlConsts.cryptoAlgorithm, CryptoXmlConsts.cryptoAlgorithmDES);
                    break;
                case CryptoAlgorithmType.None:
                    WriteXMLAttribute(writer, CryptoXmlConsts.cryptoAlgorithm, CryptoXmlConsts.cryptoAlgorithmNone);
                    break;
            }

            crypter.WriteContainerInfo(writer);

            writer.WriteEndElement();
        }

        private static void WriteMetadataSection(XmlWriter writer, WriteMetadataDelegate metadataWriter)
        {
            writer.WriteStartElement(CryptoContainerXmlConsts.MetadataNode);
            metadataWriter(writer);
            writer.WriteEndElement();
        }

        private static void WriteDataSection(XmlWriter writer, byte[] data)
        {
            writer.WriteStartElement(CryptoContainerXmlConsts.DataNode);
            WriteXMLAttribute(writer, CryptoContainerXmlConsts.DataSize, data.Length.ToString());
            WriteXMLAttribute(writer, CryptoContainerXmlConsts.DataCrc32, 
                Crc32Helper.CalcCrc32(data, 0, data.Length).ToString());
            writer.WriteCData(Convert.ToBase64String(data, Base64FormattingOptions.InsertLineBreaks));
            writer.WriteEndElement();
        }

        public static bool WriteContainer(CrypterBase crypter, byte[] sourceData, out string error,
            string containerFileName, Type ownerType, WriteMetadataDelegate metadataWriter)
        {
            error = null;

            if (crypter == null)
            {
                error = "Crypter must be defined.";
                return false;
            }

            if ((sourceData == null) || (sourceData.Length == 0))
            {
                error = "Source data must be present.";
                return false;
            }

            if (File.Exists(containerFileName))
            {
                try
                {
                    File.Delete(containerFileName);
                }
                catch (Exception e)
                {
                    error = String.Format("Can not delete existing container '{0}': {1}", containerFileName, e.Message);
                    return false;
                }
            }

            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Encoding = Encoding.UTF8;
            settings.CheckCharacters = false;
            settings.CloseOutput = true;
            settings.Indent = true;
            settings.IndentChars = "\t";
            settings.OmitXmlDeclaration = false;

            using (XmlWriter writer = XmlWriter.Create(containerFileName, settings))
            {
                try
                {
                    writer.WriteStartDocument();
                    writer.WriteStartElement(CryptoContainerXmlConsts.RootNode);

                    WriteXMLAttribute(writer, CryptoContainerXmlConsts.Version, CONTAINER_VERSION.ToString());
                    if (ownerType != null)
                    {
                        WriteXMLAttribute(writer, CryptoContainerXmlConsts.OwnerType, ownerType.Name);
                    }
                    WriteXMLAttribute(writer, CryptoContainerXmlConsts.Created, DateTime.Now.ToString(DATE_TIME_FORMAT, null));

                    WriteCryptoSection(writer, crypter);

                    if (metadataWriter != null)
                    {
                        WriteMetadataSection(writer, metadataWriter);
                    }

                    WriteDataSection(writer, sourceData);

                    writer.WriteEndElement();
                    writer.WriteEndDocument();
                    writer.Flush();

                    return true;
                }
                catch (Exception e)
                {
                    writer.Close();
                    File.Delete(containerFileName);
                    error = "Unexpected error has been occured: " + e.Message;
                    return false;
                }
            }
        }
        #endregion

        #region Чтение

        private const string 
            ATTRIBUTE_NOT_FOUND_TEMPATE = "Неверный формат файла: атрибут '{0}' не найден.";

        private const string
            CAN_NOT_PARSE_TEMPLATE = "Неверный формат файла: невозможно интерпретировать значение '{0}'.";

        private static bool ReadHeader(XmlReader reader, CryptoContainerInfo info, out string error)
        {
            error = null;
            if (reader.Name != CryptoContainerXmlConsts.RootNode)
            {
                error = "Неверный формат файла.";
                return false;
            }

            #region Версия
            if (!reader.MoveToAttribute(CryptoContainerXmlConsts.Version))
            {
                error = String.Format(ATTRIBUTE_NOT_FOUND_TEMPATE, CryptoContainerXmlConsts.Version);
                return false;
            }

            int ver;
            if (!int.TryParse(reader.Value, out ver))
            {
                error = String.Format(CAN_NOT_PARSE_TEMPLATE, reader.Value);
                return false;
            }

            if (ver != CONTAINER_VERSION)
            {
                error = String.Format("Неизвестная версия контейнера '{0}'", reader.Value);
                return false;
            }
            #endregion

            #region OnerType
            if (reader.MoveToAttribute(CryptoContainerXmlConsts.OwnerType))
            {
                info.OwnerTypeStr = reader.Value;
            }
            #endregion

            #region DateCreated
            if (!reader.MoveToAttribute(CryptoContainerXmlConsts.Created))
            {
                error = String.Format(ATTRIBUTE_NOT_FOUND_TEMPATE, CryptoContainerXmlConsts.Created);
                return false;
            }

            DateTime created;
            if (!DateTime.TryParseExact(reader.Value, DATE_TIME_FORMAT, null,  DateTimeStyles.None, out created))
            {
                error = String.Format(CAN_NOT_PARSE_TEMPLATE, reader.Value);
                return false;
            }
            info.Created = created;
            #endregion

            return true;
        }
        
        private static bool ReadCryptoSection(XmlReader reader, CryptoContainerInfo info, out string error)
        {
            error = null;
            if (!reader.MoveToAttribute(CryptoContainerXmlConsts.Algorithm))
            {
                error = String.Format(ATTRIBUTE_NOT_FOUND_TEMPATE, CryptoContainerXmlConsts.Algorithm);
                return false;
            }

            string algStr = reader.Value;
            switch (algStr)
            {
                case CryptoXmlConsts.cryptoAlgorithmDES:
                    info.Algorithm = CryptoAlgorithmType.DES;
                    break;
                case CryptoXmlConsts.cryptoAlgorithmNone:
                    info.Algorithm = CryptoAlgorithmType.None;
                    return true;
                default:
                    error = String.Format("Неподдерживаемое значение '{0}' для атрибута '{1}'", 
                        algStr, CryptoContainerXmlConsts.Algorithm);
                    return false;
            }

            reader.Read();
            info.CryptoSettingsStr = reader.ReadOuterXml();
            return true;
        }

        private static bool ReadMetadataSection(XmlReader reader, CryptoContainerInfo info, out string error)
        {
            error = null;
            using (XmlReader rdr = reader.ReadSubtree())
            {
                if (rdr.Read())
                    info.MetadataStr = rdr.ReadOuterXml();
            }
            return true;
        }

        private static bool ReadDataSection(XmlReader reader, CryptoContainerInfo info, out string error)
        {
            error = null;
            if (!reader.MoveToAttribute(CryptoContainerXmlConsts.DataSize))
            {
                error = String.Format(ATTRIBUTE_NOT_FOUND_TEMPATE, CryptoContainerXmlConsts.DataSize);
                return false;                
            }
            
            int tempInt;
            if (!int.TryParse(reader.Value, out tempInt))
            {
                error = String.Format(CAN_NOT_PARSE_TEMPLATE, reader.Value);
                return false;
            }
            info.Length = tempInt;

            if (!reader.MoveToAttribute(CryptoContainerXmlConsts.DataCrc32))
            {
                error = String.Format(ATTRIBUTE_NOT_FOUND_TEMPATE, CryptoContainerXmlConsts.DataCrc32);
                return false;
            }

            uint tempUint;
            if (!uint.TryParse(reader.Value, out tempUint))
            {
                error = String.Format(CAN_NOT_PARSE_TEMPLATE, reader.Value);
                return false;
            }
            info.Crc32 = tempUint;

            reader.MoveToElement();
            reader.Read();
            if (reader.NodeType != XmlNodeType.CDATA)
            {
                error = "Не найдена секция данных";
                return false;
            }
            string dataStr = reader.ReadContentAsString();

            info.Data = Convert.FromBase64String(dataStr);

            return true;
        }

        public static bool ReadContainer(string containerFileName, out CryptoContainerInfo info, 
            out string error)
        {
            return ReadContainer(containerFileName, true, out info, out error);
        }

        public static bool ReadContainer(string containerFileName, bool readDataSection,
            out CryptoContainerInfo info, out string error)
        {
            info = new CryptoContainerInfo();
            try
            {
                XmlReaderSettings settings = new XmlReaderSettings();
                settings.CheckCharacters = false;
                settings.CloseInput = true;
                settings.IgnoreComments = true;
                settings.IgnoreWhitespace = true;

                FileStream inputStream = File.OpenRead(containerFileName);
                using (XmlReader reader = XmlReader.Create(inputStream, settings))
                {
                    reader.MoveToElement();
                    reader.MoveToContent();
                    if (!ReadHeader(reader, info, out error))
                        return false;
                    while (reader.Read())
                    {
                        switch (reader.NodeType)
                        {
                            case XmlNodeType.Element:
                                switch (reader.Name)
                                {
                                    case CryptoContainerXmlConsts.CryptoNode:
                                        if (!ReadCryptoSection(reader, info, out error))
                                            return false;
                                        break;
                                    case CryptoContainerXmlConsts.MetadataNode:
                                        if (!ReadMetadataSection(reader, info, out error))
                                            return false;
                                        break;
                                    case CryptoContainerXmlConsts.DataNode:
                                        if ((readDataSection) && (!ReadDataSection(reader, info, out error)))
                                            return false;
                                        break;
                                }
                                break;
                        }
                        
                    }
                }

                if ((readDataSection) && (!info.ValidateData(out error)))
                    return false;

                return true;
            }
            catch (XmlException xmlException)
            {
                error = "Неверный формат XML:" + xmlException.Message;
                return false;
            }
            catch (Exception e)
            {
                error = "Ошибка при обработке файла: " + e.Message;
                return false;
            }
        }
        #endregion
    }
}