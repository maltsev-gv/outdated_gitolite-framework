namespace Resto.Framework.Common.Print.Tags
{
    public sealed class TagUtil : TagBase
    {
        public const byte DefaultBellPin = 0;

        public static readonly TagUtil Bell;
        public static readonly TagUtil BellPin; 

        static TagUtil()
        {
            Bell = new TagUtil("bell");
            BellPin = new TagUtil("bellPin");
        }

        private TagUtil(string name)
            : base(name)
        {}
    }
}