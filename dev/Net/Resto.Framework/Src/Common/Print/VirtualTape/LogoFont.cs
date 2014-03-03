namespace Resto.CashServer.Agent.Print.VirtualTape
{
    public class LogoFont : Font
    {
        public bool IsSupported { get; set; }
        public string EndEsc { get; set; }
        public delegate string ConvertToLogoDelegate(string text);
        public ConvertToLogoDelegate ConvertToLogo { get; set; }

        public override bool Equals(object obj)
        {
            return Equals(obj as LogoFont);
        }

        public bool Equals(LogoFont obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            return Equals(obj.Esc, Esc) && obj.ConvertToLogo == ConvertToLogo && obj.IsSupported == IsSupported && obj.Width == Width;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return ((Esc != null ? Esc.GetHashCode() : 0) * 7)
                    ^ ((ConvertToLogo != null ? ConvertToLogo.GetHashCode() : 0) * 5)
                    ^ (IsSupported.GetHashCode() * 3)
                    ^ Width;
            }
        }
    }
}
