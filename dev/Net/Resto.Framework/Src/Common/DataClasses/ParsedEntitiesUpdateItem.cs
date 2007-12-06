using System;

namespace Resto.Framework.Data
{
    [DataClass("ParsedEntitiesUpdateItem")]
    public partial class ParsedEntitiesUpdateItem
    {
        private Guid? id;
        private string type;
        private PersistedEntity entity;
        private bool deleted;

        public ParsedEntitiesUpdateItem() { }

        public ParsedEntitiesUpdateItem(Guid? id, string type, PersistedEntity entity, bool deleted)
        {
            this.id = id;
            this.type = type;
            this.entity = entity;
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

        public PersistedEntity Entity
        {
            get { return entity; }
            set { entity = value; }
        }

        public bool Deleted
        {
            get { return deleted; }
            set { deleted = value; }
        }

    }

}