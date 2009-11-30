using System;

namespace Resto.Framework.Common.CardProcessor
{
    ///<summary>
    /// Интерфейс, описывающий процессор, сообщающий о прокартке карты
    ///</summary>
    public abstract class Processor
    {
        public virtual bool Enabled { get; set; }
        public bool Claimed { get; set; }

        public abstract void Attach();

        public event EventHandler CardRollStarted;
        public event EventHandler CardRollCompleted;
        public event EventHandler<EventArgs<IMagnetTrackData>> CardRollSucceeded;
        public event EventHandler<EventArgs<string>> CardRollFailed;

        protected void OnCardRollStarted(object sender, EventArgs e)
        {
            if (CardRollStarted != null)
            {
                CardRollStarted(sender, e);
            }
        }

        protected void OnCardRollCompleted(object sender, EventArgs e)
        {
            if (CardRollCompleted != null)
            {
                CardRollCompleted(sender, e);
            }
        }

        protected void OnCardRollSucceeded(object sender, EventArgs<IMagnetTrackData> e)
        {
            if (CardRollSucceeded != null)
            {
                CardRollSucceeded(sender, e);
            }
        }

        protected void OnCardRollFailed(object sender, EventArgs<string> e)
        {
            if (CardRollFailed != null)
            {
                CardRollFailed(sender, e);
            }
        }

        public virtual void Configurate(ICardReaderConfig config)
        {
        }

        public abstract bool CheckIsActive(ICardReaderConfig config);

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