using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.VirtualTape
{
    public class BarCodeFont : Font
    {
        public bool IsSupported { get; set; }
        public string EndEsc { get; set; }

        public override bool Equals(object obj)
        {
            return Equals(obj as BarCodeFont);
        }

        public bool Equals(BarCodeFont obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            return Equals(obj.Esc, Esc) && Equals(obj.EndEsc, EndEsc) && obj.IsSupported == IsSupported && obj.Width == Width;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return ((Esc != null ? Esc.GetHashCode() : 0) * 7)
                    ^ ((EndEsc != null ? EndEsc.GetHashCode() : 0) * 5)
                    ^ (IsSupported.GetHashCode() * 3)
                    ^ Width;
            }
        }
    }
}
