using System;

namespace Resto.Framework.Data
{
    [DataClass("EntitiesUpdateItem")]
    public partial class EntitiesUpdateItem
    {
        private Guid? id;
        private string type;
        private string xml;
        private bool deleted;

        public EntitiesUpdateItem() { }

        public EntitiesUpdateItem(Guid? id, string type, string xml, bool deleted)
        {
            this.id = id;
            this.type = type;
            this.xml = xml;
            this.deleted = deleted;
        }

        public Guid Id
        {
            get { return id ?? new Guid(); }
            set { id = value; }
        }

        public Guid? NullableId
        {
            get { return id; }
            set { id = value; }
        }

        public string Type
        {
            get { return type; }
            set { type = value; }
        }

        public string Xml
        {
            get { return xml; }
            set { xml = value; }
        }

        public bool Deleted
        {
            get { return deleted; }
            set { deleted = value; }
        }

    }

}