using System.ComponentModel;

namespace Resto.Framework.UI.Common
{
    public interface IRestoCompletion
    {
        event CancelEventHandler QueryCloseUp;
        bool IsPopupOpen { get; }
        void ShowPopup();
    }
}