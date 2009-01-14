using System;

namespace Resto.Framework.Common
{
    public class ErrorEventArgs<TValue> : EventArgs
    {
        public ErrorEventArgs(TValue value, bool result)
        {
            Value = value;
            Result = result;
        }

        public TValue Value { get; private set; }
        public bool Result{ get; private set;}
    }

    [Serializable]
    public class EventArgs<TValue> : EventArgs
    {
        public EventArgs(TValue value)
        {
            Value = value;
        }

        public TValue Value { get; private set; }
    }

    public class EventArgsWithResult<TValue, TResult> : EventArgs
    {
        public EventArgsWithResult(TValue value)
        {
            Value = value;
        }

        public TValue Value { get; private set; }
        public TResult Result { get; set; }
    }

    public class EventArgs<TSender, TValue> : EventArgs<TValue>
    {
        public EventArgs(TSender sender, TValue value)
            : base(value)
        {
            Sender = sender;
        }

        public TSender Sender { get; private set; }
    }

    public class EmptyEventArgs<TSender> : EventArgs<TSender, object>
    {
        public EmptyEventArgs(TSender sender)
            : base(sender, null)
        {
        }
    }
}