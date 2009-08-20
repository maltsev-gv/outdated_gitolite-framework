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


        public event EventHandler OnCardRollStartedEvent;
        ///<summary>
        ///
        ///</summary>
        public event EventHandler<EventArgs<IMagnetTrackData>> OnCardRolledEvent;

        public event EventHandler<EventArgs<string>> OnErrorEvent;

        protected void CallOnCardRollStartedEvent(object sender, EventArgs e)
        {
            if (OnCardRollStartedEvent != null)
            {
                OnCardRollStartedEvent(sender, e);
            }
        }

        protected void CallOnCardRolledEvent(object sender, EventArgs<IMagnetTrackData> e)
        {
            if (OnCardRolledEvent != null)
            {
                OnCardRolledEvent(sender, e);
            }
        }

        protected void CallOnErrorEvent(object sender, EventArgs<string> e)
        {
            if (OnErrorEvent != null)
            {
                OnErrorEvent(sender, e);
            }
        }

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