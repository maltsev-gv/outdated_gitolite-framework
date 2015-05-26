using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Интерфейс контролов, отображаемых во вкладках <see cref="RestoTabPage"/>, для задания расширенных параметров отображения.
    /// </summary>
    public interface IExtendedRestoTabPageControl
    {
        /// <summary>
        /// Признак "отображать контрол во вкладке без группы (рамки)".
        /// </summary>
        bool TabWithoutGroup { get; }
    }
}
