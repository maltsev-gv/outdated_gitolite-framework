using System.ComponentModel;

namespace Resto.Framework.UI.Common
{
    #warning Убрать после вынесения Completion в Framework
    public interface IRestoCompletion
    {
        event CancelEventHandler QueryCloseUp;
        bool IsPopupOpen { get; }
        void ShowPopup();
    }
}