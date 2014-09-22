using System;
using System.Collections.Generic;
using System.Linq;

namespace Resto.Framework.Data
{
    public interface IDeletable
    {
        bool Deleted { get; }
    }
}
