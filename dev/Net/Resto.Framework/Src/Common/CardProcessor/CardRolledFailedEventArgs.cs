using System;

namespace Resto.Framework.Common.CardProcessor
{
    public sealed class CardRolledFailedEventArgs : EventArgs
    {
        public readonly object FailInfo;
        public readonly bool IsProcessed;

        public CardRolledFailedEventArgs(object failInfo, bool isProcessed)
        {
            FailInfo = failInfo;
            IsProcessed = isProcessed;
        }
    }
}