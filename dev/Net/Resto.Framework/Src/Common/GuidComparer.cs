using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Resto.Framework.Common
{
    public class GuidComparer : IEqualityComparer<Guid>
    {
        public static readonly IEqualityComparer<Guid> Default = new GuidComparer();

        [StructLayout(LayoutKind.Explicit)]
        private struct GuidEx
        {
            [FieldOffset(0)]
            public Guid Id;

            [FieldOffset(sizeof(int) * 0)]
            public int A;
            [FieldOffset(sizeof(int) * 1)]
            public int B;
            [FieldOffset(sizeof(int) * 2)]
            public int C;
            [FieldOffset(sizeof(int) * 3)]
            public int D;
        }

        public bool Equals(Guid x, Guid y)
        {
            var xx = new GuidEx { Id = x };
            var yy = new GuidEx { Id = y };

            return (xx.D == yy.D) && (xx.C == yy.C) && (xx.B == yy.B) && (xx.A == yy.A);
        }

        public int GetHashCode(Guid obj)
        {
            var id = new GuidEx { Id = obj };
            return id.A ^ id.B ^ id.C ^ id.D;
        }
    }
}
