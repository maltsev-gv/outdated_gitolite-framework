using System;

namespace Resto.Framework.Common.CardProcessor
{
    ///<summary>
    /// Интерфейс, описывающий процессор, сообщающий о прокартке карты
    ///</summary>
    public interface IProcessor
    {
        ///<summary>
        ///
        ///</summary>
        bool Enabled { get; set; }

        ///<summary>
        ///
        ///</summary>
        void Attach();

        ///<summary>
        ///
        ///</summary>
        event EventHandler<EventArgs<IMagnetTrackData>> OnCardRolledEvent;

        event EventHandler<EventArgs<string>> OnErrorEvent;

        ///<summary>
        ///
        ///</summary>
        ///<param name="config"></param>
        void Configurate(ICardReaderConfig config);

        bool IsActive(ICardReaderConfig config);

        ///<summary>
        ///
        ///</summary>
        void Detach();

        void Claim();

        void Release();
    }
}