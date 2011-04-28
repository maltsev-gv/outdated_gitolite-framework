using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Resto.Framework.Properties;

namespace Resto.Framework.Common.Crypto
{
    /// <summary>
    /// Делегат для метода записи в криптоконтейнер информации, определяемой вызывающей стороной
    /// </summary>
    /// <param name="writer"></param>
    public delegate void WriteMetadataDelegate(XmlWriter writer);

    /// <summary>
    /// Делегат для чтения пользовательской информации из криптоконтейнера
    /// </summary>
    /// <param name="reader"></param>
    public delegate void ReadMetadataDelegate(XmlReader reader);

    /// <summary>
    /// Вспомогательтный класс для обработки криптоконтейнеров. Криптоконтейнер - XML-файл специального
    /// формата, содержащий, помимо зашифрованных данных, вспомогательную информацию для определения правил
    /// обработки и контроля целостности данных.
    /// </summary>
    public static class CryptoContainerHelper
    {
        #region Общие методы и свойства
        /// <summary>
        /// Название для криптоконтейнера по умолчанию
        /// </summary>
        public const string DEFAULT_CONTAINER_NAME = "iikoData.xml";

        /// <summary>
        /// Текущая версия формата
        /// </summary>
        private const int CONTAINER_VERSION = 1;

        /// <summary>
        /// Маска форматирования для даты и времени
        /// </summary>
        public const string DATE_TIME_FORMAT = "dd.MM.yyyy HH:mm:ss";

        /// <summary>
        /// Записать XmlAttribute
        /// </summary>
        /// <param name="writer">XmlWriter, осуществляющий запись</param>
        /// <param name="attributeName">Название атрибута</param>
        /// <param name="attributeValue">Значение атрибута</param>
        private static void WriteXMLAttribute(XmlWriter writer, string attributeName, string attributeValue)
        {
            writer.WriteStartAttribute(attributeName);
            writer.WriteString(attributeValue);
            writer.WriteEndAttribute();
        }

        #endregion

        #region Запись
        /// <summary>
        /// Записать секцию настроек криптографии
        /// </summary>
        /// <param name="writer">XmlWriter</param>
        /// <param name="crypter">Активный модуль шифрования</param>
        private static void WriteCryptoSection(XmlWriter writer, CrypterBase crypter)
        {
            // в зависимости от используемого модуля пишем его тип
            // TODO вынести это в CrypterBase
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
            // пишем специфические данные модуля (хэш ключа и т.п.)
            crypter.WriteContainerInfo(writer);

            writer.WriteEndElement();
        }

        /// <summary>
        /// Записать секцию данных, определяемых вызывающей стороной
        /// </summary>
        /// <param name="writer">XmlWriter</param>
        /// <param name="metadataWriter">Метод записи</param>
        private static void WriteMetadataSection(XmlWriter writer, WriteMetadataDelegate metadataWriter)
        {
            writer.WriteStartElement(CryptoContainerXmlConsts.MetadataNode);
            metadataWriter(writer);
            writer.WriteEndElement();
        }

        /// <summary>
        /// Записать секцию данных
        /// </summary>
        /// <param name="crypter">Активный модуль шифрования</param>
        /// <param name="writer">XmlWriter</param>
        /// <param name="data">исходные данные</param>
        private static void WriteDataSection(CrypterBase crypter, XmlWriter writer, byte[] data)
        {
            writer.WriteStartElement(CryptoContainerXmlConsts.DataNode);
            // шифруем данные
            byte[] cryptedData = crypter.EncryptData(data);
            // пишем размер зашифрованных данных
            WriteXMLAttribute(writer, CryptoContainerXmlConsts.DataSize, cryptedData.Length.ToString());
            // пишем котрольную сумму зашифрованных данных
            long crc32 = Crc32Helper.CalcCrc32(cryptedData, 0, cryptedData.Length);
            WriteXMLAttribute(writer, CryptoContainerXmlConsts.DataCrc32, crc32.ToString());
            // пишем зашифрованные данные в формате Base64
            writer.WriteCData(Convert.ToBase64String(cryptedData, Base64FormattingOptions.InsertLineBreaks));
            writer.WriteEndElement();
        }

        /// <summary>
        /// Создать криптоконтейнер
        /// </summary>
        /// <param name="crypter">Активный модуль шифрования</param>
        /// <param name="sourceData">Исхожные данные</param>
        /// <param name="error">Текст ошибки</param>
        /// <param name="containerFileName">Полный путь к файлу</param>
        /// <param name="ownerType">Тип объекта, которому принадлежат данные (необязательный)</param>
        /// <param name="metadataWriter">Метод записи данных, определяемых вызывающей стороной</param>
        /// <returns>true - криптоконтейнер сформирован / false - произошла ошибка</returns>
        public static bool WriteContainer(CrypterBase crypter, byte[] sourceData, out string error,
            string containerFileName, Type ownerType, WriteMetadataDelegate metadataWriter)
        {
            error = null;
            // модуль шифрования должен быть задан
            if (crypter == null)
            {
                error = "Crypter must be defined.";
                return false;
            }
            // исходные данные должны быть заданы
            if ((sourceData == null) || (sourceData.Length == 0))
            {
                error = "Source data must be present.";
                return false;
            }
            // если существует файл с заданным именем..
            if (File.Exists(containerFileName))
            {
                try
                {
                    // .. пытаемся удалить
                    File.Delete(containerFileName);
                }
                catch (Exception e)
                {
                    error = String.Format("Can not delete existing container '{0}': {1}", containerFileName, e.Message);
                    return false;
                }
            }
            // инициализируем XmlWriter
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
                    // корневой узел
                    writer.WriteStartElement(CryptoContainerXmlConsts.RootNode);
                    // текущая версия формата
                    WriteXMLAttribute(writer, CryptoContainerXmlConsts.Version, CONTAINER_VERSION.ToString());
                    // если задан владелец данных - пишем и его
                    if (ownerType != null)
                    {
                        WriteXMLAttribute(writer, CryptoContainerXmlConsts.OwnerType, ownerType.Name);
                    }
                    // дата создания криптоконтейнера
                    WriteXMLAttribute(writer, CryptoContainerXmlConsts.Created, DateTime.Now.ToString(DATE_TIME_FORMAT, null));
                    // настройки модуля шифрования
                    WriteCryptoSection(writer, crypter);
                    // если задан делегат польовательских данных - вызываем
                    if (metadataWriter != null)
                    {
                        WriteMetadataSection(writer, metadataWriter);
                    }
                    // шифруем и пишем данные
                    WriteDataSection(crypter, writer, sourceData);

                    writer.WriteEndElement();
                    writer.WriteEndDocument();
                    writer.Flush();

                    return true;
                }
                catch (Exception e)
                {
                    writer.Close();
                    // в случае неудачи - удаляем частично сформированный файл
                    File.Delete(containerFileName);
                    error = "Unexpected error has been occured: " + e.Message;
                    return false;
                }
            }
        }
        #endregion

        #region Чтение

        /// <summary>
        /// Прочитать заголовок криптоконтейнера
        /// </summary>
        /// <param name="reader">XmlReader</param>
        /// <param name="info">Информация о контейнере</param>
        /// <param name="error">Текст ошибки</param>
        /// <returns>true/false</returns>
        private static bool ReadHeader(XmlReader reader, CryptoContainerInfo info, out string error)
        {
            error = null;
            if (reader.Name != CryptoContainerXmlConsts.RootNode)
            {
                error = Resources.CryptoContainerHelperInvalidFileFormat;
                return false;
            }

            #region Версия
            if (!reader.MoveToAttribute(CryptoContainerXmlConsts.Version))
            {
                error = String.Format(Resources.CryptoContainerHelperInvalidFileFormatAttributeNotFound, CryptoContainerXmlConsts.Version);
                return false;
            }

            int ver;
            if (!int.TryParse(reader.Value, out ver))
            {
                error = String.Format(Resources.CryptoContainerHelperInvalidFileFormatCanNotInterpretValue, reader.Value);
                return false;
            }

            if (ver != CONTAINER_VERSION)
            {
                error = String.Format(Resources.CryptoContainerHelperUnknownContainerVersion, reader.Value);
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
                error = String.Format(Resources.CryptoContainerHelperInvalidFileFormatAttributeNotFound, CryptoContainerXmlConsts.Created);
                return false;
            }

            DateTime created;
            if (!DateTime.TryParseExact(reader.Value, DATE_TIME_FORMAT, null,  DateTimeStyles.None, out created))
            {
                error = String.Format(Resources.CryptoContainerHelperInvalidFileFormatCanNotInterpretValue, reader.Value);
                return false;
            }
            info.Created = created;
            #endregion

            return true;
        }
        
        /// <summary>
        /// Прочитать секцию настроек модуля шифрования
        /// </summary>
        /// <param name="reader">XmlReader</param>
        /// <param name="info">Информация о контейнере</param>
        /// <param name="error">Текст ошибки</param>
        /// <returns>true/false</returns>
        private static bool ReadCryptoSection(XmlReader reader, CryptoContainerInfo info, out string error)
        {
            error = null;
            if (!reader.MoveToAttribute(CryptoContainerXmlConsts.Algorithm))
            {
                error = String.Format(Resources.CryptoContainerHelperInvalidFileFormatAttributeNotFound, CryptoContainerXmlConsts.Algorithm);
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
                    error = String.Format(Resources.CryptoContainerHelperUnsupportedAttributeValue, 
                        algStr, CryptoContainerXmlConsts.Algorithm);
                    return false;
            }

            reader.Read();
            info.CryptoSettingsStr = reader.ReadOuterXml();
            return true;
        }

        /// <summary>
        /// Прочитать секцию данных, определямых вызывающей стороной
        /// </summary>
        /// <param name="reader">XmlReader</param>
        /// <param name="info">Информация о контейнере</param>
        /// <param name="error">Текст ошибки</param>
        /// <returns>true/false</returns>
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

        /// <summary>
        /// Прочитать секцию данных
        /// </summary>
        /// <param name="reader">XmlReader</param>
        /// <param name="info">Информация о контейнере</param>
        /// <param name="error">Текст ошибки</param>
        /// <returns>true/false</returns>
        private static bool ReadDataSection(XmlReader reader, CryptoContainerInfo info, out string error)
        {
            error = null;
            if (!reader.MoveToAttribute(CryptoContainerXmlConsts.DataSize))
            {
                error = String.Format(Resources.CryptoContainerHelperInvalidFileFormatAttributeNotFound, CryptoContainerXmlConsts.DataSize);
                return false;                
            }
            
            int tempInt;
            if (!int.TryParse(reader.Value, out tempInt))
            {
                error = String.Format(Resources.CryptoContainerHelperInvalidFileFormatCanNotInterpretValue, reader.Value);
                return false;
            }
            info.Length = tempInt;

            if (!reader.MoveToAttribute(CryptoContainerXmlConsts.DataCrc32))
            {
                error = String.Format(Resources.CryptoContainerHelperInvalidFileFormatAttributeNotFound, CryptoContainerXmlConsts.DataCrc32);
                return false;
            }

            uint tempUint;
            if (!uint.TryParse(reader.Value, out tempUint))
            {
                error = String.Format(Resources.CryptoContainerHelperInvalidFileFormatCanNotInterpretValue, reader.Value);
                return false;
            }
            info.Crc32 = tempUint;

            reader.MoveToElement();
            reader.Read();
            if (reader.NodeType != XmlNodeType.CDATA)
            {
                error = Resources.CryptoContainerHelperDataSectionNotFound;
                return false;
            }
            string dataStr = reader.ReadContentAsString();

            info.Data = Convert.FromBase64String(dataStr);

            return true;
        }

        /// <summary>
        /// Прочитать файл криптоконтейнера и создать экземпяр CryptoContainerInfo
        /// </summary>
        /// <param name="containerFileName">Полный путь и имя файла</param>
        /// <param name="info">CryptoContainerInfo со всеми данными контейнера</param>
        /// <param name="error">Текст ошибки</param>
        /// <returns>true/false</returns>
        public static bool ReadContainer(string containerFileName, out CryptoContainerInfo info, 
            out string error)
        {
            return ReadContainer(containerFileName, true, out info, out error);
        }

        /// <summary>
        /// Прочитать файл криптоконтейнера и создать экземпяр CryptoContainerInfo
        /// </summary>
        /// <param name="containerFileName">Полный путь и имя файла</param>
        /// <param name="readDataSection">true - выполнять чтение секции данных / false - не выполнять чтение секции данных</param>
        /// <param name="info">CryptoContainerInfo со всеми данными контейнера</param>
        /// <param name="error">Текст ошибки</param>
        /// <returns>true - криптоконтейнер прочитан успешно / false - возникла ошибка</returns>
        public static bool ReadContainer(string containerFileName, bool readDataSection,
            out CryptoContainerInfo info, out string error)
        {
            // создаем экземпяр CryptoContainerInfo
            info = new CryptoContainerInfo();
            try
            {
                // инициализируем XmlReader
                XmlReaderSettings settings = new XmlReaderSettings();
                settings.CheckCharacters = false;
                settings.CloseInput = true;
                settings.IgnoreComments = true;
                settings.IgnoreWhitespace = true;
                // читаем Xml из файла
                using (FileStream inputStream = File.OpenRead(containerFileName))
                {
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
                }
                // если секция данных была прочитана - проверяем размер и контрольную сумму
                if ((readDataSection) && (!info.ValidateData(out error)))
                    return false;

                return true;
            }
            catch (XmlException xmlException)
            {
                error = string.Format(Resources.CryptoContainerHelperInvalidXMLFormat, xmlException.Message);
                return false;
            }
            catch (Exception e)
            {
                error = string.Format(Resources.CryptoContainerHelperFileProcessingError, e.Message);
                return false;
            }
        }
        #endregion
    }
}