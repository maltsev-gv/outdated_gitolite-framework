using System;
using System.Collections.Generic;
using System.Text;

namespace Resto.Framework.UI.Common
{
    public delegate void Callback();

    public interface IValidator
    {
        bool Valid { get; }
        string Info { get; }
        Callback Callback { set; }
    }

}
