using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.Schema;

namespace Resto.CashServer.Agent.Print.VirtualTape
{
    public partial class Tape
    {
#if DEBUG // в отладочной конфигурации валидируем печатаемый документ
        partial void ValidateXml(string xmlDoc)
        {
            XmlSchema schema;
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Resto.Framework.Src.Common.Print.Doc.xsd"))
            {
                Debug.Assert(stream != null);
                schema = XmlSchema.Read(stream, settings_ValidationEventHandler);
            }
            var settings = new XmlReaderSettings();
            settings.Schemas.Add(schema);
            settings.ValidationType = ValidationType.Schema;
            settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
            settings.ValidationEventHandler += settings_ValidationEventHandler;

            using (var reader = XmlReader.Create(new StringReader(xmlDoc), settings))
            {
                while (reader.Read()) ;
            }
        }

        static void settings_ValidationEventHandler(object sender, ValidationEventArgs args)
        {
            Debug.WriteLine("Print doc validation: " + args.Severity + " " + args.Message);
            Debug.WriteLineIf(args.Exception!=null, args.Exception.Message);
            // Print document validation error. Details in args.Message, args.Exception.
            if (args.Severity==XmlSeverityType.Error)
                Debugger.Break();
        }
#endif
    }
}