using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.Schema;

namespace Resto.CashServer.Agent.Print.VirtualTape
{
    public partial class Tape
    {
        [Conditional("DEBUG")]
        partial void ValidateXml(string xmlDoc)
        {
            XmlSchema schema;
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Resto.Framework.Src.Common.Print.Doc.xsd"))
            {
                Debug.Assert(stream != null);
                schema = XmlSchema.Read(stream, SchemaValidationEventHandler);
            }
            var settings = new XmlReaderSettings();
            settings.Schemas.Add(schema);
            settings.ValidationType = ValidationType.Schema;
            settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
            settings.ValidationEventHandler += SchemaValidationEventHandler;

            using (var reader = XmlReader.Create(new StringReader(xmlDoc), settings))
            {
                while (reader.Read()) ;
            }
        }

        private static void SchemaValidationEventHandler(object sender, ValidationEventArgs args)
        {
            Debug.WriteLine("Print doc validation: " + args.Severity + " " + args.Message);
            Debug.WriteLineIf(args.Exception!=null, args.Exception.Message);
            // Printing document validation error. Details in args.Message, args.Exception.
            if (args.Severity==XmlSeverityType.Error)
                throw new InvalidOperationException("Printing document schema validation error");
        }
    }
}