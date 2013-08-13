using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Resources;
using System.Text;

namespace Resto.Framework.Src.Common.Attributes
{
    public class LocalizedCategoryAttribute : CategoryAttribute
    {
        public LocalizedCategoryAttribute(string resourceId, Type type)
            : base(new ResourceManager(type).GetString(resourceId))
        {
        }
    }
}
