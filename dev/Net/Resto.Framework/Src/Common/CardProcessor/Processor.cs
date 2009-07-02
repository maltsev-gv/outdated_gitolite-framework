using System;

namespace Resto.Framework.Common.CardProcessor
{
    ///<summary>
    /// Интерфейс, описывающий процессор, сообщающий о прокартке карты
    ///</summary>
    public abstract class Processor
    {
        ///<summary>
        ///
        ///</summary>
        public virtual bool Enabled { get; set; }

        public bool Claimed { get; set; }

        ///<summary>
        ///
        ///</summary>
        public abstract void Attach();

        ///<summary>
        ///
        ///</summary>
        public abstract event EventHandler<EventArgs<IMagnetTrackData>> OnCardRolledEvent;

        public abstract event EventHandler<EventArgs<string>> OnErrorEvent;

        ///<summary>
        ///
        ///</summary>
        ///<param name="config"></param>
        public virtual void Configurate(ICardReaderConfig config)
        {
            
        }

        public abstract bool IsActive(ICardReaderConfig config);

        ///<summary>
        ///
        ///</summary>
        public abstract void Detach();

        public virtual void Claim()
        {
            Claimed = true;
        }

        public virtual void Release()
        {
            Claimed = false;
        }
    }
}