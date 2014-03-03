namespace Resto.CashServer.Agent.Print.VirtualTape
{
    public class Font
    {
        public string Esc { get; set; }
        public int Width { get; set; }
        public string Id { get; internal set; }
        public delegate string ReplaceUnsupportedCharsDelegate(string text);
        public ReplaceUnsupportedCharsDelegate ReplaceUnsupportedChars { get; set; }        

        public Font()
        {
            Esc = string.Empty;
        }

        #region Equality members
        public override bool Equals(object obj)
        {
            return Equals(obj as Font);
        }

        public bool Equals(Font obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            return Equals(obj.Esc, Esc) && obj.Width == Width;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return ((Esc != null ? Esc.GetHashCode() : 0) * 3) ^ Width;
            }
        }

        public static bool operator ==(Font f1, Font f2)
        {
            return Equals(f1, f2);
        }

        public static bool operator !=(Font f1, Font f2)
        {
            return !(f1 == f2);
        }

        #endregion

        public Font Clone()
        {
            return new Font { Id = Id, Esc = Esc, Width = Width, ReplaceUnsupportedChars = ReplaceUnsupportedChars};
        }

        public override string ToString()
        {
            return string.Format("{{{0}: Esc: {1}, Width: {2}}}", GetType().Name, Esc, Width);
        }
    }
}
