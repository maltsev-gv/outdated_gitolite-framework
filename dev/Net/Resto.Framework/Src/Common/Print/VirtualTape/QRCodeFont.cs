namespace Resto.CashServer.Agent.Print.VirtualTape
{
    public class QRCodeFont : Font
    {
        public bool IsSupported { get; set; }
        public delegate string ConvertToQRCodeDelegate(string text, string size, string correction);
        public ConvertToQRCodeDelegate ConvertToQRCode { get; set; }        

        public override bool Equals(object obj)
        {
            return Equals(obj as QRCodeFont);
        }

        public bool Equals(QRCodeFont obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            return Equals(obj.Esc, Esc) && obj.ConvertToQRCode == ConvertToQRCode && obj.IsSupported == IsSupported && obj.Width == Width;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return ((Esc != null ? Esc.GetHashCode() : 0) * 7)
                    ^ ((ConvertToQRCode != null ? ConvertToQRCode.GetHashCode() : 0) * 5)
                    ^ (IsSupported.GetHashCode() * 3)
                    ^ Width;
            }
        }
    }
}
