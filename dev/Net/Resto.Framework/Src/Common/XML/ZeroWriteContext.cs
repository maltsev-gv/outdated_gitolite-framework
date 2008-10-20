namespace Resto.Framework.Xml
{
    class ZeroWriteContext : WriteContext
    {
        public override WriteContext CreateNew()
        {
            return new ZeroWriteContext();
        }

        public override bool SaveZeroChildEntities
        {
            get { return true; }
        }
    }
}
